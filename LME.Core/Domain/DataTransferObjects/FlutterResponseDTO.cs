using LME.Core.Entities.Enums;
using System;

namespace LME.Core.DataTransferObjects
{
    public class FlutterResponseDTO
    {
        public string email { get; set; }
        public string Names { get; set; }

        public int amount { get; set; }

        public string RefCode { get; set; }

        public string FlutterReference { get; set; }
        public string Expiryyear { get; set; }
        public string Expirymonth { get; set; }
        public string Cvv { get; set; }
        public string CardNo { get; set; }
        public string Pin { get; set; }
        public string Otp { get; set; }

        public PaymentMethod paymentmethod { get; set; }


    }






}