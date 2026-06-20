using System;

namespace LME.IdentityServer.Models
{
    [Serializable]
    public class CertificateModel
    {
        public string Path { get; set; }
        public string Password { get; set; }
    }
}