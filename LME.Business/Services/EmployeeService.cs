using IPagedList;
using LME.Core;
using LME.Core.Configuration;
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
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace LME.Business.Services
{
    public interface IEmployeeService
    {
        Employee FirstOrDefault(Expression<Func<Employee, bool>> filter);
        IQueryable<Employee> GetAll();
        Task<List<EmployeeDTO>> GetTerminalEmployees(int terminalId);
        Task<EmployeeDTO> GetEmployeesByemailAsync(string email);
        Task AddEmployee(EmployeeDTO employee);
        Task<IPagedList<EmployeeDTO>> GetEmployees(int pageNumber, int pageSize, string query);
        Task<int?> GetAssignedTerminal(string email);
        Task<EmployeeDTO> GetOperationManager(string email);
        Task UpdateEmployeeOtp(int employeeId, string otp);
        Task<bool> Verifyotp(string otp);
        Task<EmployeeDTO> GetEmployee(int id);
        Task UpdateEmployee(int id, EmployeeDTO model);
        Task<bool> DeactivateOrActiveAccount(int Id);
        string GetNumbers(string phoneNumber);
        Task<bool> SendMailNSms(EmailSetting model);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceHelper _serviceHelper;
        private readonly IRepository<Employee> _repo;
        private readonly IRepository<Terminal> _terminalRepo;
        private readonly IRepository<Wallet> _walletRepo;
        private readonly IRepository<Department> _departmentRepo;
        private readonly IUserService _userSvc;
        private readonly IRoleService _roleSvc;
        private readonly IReferralService _referralSvc;
        private readonly ISMSService _smsSvc;
        private readonly IMailService _mailSvc;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IGuidGenerator _guidGenerator;
        private readonly AppConfig appConfig;
        private readonly UserManager<User> _userManager;
        private readonly IWalletService _walletSvc;
        private readonly IRepository<WalletNumber> _walletNumberRepo;

        private readonly IRepository<CompanyInfo> _companyinfo;

        public EmployeeService(IUnitOfWork unitOfWork,
            IRepository<Employee> employeeRepo,
            UserManager<User> userManager,
            IRepository<Terminal> terminalRepo,
            IRepository<Wallet> walletRepo,
            IRepository<Department> departmentRepo,
            IServiceHelper serviceHelper,
            IUserService userSvc,
            IRoleService roleSvc,
            IReferralService referralSvc,
            ISMSService smsSvc,
            IMailService mailSvc,
            IHostingEnvironment hostingEnvironment,
            IGuidGenerator guidGenerator,
            IOptions<AppConfig> _appConfig,
            IRepository<CompanyInfo> companyinfo,
             IWalletService walletSvc,
             IRepository<WalletNumber> walletNumberRepo)
        {
            _unitOfWork = unitOfWork;
            _repo = employeeRepo;
            _terminalRepo = terminalRepo;
            _walletRepo = walletRepo;
            _departmentRepo = departmentRepo;
            _serviceHelper = serviceHelper;
            _userSvc = userSvc;
            _referralSvc = referralSvc;
            _smsSvc = smsSvc;
            _mailSvc = mailSvc;
            appConfig = _appConfig.Value;
            _hostingEnvironment = hostingEnvironment;
            _guidGenerator = guidGenerator;
            _roleSvc = roleSvc;
            _userManager = userManager;
            _companyinfo = companyinfo;
            _walletSvc = walletSvc;
            _walletNumberRepo = walletNumberRepo;
        }

        private async Task<bool> IsValidTerminal(int? id)
        {
            return await _terminalRepo.ExistAsync(x => x.Id == id);
        }

        private async Task<bool> IsValidDepartment(int? id)
        {
            return await _departmentRepo.ExistAsync(x => x.Id == id);
        }

        private async Task<bool> EmployeeExist(string code)
        {
            return await _repo.ExistAsync(x => x.EmployeeCode == code);
        }

        //public async Task AddEmployee(EmployeeDTO employee)
        //{
        //    if (employee == null)
        //    {
        //        throw await _serviceHelper.GetExceptionAsync("invalid parameter");
        //    }

        //    if (employee.TerminalId != null && !await IsValidTerminal(employee.TerminalId))
        //    {
        //        throw await _serviceHelper.GetExceptionAsync(ErrorConstants.TERMINAL_NOT_EXIST);
        //    }

        //    if (employee.DepartmentId != null && !await IsValidDepartment(employee.DepartmentId))
        //    {
        //        throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DEPARTMENT_NOT_EXIST);
        //    }

        //    employee.EmployeeCode = employee.EmployeeCode.Trim();

        //    if (await _repo.ExistAsync(v => v.EmployeeCode == employee.EmployeeCode))
        //    {
        //        throw await _serviceHelper.GetExceptionAsync(ErrorConstants.EMPLOYEE_EXIST);
        //    }

        //    try
        //    {
        //        _unitOfWork.BeginTransaction();
        //        var currentUserEmail = _serviceHelper.GetCurrentUserEmail();

        //        var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

        //        var user = new User
        //        {
        //            FirstName = employee.FirstName,
        //            LastName = employee.LastName,
        //            MiddleName = employee.MiddleName,
        //            Gender = employee.Gender,
        //            Email = employee.Email,
        //            PhoneNumber = employee.PhoneNumber,
        //            Address = employee.Address,
        //            NextOfKinName = employee.NextOfKin,
        //            NextOfKinPhone = employee.NextOfKinPhone,
        //            EmailConfirmed = true,
        //            PhoneNumberConfirmed = true,
        //            UserName = employee.Email,
        //            ReferralCode = CommonHelper.GenereateRandonAlphaNumeric(),
        //            CompanyId = currentUser.CompanyId
        //        };

        //        var creationStatus = await _userSvc.CreateAsync(user, "123456");

        //        if (creationStatus.Succeeded)
        //        {

        //            var dbRole = await _roleSvc.FindByIdAsync(employee.RoleId);

        //            if (dbRole != null)
        //            {
        //                await _userSvc.AddToRoleAsync(user, dbRole.Name);
        //            }

        //            _repo.Insert(new Employee
        //            {
        //                UserId = user.Id,
        //                EmployeeCode = employee.EmployeeCode,
        //                DateOfEmployment = employee.DateOfEmployment,
        //                DepartmentId = employee.DepartmentId,
        //                TerminalId = employee.TerminalId,
        //                CreatorUserId = _serviceHelper.GetCurrentUserId()
        //            });


        //            await SendAccountEmail(user);

        //        }
        //        else
        //        {
        //            _unitOfWork.Rollback();

        //            throw await _serviceHelper
        //                .GetExceptionAsync(creationStatus.Errors.FirstOrDefault()?.Description);
        //        }
        //        _unitOfWork.Commit();
        //    }
        //    catch (Exception)
        //    {

        //        _unitOfWork.Rollback();
        //        throw;
        //    }
        //}

        public async Task AddEmployee(EmployeeDTO employee)
        {
            if (employee == null)
            {
                throw await _serviceHelper.GetExceptionAsync("invalid parameter");
            }

            if (employee.TerminalId != null && !await IsValidTerminal(employee.TerminalId))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.TERMINAL_NOT_EXIST);
            }

            if (employee.DepartmentId != null && !await IsValidDepartment(employee.DepartmentId))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.DEPARTMENT_NOT_EXIST);
            }

            employee.EmployeeCode = employee.EmployeeCode.Trim();

            if (await _repo.ExistAsync(v => v.EmployeeCode == employee.EmployeeCode))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.EMPLOYEE_EXIST);
            }

            try
            {
                _unitOfWork.BeginTransaction();

                // Create wallet for new customer
                var walletNumber = await _walletSvc.GenerateNextValidWalletNumber();
                var PersistedUser = await _userSvc.FindByEmailAsync(employee.Email);

                _walletNumberRepo.Insert(walletNumber);

                var wallet = new Wallet
                {
                    WalletNumber = walletNumber.WalletPan,
                    CreatorUserId = _serviceHelper.GetCurrentUserId(),
                    Balance = 0.00M,
                    UserType = UserType.Employee.ToString(),
                    TenantId = _serviceHelper.GetTenantId(),
                    //UserId = Convert.ToInt32(PersistedUser.Id),
                };

                _walletSvc.Add(wallet);

                await _unitOfWork.SaveChangesAsync();
       

                var user = new User
                {
                    FirstName = employee.FirstName,
                    LastName = employee.LastName,
                    MiddleName = employee.MiddleName,
                    Gender = employee.Gender,
                    Email = employee.Email,
                    PhoneNumber = employee.PhoneNumber,
                    Address = employee.Address,
                    NextOfKinName = employee.NextOfKin,
                    NextOfKinPhone = employee.NextOfKinPhone,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    UserName = employee.Email,
                    ReferralCode = CommonHelper.GenereateRandonAlphaNumeric(),
                    CompanyId = _serviceHelper.GetTenantId(),
                    LocationId = employee.TerminalId,
                    UserType = UserType.Employee,
                    IsFirstTimeLogin = true,
                    WalletId = wallet.Id,
                };

                var creationStatus = await _userSvc.CreateAsync(user, "123456");

                if (creationStatus.Succeeded)
                {
                    //map user to existing row details
                    var dbRole = await _roleSvc.FindByIdAsync(employee.RoleId);

                    if (dbRole != null)
                    {
                        await _userSvc.AddToRoleAsync(user, dbRole.Name);
                    }

                    _repo.Insert(new Employee
                    {
                        UserId = user.Id,
                        EmployeeCode = employee.EmployeeCode,
                        DateOfEmployment = employee.DateOfEmployment,
                        DepartmentId = employee.DepartmentId,
                        TerminalId = employee.TerminalId,
                        CreatorUserId = _serviceHelper.GetCurrentUserId(),
                        //IsActive = true
                    });

                
                    await _unitOfWork.SaveChangesAsync();
                    // checks for which device 
                    //if (employee.DeviceType == DeviceType.AdminWeb)
                    //{
                    //    await _userSvc.UserDirectActivation(employee.Email);
                    //}
                    await SendAccountEmail(user);

                }
                else
                {
                    _unitOfWork.Rollback();

                    throw await _serviceHelper
                        .GetExceptionAsync(creationStatus.Errors.FirstOrDefault()?.Description);
                }
                _unitOfWork.Commit();
            }
            catch (Exception ex)
            {

                _unitOfWork.Rollback();
                throw;
            }
        }


        private async Task SendAccountEmail(User user)
        {
            try
            {

                var replacement = new StringDictionary
                {
                    ["FirstName"] = user.FirstName,
                    ["UserName"] = user.UserName,
                    ["DefaultPassword"] = "123456",
                    ["TenantName"] = "Seclot",
                };

                var mail = new Mail(appConfig.AppEmail, "Libmot.com: New staff account information", user.Email)
                {
                    BodyIsFile = true,
                    BodyPath = Path.Combine(_hostingEnvironment.ContentRootPath, CoreConstants.Url.AccountActivationEmail)
                };

                await _mailSvc.SendMailAsync(mail, replacement);
            }
            catch (Exception)
            {
            }
        }

        public Employee FirstOrDefault(Expression<Func<Employee, bool>> filter)
        {
            return _repo.FirstOrDefault(filter);
        }

        public IQueryable<Employee> GetAll()
        {
            return _repo.GetAll();
        }

        public string GetNumbers(string phoneNumber)
        {
            var userEmail = _repo.GetAll().Where(x => x.User.PhoneNumber.Trim() == phoneNumber.Trim()).Select(x => x.User.Email).FirstOrDefault();
            return userEmail;
        }

        public Task<EmployeeDTO> GetEmployeesByemailAsync(string email)
        {
            var employees =
                from employee in _repo.GetAllIncluding(x => x.User)

                join department in _departmentRepo.GetAll() on employee.DepartmentId equals department.Id
                into departments
                from department in departments.DefaultIfEmpty()

                join wallet in _walletRepo.GetAll() on employee.User.WalletId equals wallet.Id
                into wallets
                from wallet in wallets.DefaultIfEmpty()

                join terminal in _terminalRepo.GetAll() on employee.TerminalId equals terminal.Id
                into terminals
                from terminal in terminals.DefaultIfEmpty()

                join company in _companyinfo.GetAll() on employee.User.CompanyId equals company.Id
                into companys
                from company in companys.DefaultIfEmpty()

                where employee.User.Email == email

                select new EmployeeDTO
                {
                    Id = employee.Id,
                    DateOfEmployment = employee.DateOfEmployment,
                    FirstName = employee.User.FirstName,
                    LastName = employee.User.LastName,
                    MiddleName = employee.User.MiddleName,
                    Gender = employee.User.Gender,
                    Email = employee.User.Email,
                    PhoneNumber = employee.User.PhoneNumber,
                    Address = employee.User.Address,
                    EmployeePhoto = employee.User.Photo,
                    NextOfKin = employee.User.NextOfKinName,
                    NextOfKinPhone = employee.User.NextOfKinPhone,
                    DepartmentName = department.Name,
                    DepartmentId = department.Id,
                    TerminalId = terminal.Id,
                    TerminalName = terminal.Name,
                    Otp = employee.Otp,
                    OtpIsUsed = employee.OtpIsUsed,
                    EmployeeCode = employee.EmployeeCode,
                    Company = company.Name
                };

            return employees.AsNoTracking().FirstOrDefaultAsync();
        }

        public Task<List<EmployeeDTO>> GetTerminalEmployees(int terminalId)
        {
            var employees =
                from employee in _repo.GetAllIncluding(x => x.User)
                join terminal in _terminalRepo.GetAll() on employee.TerminalId equals terminal.Id
                where terminal.Id == terminalId

                select new EmployeeDTO
                {
                    Id = employee.Id,
                    FirstName = employee.User.FirstName,
                    LastName = employee.User.LastName,
                    Email = employee.User.Email,
                    Otp = employee.Otp,
                    OtpIsUsed = employee.OtpIsUsed,
                    PhoneNumber = employee.User.PhoneNumber
                };

            return employees.AsNoTracking().ToListAsync();
        }
        public async Task<EmployeeDTO> GetOperationManager(string email)
        {


            var terminal = await GetAssignedTerminal(email);
            if (terminal != null)
            {
                var terminalEmployees = await GetAllEmployeeByTerminalId(terminal.GetValueOrDefault());
                foreach (var employee in terminalEmployees)
                {
                    IList<string> userRoles = new List<string>();

                    try
                    {
                        userRoles = await _userSvc.GetUserRolesAsync(employee.Email);
                    }
                    catch
                    {

                    }


                    foreach (var role in userRoles)
                    {
                        if (role == "Operations Manager")
                        {
                            return employee;
                        }
                    }
                }
            }

            return new EmployeeDTO();



        }

        public async Task<bool> Verifyotp(string otp)
        {


            var email = await _userSvc.FindByNameAsync(_serviceHelper.GetCurrentUserEmail());
            var operationManager = await GetOperationManager(email.Email);
            if (operationManager.Otp == otp && !operationManager.OtpIsUsed)
            {
                await UpdateUsedEmployeeOtp(operationManager.Id);
                return true;
            }
            return false;


        }
        public async Task<List<EmployeeDTO>> GetAllEmployeeByTerminalId(int terminalId)
        {

            var employee = await GetTerminalEmployees(terminalId);

            if (employee == null)
            {
                //throw await _helper.GetExceptionAsync(ErrorConstants.EMPLOYEE_NOT_EXIST);
                return new List<EmployeeDTO>();
            }

            return employee;

        }

        public async Task UpdateEmployeeOtp(int employeeId, string otp)
        {
            var employees = await _repo.GetAsync(employeeId);

            if (employees == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.EMPLOYEE_NOT_EXIST);
            }

            employees.Otp = otp;
            employees.OtpIsUsed = false;
            DateTime today = DateTime.Now.Date;
            var otpMaxperday = appConfig.OTPMaxperday != null ? int.Parse(appConfig.OTPMaxperday) : 2;


            if (employees.OTPLastUsedDate == today && employees.OtpNoOfTimeUsed == otpMaxperday)
            {
                throw await _serviceHelper.GetExceptionAsync("You have exceeded the maximum number of OTP for a day");
            }
            else
            {
                //if (employees.OTPLastUsedDate == null)
                //{
                //    employees.OTPLastUsedDate = today;
                //    employees.OtpNoOfTimeUsed = 1;
                //}
                //else if (employees.OTPLastUsedDate != today)
                //{
                //    employees.OTPLastUsedDate = today;
                //    employees.OtpNoOfTimeUsed = 1;
                //}
                //else if (employees.OTPLastUsedDate == today)
                //{
                //    employees.OtpNoOfTimeUsed = employees.OtpNoOfTimeUsed.GetValueOrDefault() + 1;
                //}


            }



            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateUsedEmployeeOtp(int employeeId)
        {
            var employees = await _repo.GetAsync(employeeId);

            if (employees == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.EMPLOYEE_NOT_EXIST);
            }

            employees.OtpIsUsed = true;
            DateTime today = DateTime.Now.Date;
            var otpMaxperday = appConfig.OTPMaxperday != null ? int.Parse(appConfig.OTPMaxperday) : 2;

            if (employees.OTPLastUsedDate == today && employees.OtpNoOfTimeUsed == otpMaxperday)
            {
                throw await _serviceHelper.GetExceptionAsync("You have exceeded the maximum number of OTP for a day");
            }
            else
            {
                if (employees.OTPLastUsedDate == null)
                {
                    employees.OTPLastUsedDate = today;
                    employees.OtpNoOfTimeUsed = 1;
                }
                else if (employees.OTPLastUsedDate != today)
                {
                    employees.OTPLastUsedDate = today;
                    employees.OtpNoOfTimeUsed = 1;
                }
                else if (employees.OTPLastUsedDate == today)
                {
                    employees.OtpNoOfTimeUsed = employees.OtpNoOfTimeUsed.GetValueOrDefault() + 1;
                }


            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IPagedList<EmployeeDTO>> GetEmployees(int pageNumber, int pageSize, string query)
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);
            try
            {
                var employees =
                (from employee in _repo.GetAllIncluding(x => x.User)

                 join department in _departmentRepo.GetAll() on employee.DepartmentId equals department.Id
                 into departments
                 from department in departments.DefaultIfEmpty()

                 join terminal in _terminalRepo.GetAll() on employee.TerminalId equals terminal.Id
                 into terminals
                 from terminal in terminals.DefaultIfEmpty()

                 let userRole = employee.User == null ? Enumerable.Empty<string>() : _userSvc.GetUserRoles(employee.User).Result

                 where employee.User.CompanyId == currentUser.CompanyId

                 where string.IsNullOrWhiteSpace(query) ||
                 (
                    employee.EmployeeCode.Contains(query) ||
                    employee.User.FirstName.Contains(query) ||
                    employee.User.LastName.Contains(query) ||
                    //(employee.User.FirstName + " " + employee.User.LastName).Contains(query) ||
                    employee.User.PhoneNumber.Contains(query) ||
                    employee.User.Email.Contains(query) ||
                    employee.Terminal.Name.Contains(query) ||
                    //string.Join(",", userRole).Contains(query) ||
                    employee.User.NextOfKinName.Contains(query) ||
                    employee.User.NextOfKinPhone.Contains(query)
                 )
                 select new EmployeeDTO
                 {
                     Id = employee.Id,
                     DateOfEmployment = employee.DateOfEmployment,
                     FirstName = employee.User.FirstName,
                     LastName = employee.User.LastName,
                     MiddleName = employee.User.MiddleName,
                     Gender = employee.User.Gender,
                     Email = employee.User.Email,
                     PhoneNumber = employee.User.PhoneNumber,
                     Address = employee.User.Address,
                     EmployeePhoto = employee.User.Photo,
                     NextOfKin = employee.User.NextOfKinName,
                     NextOfKinPhone = employee.User.NextOfKinPhone,
                     DepartmentName = department.Name,
                     DepartmentId = department.Id,
                     TerminalId = terminal.Id,
                     TerminalName = terminal.Name,
                     EmployeeCode = employee.EmployeeCode,
                     RoleName = string.Join(",", userRole),
                     LockoutEnabled = employee.User.LockoutEnabled,
                     UserId = employee.UserId.ToString()
                 }).ToList();

                foreach (var source in employees.Where(x => x.RoleName == "Operations Manager"))

                    source.RoleName = "Terminal Manager";

                return employees.ToPagedList(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<EmployeeDTO> GetEmployee(int id)
        {
            var employee = _repo.GetAllIncluding(x => x.User).FirstOrDefault(x => x.Id == id);

            var employeeDto = new EmployeeDTO
            {
                Id = employee.Id,
                DateOfEmployment = employee.DateOfEmployment,
                FirstName = employee.User.FirstName,
                LastName = employee.User.LastName,
                MiddleName = employee.User.MiddleName,
                Gender = employee.User.Gender,
                Email = employee.User.Email,
                PhoneNumber = employee.User.PhoneNumber,
                Address = employee.User.Address,
                EmployeePhoto = employee.User.Photo,
                NextOfKin = employee.User.NextOfKinName,
                NextOfKinPhone = employee.User.NextOfKinPhone,
                DepartmentId = employee.DepartmentId,
                TerminalId = employee.TerminalId,
                EmployeeCode = employee.EmployeeCode,
            };

            var userRole = _userSvc.GetUserRoles(employee.User).Result.FirstOrDefault();

            if (!string.IsNullOrEmpty(userRole))
            {
                var role = await _roleSvc.FindByName(userRole);
                employeeDto.RoleId = role.Id;
                employeeDto.RoleName = role.Name;
            }

            return employeeDto;
        }


        public async Task<int?> GetAssignedTerminal(string email)
        {
            var employee = await GetEmployeesByemailAsync(email);
            return employee?.TerminalId;
        }

        public async Task UpdateEmployee(int id, EmployeeDTO model)
        {
            var employee = _repo.Get(id);

            var user = await _userSvc.FindFirstAsync(x => x.Id == employee.UserId);

            if (user is null)
            {
                throw new EntityNotFoundException(typeof(User), id);
            }

            employee.EmployeeCode = model.EmployeeCode;
            employee.DepartmentId = model.DepartmentId;
            employee.TerminalId = model.TerminalId;

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.MiddleName = model.MiddleName;
            user.Gender = model.Gender;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.NextOfKinName = model.NextOfKin;
            user.NextOfKinPhone = model.NextOfKinPhone;


            if (model.RoleId != 0)
            {
                var newRole = await _roleSvc.FindByIdAsync(model.RoleId);
                if (newRole != null && !await _userSvc.IsInRoleAsync(user, newRole.Name))
                {
                    await _userSvc.RemoveFromRolesAsync(user, await _userSvc.GetUserRoles(user));
                    await _userSvc.AddToRoleAsync(user, newRole.Name);
                }
            }

            await _userSvc.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> DeactivateOrActiveAccount(int Id)
        {
            var getuser = _repo.Get(Id);

            var result = getuser.UserId;

            var user = await _userManager.FindByIdAsync(result.ToString());
            if (user.LockoutEnabled == false)
            {
                user.LockoutEnabled = true;
            }
            else if (user.LockoutEnabled == true)
            {
                user.LockoutEnabled = false;
            };
            await _userManager.UpdateAsync(user);
            return true;
        }


        public async Task<bool> SendMailNSms(EmailSetting model)
        {
            model.EmailFrom = model.EmailFrom;

            model.SenderName = model.EmailFrom;
            //model.MJ_APIKEY_PRIVATE = appConfig.MJ_APIKEY_PUBLIC;
            //model.MJ_APIKEY_PUBLIC = appConfig.MJ_APIKEY_PRIVATE;
            model.EmailTo = model.EmailFrom;
            model.Subject = model.EmailFrom;
            model.IsSent = false;

            try
            {

                if (model.SenderType == 1)
                {

                    //Send sms and email containing account details
                    string smsMessage = $"Recieve of test quantity has been verified. Awaiting your approval";

                    _smsSvc.SendSMSNow(model.Body, "LIBMOEXPRES", recipient: model.ToPhoneContact.ToNigeriaMobile());

                    model.IsSent = true;
                }
                else if (model.SenderType == 2)
                {
                    var replacement = new StringDictionary
                    {
                        ["FirstName"] = "Oluwasegun",
                        ["UserName"] = "Ayodele",
                        ["DefaultPassword"] = "123456"
                    };
                    string pathToHtmlTemplate = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Content", CoreConstants.Url.AccountActivationEmail);
                    string templateContent = File.ReadAllText(pathToHtmlTemplate);


                    var mail = new Mail("noreply@vet.seclot.com", "Seclot.com: New staff account information", "shextem2008@gmail.com")
                    {
                        BodyIsFile = true,
                        BodyPath = pathToHtmlTemplate
                        //BodyPath = Path.Combine(_hostingEnvironment.ContentRootPath, CoreConstants.Url.AccountActivationEmail)
                    };

                    //model.IsSent = await _mailSvc.UseMailJetB(mail, replacement, model);
                    //model.IsSent = await _mailSvc.UseMailJet(mail, replacement, model);
                    //await _mailSvc.SendMailAsync(mail, replacement);
                    if (model.IsSent) ;
                    // context.Add(model);
                }

                return model.IsSent;
            }
            catch (Exception ex)
            {
                throw;

            }
            return model.IsSent;

        }


    }
}