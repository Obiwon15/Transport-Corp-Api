using LME.Core.Common.Enums;
using LME.Core.Common.Extensions;
using System;
using System.ComponentModel.DataAnnotations;

namespace LME.WebAPI.ViewModels
{
    public class FlutterResponseModel
    {
        public string email { get; set; }

        public int amount { get; set; }

        public string RefCode { get; set; }

        public string FlutterReference { get; set; }
    }
}
