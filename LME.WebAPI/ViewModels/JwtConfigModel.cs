using LME.Core.Configuration;
using System;

namespace LME.WebAPI.Models
{
    [Serializable]
    public class JwtConfig:ISettings
    {
        public string SecurityKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        /// <summary>
        /// Seconds 
        /// </summary>
        public int TokenDurationInSeconds { get; set; }
    }
}