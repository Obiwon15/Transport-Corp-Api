using IPagedList;
using LME.Core;
using LME.Core.Configuration;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.Core.Exceptions;
using LME.Core.Utils;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Messaging.Email;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LME.Data.efCore.Context;
using LME.Data.Utils.Extensions;
using Microsoft.EntityFrameworkCore;
using LME.Core.Entities.Enums;

namespace LME.Business.Services
{
    public interface IAgentsService
    {
        Task AddAgent(AgentDTO agent);
        Task<AgentDTO> GetAgent(int id);
        Task UpdateAgent(int id, AgentDTO agent);
        Task<IPagedList<AgentDTO>> GetAgents(int pageNumber, int pageSize, string search);
        Task<IPagedList<AgentTransactionDTO>> GetAgentTransaction(int id, int pageNumber, int pageSize, string search = null);
        Task<decimal> PayAgent(int id, decimal amount);
        Task<decimal> GetWalBal(int id);
        Task AddApplicant(AgentDTO agent);
        Task<IPagedList<AgentDTO>> GetAgentApplicants(int pageNumber, int pageSize, string search);
        Task ApproveApplicant(int Id);
        Task DenyApplicant(int Id);
        Task<IPagedList<AgentDTO>> AgentReports(int AgentId, DateTime StartDate, DateTime EndDate, int pageNumber, int pageSize, string search = null);
        Task<IPagedList<SeatManagementDTO>> GetTransactionsPaymentMethodReports(int AgentId, DateTime StartDate, DateTime EndDate, int pageNumber, int pageSize, string search = null);
        Task<List<AgentDTO>> AgentBookingDetail(int AgentId);



    }
    public class AgentsService : IAgentsService
    {
        private readonly IRepository<Agent> _agntRepo;
        //Abayomi added is line of code
        private readonly IRepository<Booking> _allBookins;
        //Abayomi added is line of code
        private readonly IRepository<AgentApplicant> _agntAppRepo;
        private readonly IRepository<AgentTransaction> _agntTrans;
        private readonly IRepository<AgentWallet> _agntWallet;
        private readonly IServiceHelper _serviceHelper;
        private readonly IRepository<AgentLocation> _agntLocRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userSvc;
        private readonly IRoleService _roleSvc;
        private readonly AppConfig _appConfig;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IMailService _mailSvc;
        public AgentsService(IRepository<Agent> agntRepo, IRepository<AgentApplicant> agntAppRepo, IRepository<AgentTransaction> agntTrans,
            IRepository<AgentWallet> agntWallet, IServiceHelper serviceHelper, IUnitOfWork unitOfWork,
            IUserService userSvc, IRoleService roleSvc, IHostingEnvironment hostingEnvironment,
            IMailService mailSvc, IRepository<AgentLocation> agntLocRepo, IRepository<Booking> allBookins)
        {
            //Abayomi added is line of code
            _allBookins = allBookins;
            //Abayomi added is line of code
            _agntRepo = agntRepo;
            _serviceHelper = serviceHelper;
            _unitOfWork = unitOfWork;
            _userSvc = userSvc;
            _roleSvc = roleSvc;
            _hostingEnvironment = hostingEnvironment;
            _mailSvc = mailSvc;
            _agntLocRepo = agntLocRepo;
            _agntTrans = agntTrans;
            _agntWallet = agntWallet;
            _agntAppRepo = agntAppRepo;
        }
        public async Task AddAgent(AgentDTO agent)
        {
            if (agent == null)
            {
                throw await _serviceHelper.GetExceptionAsync("invalid parameter");
            }
            if (agent != null && !(await _agntLocRepo.ExistAsync(v => v.Id == agent.AgentLocationId)))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.AGENT_NOT_EXIST);
            }

