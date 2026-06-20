using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LME.Core.Domain.Entities.Enums
{
    public enum CompanyType
    {
        [Display(Name = "Libmot Express")]
        LibmotExpress = 0,

        [Display(Name = "Logistics")]
        Logistics = 1
    }
}
