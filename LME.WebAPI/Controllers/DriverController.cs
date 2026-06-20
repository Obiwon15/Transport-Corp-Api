using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities.Enums;
using LME.Core.Entities;
using LME.Data.Repository;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LME.WebAPI.Controllers
{
    //[Authorize]
    public class DriverController : BaseController
    {
        readonly IDriverService _driverSvc;


        public DriverController(IDriverService driverSvc)
        {
            _driverSvc = driverSvc;
        }

        [HttpPost]
        [Route("Add")]
        public async Task<IServiceResponse<bool>> AddDriver(DriverDTO driver)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _driverSvc.AddDriver(driver);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<DriverDTO>>> GetDrivers(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string query = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var captains = await _driverSvc.GetDriversAsync(pageNumber, pageSize, query);

                return new ServiceResponse<IPagedList<DriverDTO>>
                {
                    Object = captains
                };
            });
        }

        [HttpGet]
        [Route("GetLicence")]
        public async Task<IServiceResponse<DriverDTO>> GetExpiredDriversLicences()
        {
            return await HandleApiOperationAsync(async () =>
            {

                var captains = await _driverSvc.GetExpiredDriversLicences();

                return new ServiceResponse<DriverDTO>
                {
                    Object = captains
                };
            });
        }

        [HttpGet]
        [Route("GetExpired")]
        public async Task<IQueryable<DriverDTO>> GetExpired()
        {
            var captains = _driverSvc.GetExpired();
            return (IQueryable<DriverDTO>)captains;
        }

        [HttpGet]
        [Route("Get/{id}")]
        public async Task<IServiceResponse<DriverDTO>> GetDriverById(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var driver = await _driverSvc.GetDriverById(id);

                return new ServiceResponse<DriverDTO>
                {
                    Object = driver
                };
            });
        }

        [HttpPut]
        [Route("Update/{id}")]
        public async Task<IServiceResponse<bool>> UpateCaptain(int id, DriverDTO model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _driverSvc.UpdateDriver(id, model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IServiceResponse<bool>> DeleteCaptain(int id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _driverSvc.RemoveDriver(id);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetByCode/{code}")]
        public async Task<IServiceResponse<DriverDTO>> GetDriverByCode(string code)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var captain = await _driverSvc.GetDriverByCodeAsync(code);

                return new ServiceResponse<DriverDTO>
                {
                    Object = captain
                };
            });
        }

        [HttpGet]
        [Route("GetDriverbyVehicleRegistrationNumber/{registrationNumber}")]
        public async Task<IServiceResponse<DriverDTO>> GetActiveCaptainByVehicle(string registrationNumber)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var captain = await _driverSvc.GetDriverByVehicleRegNum(registrationNumber);

                return new ServiceResponse<DriverDTO>
                {
                    Object = captain
                };
            });
        }

        [HttpGet]
        [Route("GetAvailableDriverAsync")]
        public async Task<IServiceResponse<List<DriverDTO>>> GetAvailableDriverAsync()
        {
            return await HandleApiOperationAsync(async () =>
            {
                var drivers = await _driverSvc.GetAllAvailableDriversAsync();

                return new ServiceResponse<List<DriverDTO>>
                {
                    Object = drivers
                };
            });
        }

        [HttpGet]
        [Route("GetADriverByVehicleId/{id}")]
        public async Task<ServiceResponse<DriverDTO>> GetDriverByVehicleId(string id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var driver = await _driverSvc.GetDriverByVehicleId(id);

                return new ServiceResponse<DriverDTO>
                {
                    Object = driver
                };
            });
        }


        [HttpPost]
        [Route("PayDriver")]
        public async Task<IServiceResponse<bool>> PayDriver(WalletTransactionDTO model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _driverSvc.PayDriver(model);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("UpdateDriverWallet/{code}/{Amount}")]
        public async Task<IServiceResponse<bool>> UpdateDriverWallet(string code, decimal Amount)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _driverSvc.UpdateDriverWallet(code, Amount);

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("GetDriverTransaction/{code}")]
        [Route("GetDriverTransaction/{code}/{pageNumber}/{pageSize}")]
        [Route("GetDriverTransaction/{code}/{pageNumber}/{pageSize}/{search}")]
        public async Task<IServiceResponse<IPagedList<WalletTransactionDTO>>> GetDriverTransaction(string code, int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string search = "")
        {
            return await HandleApiOperationAsync(async () =>
            {
                var driver = await _driverSvc.GetDriverTransaction(code, pageNumber, pageSize, search);

                return new ServiceResponse<IPagedList<WalletTransactionDTO>>
                {
                    Object = driver
                };
            });
        }

        [HttpGet]
        [Route("GetDriverWalletTransactionById/{id}")]
        public async Task<IServiceResponse<WalletTransactionDTO>> GetDriverWalletTransactionById(Guid id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var driver = await _driverSvc.GetDriverWalletTransactionById(id);

                return new ServiceResponse<WalletTransactionDTO>
                {
                    Object = driver
                };
            });
        }

        [HttpGet]
        [Route("DriverDetails")]
        [Route("DriverDetails/{pageNumber}/{pageSize}")]
        [Route("DriverDetails/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<DriverDTO>>> DriverDetails(int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var captains = await _driverSvc.DriverDetails(pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<DriverDTO>>
                {
                    Object = captains
                };
            });
        }

        [HttpPut]
        [Route("UpdateDriverWalletTransaction/{id}")]
        public async Task<IServiceResponse<bool>> WalletModifyUpdate(Guid id, WalletTransactionDTO model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _driverSvc.UpdateDriverWalletTransaction(id, model);
                //var driver = _driverSvc.GetAll().FirstOrDefault();

                return new ServiceResponse<bool>(true);
            });
        }

        [HttpGet]
        [Route("UpdateDriverPayment/{code}")]
        public async Task<IServiceResponse<bool>> UpdateDriverPayment(string code)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _driverSvc.UpdateDriverPayment(code);

                return new ServiceResponse<bool>(true);
            });
        }


        [HttpDelete]
        [Route("RemovePayment/{Id}")]
        public async Task<IServiceResponse<bool>> DeletePayment(Guid Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                await _driverSvc.RemovePayment(Id);

                return new ServiceResponse<bool>(true);
            });
        }


        [HttpGet]
        [Route("PilotApproval/{status}")]
        [Route("PilotApproval/{status}/{pageNumber}/{pageSize}")]

        public async Task<IServiceResponse<IPagedList<WalletTransactionDTO>>> PilotApproval(TransactionStatus status, int pageNumber = 1, int pageSize = 50)
        {
            //sending...
            return await HandleApiOperationAsync(async () =>
            {
                IPagedList<WalletTransactionDTO> approvepay;

                approvepay = await _driverSvc.PilotApproval(status, pageNumber, pageSize);

                return new ServiceResponse<IPagedList<WalletTransactionDTO>>
                {
                    Object = approvepay
                };
            });
        }

        [HttpGet]
        [Route("PilotApprovals/{status}")]
        public async Task<IServiceResponse<string>> PilotApprovals(TransactionStatus status)
        {
            return await HandleApiOperationAsync(async () =>
            {
                IEnumerable<WalletTransactionDTO> approvepay;

                approvepay = await _driverSvc.PilotApprovalsNotification(status);

                var pilotCount = approvepay.Count().ToString();

                return new ServiceResponse<string>(pilotCount);

                //return new ServiceResponse<string>
                //{
                //    Object = approvepay.ToString()
                //};
            });
        }

        [HttpGet]
        [Route("GetPilotTransactionDetail/{code}/{type}")]
        public async Task<IServiceResponse<List<WalletTransactionDTO>>> GetPilotTransactionDetail(string code, int type)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var pilot = await _driverSvc.GetPilotTransactionDetail(code, type);

                return new ServiceResponse<List<WalletTransactionDTO>>
                {
                    Object = pilot
                };
            });
        }

        [HttpGet]
        [Route("VerifyPilotTransaction/{code}")]
        public async Task<IServiceResponse<bool>> VerifyPilotTransaction(string code)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var isDone = await _driverSvc.VerifyPilotTransaction(code);

                return new ServiceResponse<bool>(isDone);
            });
        }

        [HttpGet]
        [Route("VerifyAllPilotTransaction")]
        public async Task<IServiceResponse<bool>> VerifyPilotTransaction()
        {
            return await HandleApiOperationAsync(async () =>
            {
                var IsDone = await _driverSvc.VerifyAllPilotTransaction();

                return new ServiceResponse<bool>(IsDone);
            });
        }

        [HttpGet]
        [Route("ApprovePilotTransaction/{code}")]
        public async Task<IServiceResponse<bool>> ApprovePilotTransaction(string code)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var isDone = await _driverSvc.ApprovePilotTransaction(code);

                return new ServiceResponse<bool>(isDone);
            });
        }

        [HttpGet]
        [Route("ApproveAllPilotTransaction")]
        public async Task<IServiceResponse<bool>> ApproveAllPilotTransaction()
        {
            return await HandleApiOperationAsync(async () =>
            {
                var isDone = await _driverSvc.ApproveAllPilotTransaction();

                return new ServiceResponse<bool>(isDone);
            });
        }

        [HttpGet]
        [Route("RevertToCapturedTransaction/{code}")]
        public async Task<IServiceResponse<bool>> RevertToCapturedTransaction(string code)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var isDone = await _driverSvc.RevertToCapturedTransaction(code);

                return new ServiceResponse<bool>(isDone);
            });
        }

        [HttpGet]
        [Route("RevertToUncapturedTransaction/{code}")]
        public async Task<IServiceResponse<bool>> RevertToUncapturedTransaction(string code)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var isDone = await _driverSvc.RevertToUncapturedTransaction(code);

                return new ServiceResponse<bool>(isDone);
            });
        }

        [HttpPost]
        [Route("SearchPilotPaySlip")]
        public async Task<IServiceResponse<List<WalletTransactionDTO>>> PilotPaySlip(SearchDTO search)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var pilot = await _driverSvc.PilotPaySlip(search);

                return new ServiceResponse<List<WalletTransactionDTO>>
                {
                    Object = pilot
                };
            });
        }

        [HttpPost]
        [Route("PilotPaySchedule")]
        [Route("PilotPaySchedule/{pageNumber}/{pageSize}")]
        [Route("PilotPaySchedule/{pageNumber}/{pageSize}/{query}")]
        public async Task<IServiceResponse<IPagedList<WalletTransactionDTO>>> PilotPaySchedule(DateModel date,
            int pageNumber = 1,
            int pageSize = WebConstants.DefaultPageSize,
            string searchTerm = null)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var pilot = await _driverSvc.PilotPaySchedule(date, pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<WalletTransactionDTO>>
                {
                    Object = pilot
                };
            });
        }

        [HttpGet]
        [Route("GetDeductedWalletBalance/{code}")]
        public async Task<IServiceResponse<decimal>> GetDeductedWalletBalance(string code)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var walBal = await _driverSvc.GetDeductedWalletBalance(code);
                return new ServiceResponse<decimal>
                {
                    Object = walBal
                };
            });
        }


        [HttpGet]
        [Route("GetWalletBalances/{code}")]
        public async Task<IServiceResponse<Dictionary<string, decimal>>> GetWalletBalances(string code)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var walBal = await _driverSvc.GetWalletBalances(code);
                return new ServiceResponse<Dictionary<string, decimal>>
                {
                    Object = walBal
                };
            });
        }


        [HttpGet]
        [Route("ResetWalletBalance/{code}/{Amount}")]
        public async Task<IServiceResponse<decimal>> ResetWalletBalance(string code, decimal Amount)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var walBal = await _driverSvc.ResetWalletBalance(code, Amount);
                return new ServiceResponse<decimal>
                {
                    Object = walBal
                };
            });
        }

        [HttpPost]
        [Route("PilotApprovalReport")]
        [Route("PilotApprovalReport/{pageNumber}/{pageSize}")]
        [Route("PilotApprovalReport/{pageNumber}/{pageSize}/{searchTerm}")]
        public async Task<IServiceResponse<IPagedList<WalletTransactionDTO>>> PilotApprovalReport(SearchDTO date,
            int pageNumber = 1, int pageSize = WebConstants.DefaultPageSize, string searchTerm = "")
        {
            return await HandleApiOperationAsync(async () =>
            {

                var report = await _driverSvc.PilotApprovalReport(date, pageNumber, pageSize, searchTerm);

                return new ServiceResponse<IPagedList<WalletTransactionDTO>>
                {
                    Object = report
                };
            });
        }

        [HttpPost]
        [Route("GetPilotApprovalDetails")]
        public async Task<IServiceResponse<List<WalletTransactionDTO>>> GetPilotApprovalDetails(SearchDTO model)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var pilot = await _driverSvc.GetPilotApprovalDetails(model.StartDate, model.EndDate, model.Code);

                return new ServiceResponse<List<WalletTransactionDTO>>
                {
                    Object = pilot
                };
            });
        }


        [HttpPost]
        [Route("GetPilotsCapturedPayment")]
        [Route("GetPilotsCapturedPayment/{pageNumber}/{pageSize}")]
        [Route("GetPilotsCapturedPayment/{pageNumber}/{pageSize}/{search}")]
        public async Task<IServiceResponse<IPagedList<WalletTransactionDTO>>> GetPilotsCapturedPayment(DateModel date, int pageNumber = 1,
        int pageSize = WebConstants.DefaultPageSize, string search = "")
        {
            return await HandleApiOperationAsync(async () =>
            {
                var getcaptured = await _driverSvc.GetPilotsCapturedPayment(date, pageNumber, pageSize, search);

                return new ServiceResponse<IPagedList<WalletTransactionDTO>>
                {
                    Object = getcaptured
                };
            });
        }
        [HttpGet]
        [Route("GetDriverByEmail/{email}")]
        public async Task<ServiceResponse<DriverDTO>> GetDriverByEmail(string email)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var getDriverByEmail = await _driverSvc.GetDriverByEmail(email);

                return new ServiceResponse<DriverDTO>
                {
                    Object = getDriverByEmail
                };
            });
        }

        [HttpGet]
        [Route("AddCredentialForExistingDriver")]
        public string AddCredentialForExistingDriver()
        {
            try
            {
                _driverSvc.AddCredentialForExistingDriver();
                return "done";
            }
            catch (Exception)
            {
                return "failed";
            }
        }

        [HttpPost]
        [Route("activateaccount/{id}")]
        public async Task<ServiceResponse<bool>> DeactivateOrActiveAccount(int Id)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var result = await _driverSvc.DeactivateOrActiveAccount(Id);
                return new ServiceResponse<bool>(result);
            });
        }
    }
}