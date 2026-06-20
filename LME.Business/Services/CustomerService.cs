using LME.Core.Configuration;
using LME.Core.DataTransferObjects;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Core.Exceptions;
using LME.Core.Utilities;
using LME.Core.Utils;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Messaging.Email;
using LME.Messaging.Sms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace LME.Business.Services
{
    public interface ICustomerService
    {
        Task<UserDTO> CreateAccount(CustomerDTO customerDTO);
        Task SendActivationCode(string usernameOrEmail);
        Task UpdateAccount(CustomerDTO customerDTO);
    }

    public class CustomerService : ICustomerService
    {
        private readonly IUserService _userManagerSvc;
        private readonly IRoleService _roleManagerSvc;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceHelper _svcHelper;
        private readonly IReferralService _referralSvc;
        private readonly ISMSService _smsSvc;
        private readonly IMailService _emailSvc;
        private readonly IGuidGenerator _guidGenerator;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IRepository<Referral, long> _referr;
        private readonly IRepository<Coupon, Guid> _coupon;
        private readonly AppConfig appConfig;
        private readonly IRepository<WalletNumber> _walletNumberRepo;
        private readonly IWalletService _walletSvc;
        private readonly IServiceHelper _serviceHelper;


        public CustomerService(IUnitOfWork unitOfWork, IRoleService roleManagerSvc, IRepository<WalletNumber> walletNumberRepo,
            ISMSService smsSvc, IUserService userManagerSvc, IWalletService walletSvc,
            IReferralService referralSvc, IServiceHelper svcHelper,
            IMailService emailSvc, IGuidGenerator guidGenerator,
            IHostingEnvironment hostingEnvironment, IOptions<AppConfig> _appConfig, IRepository<Referral, long> referr, IRepository<Coupon, Guid> coupon)
        {
            appConfig = _appConfig.Value;
            _unitOfWork = unitOfWork;
            _userManagerSvc = userManagerSvc;
            _svcHelper = svcHelper;
            _referralSvc = referralSvc;
            _roleManagerSvc = roleManagerSvc;
            _smsSvc = smsSvc;
            _emailSvc = emailSvc;
            _guidGenerator = guidGenerator;
            _hostingEnvironment = hostingEnvironment;
            _referr = referr;
            _coupon = coupon;
        }

        public async Task<UserDTO> CreateAccount(CustomerDTO customerDTO)
        {
            if (customerDTO is null)
                throw new ArgumentNullException(nameof(customerDTO));

            var customer = await _userManagerSvc.FindFirstAsync(c => c.Email == customerDTO.Email
                                                    || c.PhoneNumber.Trim() == customerDTO.Phone);

            // Create wallet for new customer
            var walletNumber = await _walletSvc.GenerateNextValidWalletNumber();
            var userdetail = _userManagerSvc.FindByEmailAsync(customerDTO.Email);
            _walletNumberRepo.Insert(walletNumber);

            var wallet = new Wallet
            {
                WalletNumber = walletNumber.WalletPan,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                Balance = 0.00M,
                UserType = UserType.Customer.ToString(),
                TenantId = customerDTO.TenantId,
                //UserId = Convert.ToInt32(userdetail.Result.Id),
            };

            _walletSvc.Add(wallet);
            await _unitOfWork.SaveChangesAsync();

            customer = new User
            {
                UserName = customerDTO.Phone,
                Title = customerDTO.Title,
                FirstName = customerDTO.FirstName,
                MiddleName = customerDTO.MiddleName,
                LastName = customerDTO.LastName,
                DateOfBirth = customerDTO.DateOfBirth,
                Email = customerDTO.Email,
                Address = customerDTO.Address,
                PhoneNumber = customerDTO.Phone,
                OptionalPhoneNumber = customerDTO.OptionalPhoneNumber,
                NextOfKinName = customerDTO.NextOfKinName,
                NextOfKinPhone = customerDTO.NextOfKinPhone,
                ReferralCode = CommonHelper.GenereateRandonAlphaNumeric(),
                Referrer = customerDTO.ReferralCode,
                UserType = UserType.Customer,
                AccountConfirmationCode = _guidGenerator.Create().ToString().Substring(0, 8),
                WalletId = wallet.Id,
            };

            
            
            var customerAcctResult = !string.IsNullOrWhiteSpace(customerDTO.Password)
                             ? await _userManagerSvc.CreateAsync(customer, customerDTO.Password)
                             : await _userManagerSvc.CreateAsync(customer);

            if (customerAcctResult.Succeeded) {
                //Check existing referral
                if (customerDTO.ReferralCode != null)
                {
                    var existingReferrals = await _userManagerSvc.FindFirstAsync(c => c.ReferralCode == customerDTO.ReferralCode);

                    if (existingReferrals == null)
                    {
                        throw new LMEGenericException("Invalid referral code, pls use a valid one or leave the field empty");
                    }
                    //save to referral table details
                    var referrals = new Referral
                    {
                        Email = existingReferrals.Email,
                        ReferralCode = customer.ReferralCode,
                        PhoneNumber = customer.PhoneNumber,
                        UserType = customer.UserType
                    };

                    _referr.Insert(referrals);

                    await _unitOfWork.SaveChangesAsync();             
                }
                // await _userManagerSvc.AddToRoleAsync(customer, CoreConstants.Roles.Customer);

                //Password customer created from front-end, backend create non-password
                if (!string.IsNullOrWhiteSpace(customer.PasswordHash)) {
                    await SendActivationMessage(customer);
                }
                try
                {
                    string message = $"Thank You for registering with Libmot.com. Kindly use this Referral Code: {customer.ReferralCode} to invite others and earn 5% discount on your next trips with Libra Motors. ";
                     _smsSvc.SendSMSNow(message, recipient: customer.PhoneNumber.ToNigeriaMobile());
                }
                catch (Exception)
                {

                }
                return new UserDTO
                {
                    PhoneNumber = customer.PhoneNumber,
                    Email = customer.Email,
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    UserId = customer.Id,
                    IsActive = customer.EmailConfirmed,
                    AccountIsDeleted = customer.IsDeleted,
                    ReferralCode = customer.ReferralCode
                };
            }
            else {
                throw await _svcHelper.GetExceptionAsync(customerAcctResult.Errors.FirstOrDefault()?.Description);
            }
        }

        public async Task UpdateAccount(CustomerDTO customerDTO)
        {
            if (customerDTO is null)
                throw new ArgumentNullException(nameof(customerDTO));

            var customer = await _userManagerSvc.FindFirstAsync(c => c.Email == customerDTO.Email
                                                    || c.PhoneNumber.Trim() == customerDTO.Phone);

            if (customer == null)
            {
                throw await _svcHelper.GetExceptionAsync(ErrorConstants.CUSTOMER_NOT_EXIST);
            }

            customer.Title = customerDTO.Title;
            customer.FirstName = customerDTO.FirstName;
            customer.MiddleName = customerDTO.MiddleName;
            customer.LastName = customerDTO.LastName;
            customer.DateOfBirth = customerDTO.DateOfBirth;
        
            customer.Email = customerDTO.Email;
            customer.Address = customerDTO.Address;
            customer.PhoneNumber = customerDTO.Phone;
            customer.OptionalPhoneNumber = customerDTO.OptionalPhoneNumber;
            customer.NextOfKinName = customerDTO.NextOfKinName;
            customer.NextOfKinPhone = customerDTO.NextOfKinPhone;

        }

        private async Task SendActivationMessage(User user)
        {
            try {
                string message = $"Welcome to Libmot.com  Please activate your account with this code: {user.AccountConfirmationCode}";

                _smsSvc.SendSMSNow(message, recipient: user.PhoneNumber.ToNigeriaMobile());           

                var replacement = new StringDictionary
                {
                    ["FirstName"] = user.FirstName,
                    ["ActivationCode"] = user.AccountConfirmationCode,
                };

                string emailmessage = $"Welcome to Libmot.com  Please activate your account with this code: {user.AccountConfirmationCode}";
               // "Libmot.com: New account activation code"
                var mail = new Mail(appConfig.AppEmail, emailmessage, user.Email)
                {
                    BodyIsFile = true,
                    BodyPath = Path.Combine(_hostingEnvironment.ContentRootPath, CoreConstants.Url.ActivationCodeEmail)
                };

                await _emailSvc.SendMailAsync(mail, replacement);
            }
            catch (Exception) {
            }
        }

        public async Task SendActivationCode(string usernameOrEmail)
        {
            if (string.IsNullOrEmpty(usernameOrEmail)) {
                throw await _svcHelper.GetExceptionAsync(ErrorConstants.USER_ACCOUNT_NOT_EXIST);
            }

            var user = await _userManagerSvc.FindByNameAsync(usernameOrEmail) ?? await _userManagerSvc.FindByEmailAsync(usernameOrEmail);

            if (user == null)
                throw await _svcHelper.GetExceptionAsync(ErrorConstants.USER_ACCOUNT_NOT_EXIST);

            if (user.IsDeleted)
                throw await _svcHelper.GetExceptionAsync(ErrorConstants.USER_ACCOUNT_NOT_EXIST);

            if (user.IsConfirmed())
                throw new LMEGenericException("Your account was activated earlier.");

            if (string.IsNullOrWhiteSpace(user.AccountConfirmationCode))
                throw new LMEGenericException("Activation code is missing. Please contact support.");

            await SendActivationMessage(user);
        }
    }
}