            try
            {
                _unitOfWork.BeginTransaction();

                var user = new User
                {
                    FirstName = agent.FirstName,
                    LastName = agent.LastName,
                    MiddleName = agent.MiddleName,
                    Gender = agent.Gender,
                    Email = agent.Email,
                    PhoneNumber = agent.PhoneNumber,
                    Address = agent.Address,
                    NextOfKinName = agent.NextOfKin,
                    NextOfKinPhone = agent.NextOfKinPhone,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    UserName = agent.Email,
                    UserType = Core.Entities.Enums.UserType.Agent,
                    ReferralCode = CommonHelper.GenereateRandonAlphaNumeric()
                };

                var creationStatus = await _userSvc.CreateAsync(user, "123456");

                if (creationStatus.Succeeded)
                {

                    var dbRole = await _roleSvc.FindByIdAsync(20);

                    if (dbRole != null)
                    {
                        await _userSvc.AddToRoleAsync(user, dbRole.Name);
                    }

                    _agntRepo.Insert(new Agent
                    {
                        UserId = user.Id,
                        AgentLocationId = agent.AgentLocationId,
                        CompanyName = $"{agent.FirstName} {agent.LastName}",
                        CompanyEmail = agent.Email,
                        CreationTime = DateTime.Now,
                        IsDeleted = false
                    });
                    //await SendAccountEmail(user);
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
                    ["DefaultPassword"] = "123456"
                };

                var mail = new Mail(_appConfig.AppEmail, "Libmot.com: New Agent account information", user.Email)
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
        public async Task UpdateAgent(int id, AgentDTO model)
        {
            var agent = _agntRepo.Get(id);

            var user = await _userSvc.FindFirstAsync(x => x.Id == agent.UserId);

            if (user is null)
            {
                throw new EntityNotFoundException(typeof(User), id);
            }

            agent.AgentLocationId = agent.AgentLocationId;
            //agent.AgentCommissionId = agent.AgentCommissionId;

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

        public async Task<IPagedList<AgentDTO>> GetAgents(int pageNumber, int pageSize, string search)
        {
            var agents =
                (from agent in _agntRepo.GetAllIncluding(x => x.User)
                 join AgntLoc in _agntLocRepo.GetAll() on agent.AgentLocationId equals AgntLoc.Id

                 let userRole = agent.User == null ? Enumerable.Empty<string>() : _userSvc.GetUserRoles(agent.User).Result

                 where string.IsNullOrWhiteSpace(search) ||
                 (agent.User.FirstName.Contains(search) ||
                     agent.User.LastName.Contains(search) ||
                     agent.User.Email.Contains(search) ||
                     agent.User.PhoneNumber.Contains(search))
                 select new AgentDTO
                 {
                     Id = agent.Id,
                     FullName = agent.User.FirstName + " " + agent.User.LastName,
                     FirstName = agent.User.FirstName,
                     LastName = agent.User.LastName,
                     MiddleName = agent.User.MiddleName,
                     Gender = agent.User.Gender,
                     Email = agent.User.Email,
                     PhoneNumber = agent.User.PhoneNumber,
                     Address = agent.User.Address,
                     NextOfKin = agent.User.NextOfKinName,
                     NextOfKinPhone = agent.User.NextOfKinPhone,
                     AgentLocationName = AgntLoc.Name,
                     RoleName = string.Join(",", userRole),

                     //for corporate agents
                     CompanyName = agent.CompanyName,
                     NatureOfBusiness = agent.NatureOfBusiness,
                     CompanyAddress = agent.CompanyAddress,
                     CompanyEmail = agent.CompanyEmail,
                     CompanyPhoneNumber = agent.CompanyPhoneNumber,
                     AgentType = agent.AgentType
                 }).ToList();

            return agents.ToPagedList(pageNumber, pageSize);
        }

        public async Task<AgentDTO> GetAgent(int id)
        {
            var agent = _agntRepo.GetAllIncluding(x => x.User).FirstOrDefault(x => x.Id == id);

            var agentDto = new AgentDTO
            {
                Id = agent.Id,
                FirstName = agent.User.FirstName,
                LastName = agent.User.LastName,
                MiddleName = agent.User.MiddleName,
                Gender = agent.User.Gender,
                Email = agent.User.Email,
                PhoneNumber = agent.User.PhoneNumber,
                Address = agent.User.Address,
                NextOfKin = agent.User.NextOfKinName,
                NextOfKinPhone = agent.User.NextOfKinPhone,
                AgentLocationId = agent.AgentLocationId,

                //for corporate agents
                CompanyName = agent.CompanyName,
                NatureOfBusiness = agent.NatureOfBusiness,
                CompanyAddress = agent.CompanyAddress,
                CompanyEmail = agent.CompanyEmail,
                CompanyPhoneNumber = agent.CompanyPhoneNumber,
                AgentType = agent.AgentType
            };

            var userRole = _userSvc.GetUserRoles(agent.User).Result.FirstOrDefault();

            if (!string.IsNullOrEmpty(userRole))
            {
                var role = await _roleSvc.FindByName(userRole);
                agentDto.RoleId = role.Id;
            }

            return agentDto;
        }
        public async Task<IPagedList<AgentTransactionDTO>> GetAgentTransaction(int id, int pageNumber, int pageSize, string search)
        {
            var getall = from trans in _agntTrans.GetAll().Where(c => c.AgentId == id)
                         join wallet in _agntWallet.GetAll() on trans.AgentId equals wallet.AgentId
                         where string.IsNullOrWhiteSpace(search) ||
                         (trans.TransactionDate.ToString().Contains(search) ||
                         trans.TransactionTypes.ToString().Contains(search) ||
                         wallet.Amount.ToString().Contains(search) ||
                         trans.Amount.ToString().Contains(search))
                         select new AgentTransactionDTO
                         {
                             AgentId = trans.AgentId,
                             WalletBalance = wallet.Amount,
                             TransactionTime = trans.TransactionDate,
                             TransactionTypes = trans.TransactionTypes,
                             Transaction = trans.TransactionTypes.ToString(),
                             Amount = trans.Amount,
                             BookingReferenceCode = trans.BookingReferenceCode ?? "None"
                         };

            return getall.ToPagedList(pageNumber, pageSize);
        }
        public async Task<decimal> GetWalBal(int id)
        {
            var getcurrentbal = _agntWallet.GetAll().Where(c => c.AgentId == id).FirstOrDefault();
            return getcurrentbal.Amount;
        }
        public async Task<decimal> PayAgent(int id, decimal amount)
        {
            var getcurrentbal = _agntWallet.GetAll().Where(c => c.AgentId == id).FirstOrDefault();

            getcurrentbal.Amount = getcurrentbal.Amount - amount;

            await _unitOfWork.SaveChangesAsync();

            var newbalance = getcurrentbal.Amount;

            _agntTrans.Insert(new AgentTransaction
            {
                AgentId = getcurrentbal.AgentId,
                TransactionDate = DateTime.Now,
                TransactionTypes = Core.Entities.Enums.TransactionType.Debit,
                Amount = amount
            });

            await _unitOfWork.SaveChangesAsync();

            return newbalance;
        }
        public async Task AddApplicant(AgentDTO agent)
        {
            if (agent == null)
            {
                throw await _serviceHelper.GetExceptionAsync("invalid parameter");
            }
            _agntAppRepo.Insert(new AgentApplicant
            {
                FirstName = agent.FirstName,
                MiddleName = agent.MiddleName,
                LastName = agent.LastName,
                Address = agent.Address,
                CreationTime = DateTime.Now,
                Email = agent.Email,
                Gender = agent.Gender,
                PhoneNumber = agent.PhoneNumber,
                NextOfKin = agent.NextOfKin,
                NextOfKinPhone = agent.NextOfKinPhone,
                Username = agent.Email,
                IsActive = false,
                AgentStatus = Core.Domain.Entities.Enums.AgentStatus.Pending
            });

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task ApproveApplicant(int Id)
        {
            //Gets applicant
            var applicant = _agntAppRepo.Get(Id);

            var active = new AgentDTO
            {
                FirstName = applicant.FirstName,
                MiddleName = applicant.MiddleName,
                LastName = applicant.LastName,
                Address = applicant.Address,
                Email = applicant.Email,
                Gender = applicant.Gender,
                PhoneNumber = applicant.PhoneNumber,
                NextOfKin = applicant.NextOfKin,
                NextOfKinPhone = applicant.NextOfKinPhone,
                AgentLocationId = 1
            };

            applicant.IsActive = true;
            applicant.TransactionDate = DateTime.Now;
            applicant.AgentStatus = Core.Domain.Entities.Enums.AgentStatus.Approved;
            await AddAgent(active);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task DenyApplicant(int Id)
        {
            //Gets applicant
            var applicant = _agntAppRepo.Get(Id);
            applicant.IsActive = false;
            applicant.TransactionDate = DateTime.Now;
            applicant.AgentStatus = Core.Domain.Entities.Enums.AgentStatus.Denied;
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IPagedList<AgentDTO>> GetAgentApplicants(int pageNumber, int pageSize, string search)
        {
            var get = from agent in _agntAppRepo.GetAll()
                      where string.IsNullOrWhiteSpace(search) ||
                        (agent.FirstName.Contains(search) ||
                        agent.Email.Contains(search) ||
                        agent.PhoneNumber.ToString().Contains(search))

                      select new AgentDTO
                      {
                          Id = agent.Id,
                          FullName = agent.FirstName + " " + agent.MiddleName + " " + agent.LastName,
                          FirstName = agent.FirstName,
                          LastName = agent.LastName,
                          MiddleName = agent.MiddleName,
                          Gender = agent.Gender,
                          Genders = agent.Gender.ToString(),
                          Email = agent.Email,
                          PhoneNumber = agent.PhoneNumber,
                          Address = agent.Address,
                          NextOfKin = agent.NextOfKin,
                          NextOfKinPhone = agent.NextOfKinPhone,
                          Username = agent.Username,
                          AgentStatusText = agent.AgentStatus.ToString(),
                          TransactionDate = agent.TransactionDate,
                          CreationTime = agent.CreationTime
                      };

            return get.ToPagedList(pageNumber, pageSize);
        }

        public async Task<IPagedList<AgentDTO>> AgentReports(int AgentId, DateTime StartDate, DateTime EndDate, int pageNumber, int pageSize, string search = null)
        {
            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<AgentDTO>
             (@"Exec Sp_AgentReport", StartDate, EndDate, AgentId);

            return reports.ToPagedList(pageNumber, pageSize);


            //if (AgentId == 0)
            //{
            //    var agents = (from agent in _agntRepo.GetAllIncluding(x => x.User)
            //                  join agentTrans in _agntTrans.GetAll() on agent.Id equals agentTrans.AgentId
            //                  where agentTrans.CreationTime >= StartDate && agentTrans.CreationTime <= EndDate
            //                  select new AgentDTO
            //                  {
            //                      FirstName = agent.User.FirstName,
            //                      LastName = agent.User.LastName,
            //                      FullName = agent.User.FirstName + " " + agent.User.LastName,
            //                      Email = agent.User.Email,
            //                      BookingReferenceCode = agentTrans.BookingReferenceCode?? "No Reference Code",
            //                      TransactionDate = agentTrans.TransactionDate
            //                  });

            //return agents.ToPagedList(pageNumber, pageSize);
            //}
            //else
            //{
            ////Get Agent Details
            //var agent = _agntRepo.Get(AgentId);

            //var user = await _userSvc.FindFirstAsync(x => x.Id == agent.UserId);

            //var agentreport = from agents in _agntTrans.GetAll()
            //                  where agents.AgentId == AgentId && agents.CreationTime >= StartDate
            //                  && agents.CreationTime <= EndDate

            //                  select new AgentDTO
            //                  {
            //                      FirstName = user.FirstName,
            //                      LastName = user.LastName,
            //                      FullName = user.FirstName + " " + user.LastName,
            //                      Email = user.Email,
            //                      BookingReferenceCode = agents.BookingReferenceCode?? "No Reference Code",
            //                      TransactionDate = agents.TransactionDate
            //                  };

            //return agentreport.ToPagedList(pageNumber, pageSize);
        }

        public async Task<IPagedList<SeatManagementDTO>> GetTransactionsPaymentMethodReports(int AgentId, DateTime StartDate, DateTime EndDate, int pageNumber, int pageSize, string search = null)
        {
            var agent = _agntRepo.GetAll().Where(x => x.Id == AgentId).FirstOrDefault();
            var user = await _userSvc.FindFirstAsync(x => x.Id == agent.UserId);
            if (user.Email.Contains("plentywaka"))
            {
                AgentId = Convert.ToInt32(PaymentMethod.PlentyWakaPay);
            }

            var reports = await _unitOfWork
             .GetDbContext<ApplicationDbContext>()
             .Database.ExecuteSqlToObject<SeatManagementDTO>
             (@"Exec Sp_PartnerReport", StartDate, EndDate, AgentId);

            return reports.ToPagedList(pageNumber, pageSize);

        }

        public Task<List<AgentDTO>> AgentBookingDetail(int AgentId)
        {
            var agents = from agent in _agntRepo.GetAllIncluding(x => x.User)
                         join agentTrans in _agntTrans.GetAll() on agent.Id equals agentTrans.AgentId
                         join bookins in _allBookins.GetAll() on agentTrans.BookingReferenceCode equals bookins.BookingReferenceCode
                         where agentTrans.AgentId == AgentId
                         select new AgentDTO
                         {
                             Id = agent.Id,
                             FullName = agent.User.FirstName + "" + agent.User.LastName,
                             BookingReferenceCode = agentTrans.BookingReferenceCode ?? "No Reference Code",
                             TransactionDate = agentTrans.TransactionDate,
                             Commission = agentTrans.Amount,
                             //Abayomi added is line of code
                             PhoneNumber = bookins.PhoneNumber,
                             FirstName = bookins.FirstName + " " + bookins.LastName,
                             Email = bookins.Email,
                             //Abayomi added is line of code

                             //for corporate agents
                             CompanyName = agent.CompanyName,
                             NatureOfBusiness = agent.NatureOfBusiness,
                             CompanyAddress = agent.CompanyAddress,
                             CompanyEmail = agent.CompanyEmail,
                             CompanyPhoneNumber = agent.CompanyPhoneNumber,
                             AgentType = agent.AgentType
                         };

            return agents.AsNoTracking().ToListAsync();
        }
    }
}


