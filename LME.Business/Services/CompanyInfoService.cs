using IPagedList;
using LME.Core.Configuration;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.Core.Exceptions;
using LME.Core.Utils;
using LME.Core.Utils.Enums;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Messaging.Email;
using LME.Messaging.Sms;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace LME.Business.Services
{
    public interface ICompanyInfo
    {
        Task AddCompanyInfo(CompanyInfoDTO companyInfo);
        Task UpdateCompanyInfo(int id, CompanyInfoDTO companyInfo);
        Task<IPagedList<CompanyInfoDTO>> GetcompanyInfo(int page, int size, string query = null);
        Task<CompanyInfoDTO> GetcompanyInfoById(int id);
        Task<CompanyInfoDTO> GetcompanyInfoA();
        Task<CompanyInfoDTO> GetcompanyInfoByName(string name);
        Task RemoveCompanyInfo(int id);

    }

    public class CompanyInfoService : ICompanyInfo
    {
        private readonly IRepository<CompanyInfo> _companyInforepo;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRoleService _roleService;
        private readonly RoleManager<Role> _roleManager;
        private readonly IEmployeeService _employeeService;
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userSvc;
        private readonly IRepository<Employee> _repo;
        private readonly IRoleService _roleSvc;
        private readonly IAppMenu _appMenu;
        private readonly IMailService _mailSvc;
        private readonly ISMSService _smsSvc;
        private readonly AppConfig _appConfig;
        public CompanyInfoService(IRepository<CompanyInfo> CompanyInforepo, IServiceHelper serviceHelper, IUnitOfWork unitOfWork, IRoleService roleService,
            RoleManager<Role> roleManager, IEmployeeService employeeService, UserManager<User> userManager, IUserService userSvc, IRepository<Employee> employeeRepo, IMailService mailSvc,
            ISMSService smsSvc,
            IRoleService roleSvc, IAppMenu appMenu, IOptions<AppConfig> appConfig
            )
        {
            _companyInforepo = CompanyInforepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _roleService = roleService;
            _roleManager = roleManager;
            _employeeService = employeeService;
            _userManager = userManager;
            _userSvc = userSvc;
            _repo = employeeRepo;
            _roleSvc = roleSvc;
            _appMenu = appMenu;
            _mailSvc = mailSvc;
            _smsSvc = smsSvc;
            _appConfig = appConfig.Value;
        }


        public async Task AddCompanyInfo(CompanyInfoDTO companyInfo)
        {
            companyInfo.Name = companyInfo.Name.Trim();

            if (await _companyInforepo.ExistAsync(c => c.Name == companyInfo.Name))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.COMPANYINFO_EXIST);
            }
           
            // Save new company to the database
            _companyInforepo.Insert(new CompanyInfo
            {
                Name = companyInfo.Name,
                Address = companyInfo.Address,
                Email = companyInfo.Email,
                ContactPerson = companyInfo.ContactPerson,
                ContactName = companyInfo.ContactName,
                PilotPayrollDate = companyInfo.PilotPayrollDate,
                transportVat = companyInfo.transportVat,
                BranchedFrom = companyInfo.BranchedFrom,
                Days = companyInfo.Days
            });
            await _unitOfWork.SaveChangesAsync();

            // Retrieve just saved company by name
            var newAdded = await GetcompanyInfoByName(companyInfo.Name);

            try {
                _unitOfWork.BeginTransaction();

                // Add admin role for new company
                var dbrol = new Role
                {
                    IsActive = true,
                    Name = "Admin" + '-' + newAdded.Id,
                    RolesDescription = "Admin",
                    CompanyInfoId = newAdded.Id
                };

                _roleManager.CreateAsync(dbrol);

                // Add admin account for new company
                var user = new User
                {
                    FirstName = companyInfo.Name,
                    LastName = "Administrator",
                    MiddleName = "",
                    Gender = 0,
                    Email = companyInfo.Email,
                    PhoneNumber = companyInfo.ContactName,
                    Address = companyInfo.Address,
                    NextOfKinName = null,
                    NextOfKinPhone = null,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    UserName = companyInfo.Email,
                    ReferralCode = CommonHelper.GenereateRandonAlphaNumeric(),
                    UserType = 0,
                    CreationTime = DateTime.Now,
                    IsFirstTimeLogin = false,
                    CompanyId = newAdded.Id
                };

                var creationStatus = await _userSvc.CreateAsync(user, "123456");

                var createdRole = "Admin" + '-' + newAdded.Id;

                if (creationStatus.Succeeded)
                {
                    var dbRole = await _roleSvc.FindByName(createdRole);

                    
                    if (dbRole != null)
                    {
                        // Add admin role to DB
                        await _userSvc.AddToRoleAsync(user, "Administrator");
                    }

                    var newGuid = Guid.NewGuid().ToString("N").Substring(1, 6);
                    var newDate = DateTime.Now;

                    // Create Employee account for Admin account
                    _repo.Insert(new Employee
                    {
                        UserId = user.Id,
                        EmployeeCode = newGuid,
                        DateOfEmployment = newDate,
                        DepartmentId =4,
                        TerminalId = 4,
                        CreatorUserId = _serviceHelper.GetCurrentUserId()
                    });

                    // Send sms and email conataining account details
                    string smsMessage = $"Hello your login email and password are {user.Email} and 123456 respectively";
                    _smsSvc.SendSMSNow(smsMessage, recipient: newAdded.ContactName.ToNigeriaMobile());
                    
                    if (newAdded.Email != null)
                    {
                        var mail = new Mail(_appConfig.AppEmail, "New Company Login Details!", newAdded.Email)
                        {
                            Body = smsMessage
                        };
                        _mailSvc.SendMail(mail);
                    }

                    //creating claim for roles
                    //get all from appmenuitemaccess where defaultsetup is true
                    var claimNames = await _appMenu.GetAllMenuItemsAccess();
                    var menuItem = await _appMenu.GetAllMenuItems();
                    var defaultSetup = claimNames.Where(x => x.SetupDefault == true);

                    //var defaultSetups = (Claim)claimNames.Where(x => x.SetupDefault == true);

                    var mapToMenuItem = defaultSetup.Where(x => x.AppMenuId == 1);

                    // insert claims into asproleclaim with for each
                    //foreach (var item in defaultSetup)
                    //{
                    //    //await _roleManager.AddClaimAsync(dbrol, (Claim)defaultSetup.Select(x => x.ClaimName);

                    //    //await _roleManager.AddClaimAsync(dbrol, new Claim(ClaimTypes.Role as string, "Permission" as string));

                    //    var vpermision = item.IsActive ? Permission.Permission : Permission.NotPermitted;
                    //    await _roleManager.AddClaimAsync(dbrol, new Claim(vpermision.ToString() as string, item.ClaimName.ToString() as string));
                    //}
                    //await SendAccountEmail(user);

                }
                else
                {
                    _unitOfWork.Rollback();

                    throw await _serviceHelper
                        .GetExceptionAsync(creationStatus.Errors.FirstOrDefault()?.Description);
                }
                //_unitOfWork.Commit();

            }
            catch (Exception ex)
            {
                var eee = ex.Message;
                _unitOfWork.Rollback();
                throw;

            }
            
        }

        public async Task UpdateCompanyInfo(int id, CompanyInfoDTO companyInfo)
        {
            var model = await _companyInforepo.GetAsync(id);

            if (model == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.COMPANYINFO_NOT_EXIST);
            }
            model.Name = companyInfo.Name;
            model.Address = companyInfo.Address;
            model.Email = companyInfo.Email;
            model.ContactPerson = companyInfo.ContactPerson;
            model.ContactName = companyInfo.ContactName;
            model.PilotPayrollDate = companyInfo.PilotPayrollDate;
            model.transportVat = companyInfo.transportVat;
            model.BranchedFrom = companyInfo.BranchedFrom;
            model.Days = companyInfo.Days;

            await _companyInforepo.UpdateAsync(model);

            await _unitOfWork.SaveChangesAsync();
        }

        public Task<IPagedList<CompanyInfoDTO>> GetcompanyInfo(int page, int size, string query = null)
        {
            var companyInfos =
                from CompanyInfo in _companyInforepo.GetAll()
                where query == null || CompanyInfo.Name.Contains(query)
                select new CompanyInfoDTO
                {
                    Id = CompanyInfo.Id,
                    Name = CompanyInfo.Name,
                    Address = CompanyInfo.Address,
                    Email = CompanyInfo.Email,
                    ContactPerson = CompanyInfo.ContactPerson,
                    ContactName = CompanyInfo.ContactName,
                    PilotPayrollDate = CompanyInfo.PilotPayrollDate,
                     transportVat = CompanyInfo.transportVat,
                    BranchedFrom = CompanyInfo.BranchedFrom,
                    Days = CompanyInfo.Days
                };
            return companyInfos.AsTracking().ToPagedListAsync(page, size);
        }

        public async Task<CompanyInfoDTO> GetcompanyInfoById(int id)
        {
            var companyInfo = await _companyInforepo.GetAsync(id);

            if (companyInfo == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.COMPANYINFO_NOT_EXIST);
            }

            return new CompanyInfoDTO
            {
                Id = companyInfo.Id,
                Name = companyInfo.Name,
                Address = companyInfo.Address,
                Email = companyInfo.Email,
                ContactPerson = companyInfo.ContactPerson,
                ContactName = companyInfo.ContactName,
                PilotPayrollDate = companyInfo.PilotPayrollDate,
                transportVat = companyInfo.transportVat,             
                BranchedFrom = companyInfo.BranchedFrom,
                Days = companyInfo.Days
            };
        }

        public async Task<CompanyInfoDTO> GetcompanyInfoA()
        {
            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);

            var companyInfo = await _companyInforepo.GetAsync((int)currentUser.CompanyId);

            if (companyInfo == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.COMPANYINFO_NOT_EXIST);
            }

            return new CompanyInfoDTO
            {
                Id = companyInfo.Id,
                Name = companyInfo.Name,
                Address = companyInfo.Address,
                Email = companyInfo.Email,
                ContactPerson = companyInfo.ContactPerson,
                ContactName = companyInfo.ContactName,
                PilotPayrollDate = companyInfo.PilotPayrollDate,
                transportVat = companyInfo.transportVat,
                BranchedFrom = companyInfo.BranchedFrom,
                Days = companyInfo.Days
            };
        }

        public async Task<CompanyInfoDTO> GetcompanyInfoByName(string name)
        {

            var companyInfo = await _companyInforepo.FirstOrDefaultAsync(x => x.Name == name);

            if (companyInfo == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.COMPANYINFO_NOT_EXIST);
            }

            return new CompanyInfoDTO
            {
                Id = companyInfo.Id,
                Name = companyInfo.Name,
                Address = companyInfo.Address,
                Email = companyInfo.Email,
                ContactPerson = companyInfo.ContactPerson,
                ContactName = companyInfo.ContactName,
                PilotPayrollDate = companyInfo.PilotPayrollDate,
                BranchedFrom = companyInfo.BranchedFrom,
                Days = companyInfo.Days
            };
        }

        public async Task RemoveCompanyInfo(int id)
        {
            var model = await _companyInforepo.GetAsync(id);

            if (model == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.COMPANYINFO_NOT_EXIST);
            }

            _companyInforepo.Delete(model);

            await _unitOfWork.SaveChangesAsync();
        }

    }
}



