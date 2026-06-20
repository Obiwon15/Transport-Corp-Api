using LME.Business.Services;
using LME.Core.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace LME.WebAPI
{
    public class RecurringJob : IRecurringJob
    {
        //public readonly IBookingService _bookingService;
        //public RecurringJob(IBookingService bookingService)
        //{
        //    _bookingService = bookingService;
        //}
        //public void BackgroundJob()
        //{
        //    // _bookingService.VerifyPaystack();
        //    System.IServiceProvider serviceProvider = default;
        //    var bs = ((IBookingService)serviceProvider.GetService(typeof(IBookingService)));
        //    bs.VerifyPaystack();
        //}
        public void BackgroundJob()
        {
            Console.WriteLine("Hello !!!");
        }
    }
}
