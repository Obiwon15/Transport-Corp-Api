using LME.Core.Domain.DataTransferObjects;
using LME.Core.Entities;
using LME.Core.Entities.Enums;
using LME.Core.Exceptions;
using LME.Data.efCore.Context;
using LME.Data.efCore.Extensions;
using LME.Data.Repository;
using LME.Data.UnitOfWork;
using LME.Data.Utils.Extensions;
using Microsoft.EntityFrameworkCore;
using LME.Core.Timing;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPagedList;

namespace LME.Business.Services
{
    public interface ITransCouponService
    {
        Task<IPagedList<CouponDTO>> GetCoupon(int page, int size, string query = null);
        Task<CouponDTO> GetCouponById(Guid CouponId);
        Task<CouponDTO> GetCouponByCouponCode(string couponCode);
        Task AddCoupon(CouponDTO coupon);
        Task UpdateCoupon(Guid Id, CouponDTO coupon);
        Task RemoveCoupon(Guid Id);
    }
    public class TransCouponService : ITransCouponService
    {
        private readonly IRepository<Coupon, Guid> _couponRepo;
        private readonly IRepository<SeatManagement, long> _seatMgtRepository;
        private readonly IUnitOfWork _unitOfWork;
        private ApplicationDbContext _context;
        private readonly IServiceHelper _serviceHelper;

        public TransCouponService(IRepository<Coupon, Guid> couponRepo,
            IRepository<SeatManagement, long> seatMgtRepository,
            IUnitOfWork unitOfWork,
            IServiceHelper serviceHelper,
            ApplicationDbContext context
            )
        {

            _couponRepo = couponRepo;
            _unitOfWork = unitOfWork;
            _serviceHelper = serviceHelper;
            _context = context;
        }

        public IQueryable<Coupon> GetAll()
        {
            return _couponRepo.GetAll();
        }


        // getting  all Coupon
        public Task<IPagedList<CouponDTO>> GetCoupon(int page, int size, string query = null)
        {
            var coupons =
                 from coupon in _couponRepo.GetAll()
                 where string.IsNullOrWhiteSpace(query) || coupon.CouponCode.Contains(query) orderby coupon.CreationTime descending
                 select new CouponDTO
                 {
                     Id = coupon.Id,
                     CouponCode = coupon.CouponCode,
                     CouponValue = coupon.CouponValue,
                     CouponType = coupon.CouponType,
                     DurationType = coupon.DurationType,
                     Duration = coupon.Duration,
                     Validity = coupon.Validity,
                     PhoneNumber = coupon.PhoneNumber,
                     StartDate = coupon.StartDate,
                     EndDate = coupon.EndDate,
                     DateUsed = coupon.DateUsed,
                     CouponValueLimit = coupon.CouponValueLimit,
                     IsUsed = coupon.IsUsed,
                     TerminalId = coupon.TerminalId,
                     UserId = coupon.UserId,
                     reference = coupon.reference
                 };

            return coupons.AsNoTracking().ToPagedListAsync(page, size);
        }

        // getting a single Coupons/5
        public async Task<CouponDTO> GetCouponById(Guid CouponId)
        {
            var coupon = await _couponRepo.GetAsync(CouponId);

            if (coupon == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.STATE_NOT_EXIST);
            }

            return new CouponDTO
            {
                Id = coupon.Id,
                CouponCode = coupon.CouponCode,
                CouponValue = coupon.CouponValue,
                CouponType = coupon.CouponType,
                DurationType = coupon.DurationType,
                Duration = coupon.Duration,
                Validity = coupon.Validity,
                PhoneNumber = coupon.PhoneNumber,
                StartDate = coupon.StartDate,
                EndDate = coupon.EndDate,
                DateUsed = coupon.DateUsed,
                CouponValueLimit = coupon.CouponValueLimit,
                IsUsed = coupon.IsUsed,
                TerminalId = coupon.TerminalId,
                UserId = coupon.UserId,
                reference = coupon.reference
            };
        }

        // Creating new coupon 
        public async Task AddCoupon(CouponDTO couponDTO)
        {

            if (await _couponRepo.ExistAsync(v => v.Id == couponDTO.Id))
            {
                throw await _serviceHelper.GetExceptionAsync($"Coupon already exist!");
            }

            var coupon = new Coupon
            {
                Id = couponDTO.Id,
                CouponCode = couponDTO.CouponCode,
                CouponValue = couponDTO.CouponValue,
                CouponType = couponDTO.CouponType,
                DurationType = couponDTO.DurationType,
                Duration = couponDTO.Duration,
                Validity = couponDTO.Validity,
                PhoneNumber = couponDTO.PhoneNumber,
                StartDate = couponDTO.StartDate,
                EndDate = couponDTO.EndDate,
                DateUsed = couponDTO.DateUsed,
                CouponValueLimit = couponDTO.CouponValueLimit,
                IsUsed = couponDTO.IsUsed,
                TerminalId = couponDTO.TerminalId,
                UserId = couponDTO.UserId,
                reference = couponDTO.reference

            };
            _couponRepo.Insert(coupon);
            await _unitOfWork.SaveChangesAsync();

        }
        // update coupons
        public async Task UpdateCoupon(Guid Id, CouponDTO Model)
        {
            var Coupon = await _couponRepo.GetAsync(Id);
            if (Coupon == null)
            {
                throw new LMEGenericException($"Coupon those Not Exist");
            }
            Coupon.CouponCode = Model.CouponCode;
            Coupon.CouponValue = Model.CouponValue;
            Coupon.CouponType = Model.CouponType;
            Coupon.Duration = Model.Duration;
            Coupon.Validity = Model.Validity;
            Coupon.PhoneNumber = Model.PhoneNumber;
            Coupon.StartDate = Model.StartDate;
            Coupon.EndDate = Model.EndDate;
            Coupon.DateUsed = Model.DateUsed;
            Coupon.CouponValueLimit = Model.CouponValueLimit;
            Coupon.IsUsed = Model.IsUsed;
            Coupon.TerminalId = Model.TerminalId;
            Coupon.UserId = Model.UserId;
            Coupon.reference = Model.reference;
            await _unitOfWork.SaveChangesAsync();

        }

        // Remove or Delete Coupons

        public async Task RemoveCoupon(Guid Id)
        {
            var Coupons = await _couponRepo.GetAsync(Id);

            if (Coupons == null)
            {
                throw await _serviceHelper.GetExceptionAsync(ErrorConstants.COUPON_NOT_EXIST);
            }

            _couponRepo.Delete(Coupons);

            await _unitOfWork.SaveChangesAsync();
        }


        public Task<CouponDTO> GetCouponByCouponCode(string CouponCode)
        {
            var query = from Coupon in _couponRepo.GetAll()
                        where Coupon.CouponCode == CouponCode && Coupon.Validity == true
                        select new CouponDTO
                        {
                            CouponCode = Coupon.CouponCode,
                            CouponValue = Coupon.CouponValue,
                            CouponType = Coupon.CouponType,
                            Validity = Coupon.Validity,
                            DurationType = Coupon.DurationType,
                            Duration = Coupon.Duration,
                            PhoneNumber = Coupon.PhoneNumber,
                            StartDate = Coupon.StartDate,
                            EndDate = Coupon.EndDate,
                            DateUsed = Coupon.DateUsed,
                            CouponValueLimit = Coupon.CouponValueLimit,
                            IsUsed = Coupon.IsUsed,
                            TerminalId = Coupon.TerminalId,
                            UserId = Coupon.UserId,
                            reference = Coupon.reference

                        };

            return query.AsNoTracking().LastOrDefaultAsync();
        }

    }
}
