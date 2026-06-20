using System;

namespace LME.Core.DataTransferObjects
{
    public class TokenDTO
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime Expires { get; set; }
        public string User { get; set; }
    }
}