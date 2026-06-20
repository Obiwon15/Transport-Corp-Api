using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LME.Core.Domain.DataTransferObjects
{
    public class SMSProfileDTO
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string AppName { get; set; }
        public double? SMSMinQty { get; set; }
        public bool? ConfirmEmail { get; set; }
        [MaxLength(36)]
        public string SmtpAddress { get; set; }
        [MaxLength(36)]
        public string Port { get; set; }
        [MaxLength(36)]
        public string Username { get; set; }
        [MaxLength(36)]
        public string Password { get; set; }
        [MaxLength(36)]
        public string Profile { get; set; }
        [MaxLength(36)]
        public string SMSUserName { get; set; }
        [MaxLength(36)]
        public string SMSPassword { get; set; }
        [MaxLength(36)]
        public string SMSsubUserName { get; set; }
        public bool? IsActive { get; set; }
    }
}
