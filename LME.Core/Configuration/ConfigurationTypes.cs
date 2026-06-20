namespace LME.Core.Configuration
{
    public class AppConfig : ISettings
    {
        public string AppEmail { get; set; }
        public string HiredBookingEmail { get; set; }
        public string OTPMaxperday { get; set; }
        public string MtuSms { get; set; }
        public int ExpiryDays { get; set; }
        public decimal OnlineDiscount { get; set; }
        public string HREMAIL { get; set; }
        public string RequestVerify { get; set; }
        public string RequestApproval { get; set; }
        public string RequestIssue { get; set; }
        public string RequestPayment { get; set; }

    }

    public class BookingConfig : ISettings
    {
        public string CampTripEndDate { get; set; }
        public string TerminalKey { get; set; }
        public string BookingCountReciever { get; set; }
        public string HHEx { get; set; }
        public string HHSEx { get; set; }
        public string HExHSEx { get; set; }
    }

    public class PaymentConfig : ISettings
    {
        public class Paystack
        {
            public string Secret { get; set; }
        }

        public class Flutter
        {
            public string FSecret { get; set; }
            //public string Public { get; set; }
        }
    }
}