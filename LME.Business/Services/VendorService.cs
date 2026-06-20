using IPagedList;
using LME.Core.Domain.DataTransferObjects;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using LME.Core.Exceptions;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LME.Business.Services
{
    public interface IVendorService
    {
        #region Vendor
        Task AddVendor(VendorDTO model);
        Task<VendorDTO> GetVendor(int Id);
        Task<IPagedList<VendorDTO>> GetAllVendors(int page, int size, string query = null);
        Task UpdateVendor(VendorDTO model, int Id);
        Task DeleteVendor(int Id);
        #endregion

    }
    public class VendorService : IVendorService
    {

        private readonly IRepository<Vendor> _vendorRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceHelper _serviceHelper;
        private readonly IUserService _userSvc;
        public VendorService(
            IRepository<Vendor> vendorRepo,
            IUnitOfWork unitOfWork,
            IServiceHelper serviceHelper,
            IUserService userSvc
            )
        {
            _vendorRepo = vendorRepo;
            _unitOfWork = unitOfWork;
            _serviceHelper = serviceHelper;
            _userSvc = userSvc;
        }


        public async Task AddVendor(VendorDTO model)
        {
            model.Name = model.Name?.Trim();

            if (await _vendorRepo.ExistAsync(a => a.Name == model.Name))
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VENDR_EXIST);
            }

            var currentUserEmail = _serviceHelper.GetCurrentUserEmail();
            var currentUser = await _userSvc.FindByEmailAsync(currentUserEmail);


            _vendorRepo.Insert(new Vendor
            {
                Name = model.Name,
                ContactName = model.ContactName,
                Address = model.Address,
                Email = model.Email,
                Phone = model.Phone,
                CompanyRegistrationNumber = model.CompanyRegistrationNumber,
                BankName = model.BankName,
                BankAccountNumber = model.BankAccountNumber,
                //VendorType = model.VendorType,
                CreatorUserId = _serviceHelper.GetCurrentUserId(),
                CreationTime = DateTime.Now,
                CompanyId = (int)currentUser.CompanyId
            });

            await _unitOfWork.SaveChangesAsync();

        }

        public async Task DeleteVendor(int Id)
        {
            try
            {
                if (Id == 0) { return; }
                await _vendorRepo.DeleteAsync(_vendorRepo.Get(Id));
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }

        public async Task<IPagedList<VendorDTO>> GetAllVendors(int page, int size, string query = null)
        {
            
                var vendors =
                from vendor in _vendorRepo.GetAll()
                orderby vendor.Id descending
                where string.IsNullOrWhiteSpace(query) || vendor.Name.Contains(query)
                orderby vendor.CreationTime descending
                select new VendorDTO
                {
                    Id = vendor.Id,
                    Name = vendor.Name,
                    ContactName = vendor.ContactName,
                    Address = vendor.Address,
                    Email = vendor.Email,
                    Phone = vendor.Phone,
                    CompanyRegistrationNumber = vendor.CompanyRegistrationNumber,
                    BankName = vendor.BankName,
                    BankAccountNumber = vendor.BankAccountNumber
                };

                return await vendors.AsNoTracking().ToPagedListAsync(page, size);
            
        }


        public async Task<VendorDTO> GetVendor(int Id)
        {
            var vendor = await _vendorRepo.GetAsync(Id);

            if (vendor == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VENDOR_NOT_EXIST);
            }

            return new VendorDTO
            {
                Id = vendor.Id,
                Name = vendor.Name,
                ContactName = vendor.ContactName,
                Address = vendor.Address,
                Email = vendor.Email,
                Phone = vendor.Phone,
                CompanyRegistrationNumber = vendor.CompanyRegistrationNumber,
                BankName = vendor.BankName,
                BankAccountNumber = vendor.BankAccountNumber,
            };
        }

        public async Task UpdateVendor(VendorDTO model, int Id)
        {
            var vendor = await _vendorRepo.GetAsync(Id);

            if (vendor == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.VENDOR_NOT_EXIST);
            }

            vendor.Name = vendor.Name.Trim();

            await _unitOfWork.SaveChangesAsync();
        }

    }
}
