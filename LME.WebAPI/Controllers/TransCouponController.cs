using IPagedList;
using LME.Business.Services;
using LME.Core.Domain.DataTransferObjects;
using LME.WebAPI.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LME.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransCouponController : BaseController
    {
        private readonly ITransCouponService _transCouponService;

        public TransCouponController(ITransCouponService transCouponService)
        {
            _transCouponService = transCouponService;
        }


        [HttpGet]
        [Route("Get")]
        [Route("Get/{pageNumber}/{pageSize}")]
        [Route("Get/{pageNumber}/{pageSize}/{query}")]
        // Get all coupons
        public async Task<IServiceResponse<IPagedList<CouponDTO>>> GetCoupons(int pageNumber = 1,
        int pageSize = WebConstants.DefaultPageSize, string query = null)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var coupons = await _transCouponService.GetCoupon(pageNumber, pageSize);

                return new ServiceResponse<IPagedList<CouponDTO>>
                {
                    Object = coupons
                };
            });
        }

        // Get a sing  coupons / 5

        [HttpGet]
        [Route("Get/{id}")]
        public async Task<IServiceResponse<CouponDTO>> GetCouponById(Guid id)
        {
            return await HandleApiOperationAsync(async () => {
                var coupon = await _transCouponService.GetCouponById(id);

                return new ServiceResponse<CouponDTO>
                {
                    Object = coupon
                };
            });
        }


        [HttpGet]
        [Route("getcoupon/{CouponCode}")]
        public async Task<IServiceResponse<CouponDTO>> GetCouponByCouponCode(string couponCode)
        {
            return await HandleApiOperationAsync(async () =>
            {
                var coupon = await _transCouponService.GetCouponByCouponCode(couponCode);

                return new ServiceResponse<CouponDTO>
                {
                    Object = coupon
                };
            });
        }

        // create new coupons
        [HttpPost]
        [Route("Add")]
        public async Task<IServiceResponse<bool>> AddCoupon(CouponDTO coupon)
        {
            return await HandleApiOperationAsync(async () => {
                await _transCouponService.AddCoupon(coupon);

                return new ServiceResponse<bool>(true);
            });
        }

        // Update a Coupon

        [HttpPut]
        [Route("Update/{id}")]
        public async Task<IServiceResponse<bool>> UpdateCoupon(Guid id, CouponDTO coupon)
        {
            return await HandleApiOperationAsync(async () => {
                await _transCouponService.UpdateCoupon(id, coupon);

                return new ServiceResponse<bool>(true);
            });
        }

        // Delete a coupon
        [HttpDelete]
        [Route("Delete/{id}")]
        public async Task<IServiceResponse<bool>> DeleteCoupon(Guid id)
        {
            return await HandleApiOperationAsync(async () => {
                await _transCouponService.RemoveCoupon(id);

                return new ServiceResponse<bool>(true);
            });
        }
    }

}






































































