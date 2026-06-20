using LME.Core.Domain.Entities;

namespace LME.Core.Domain.DataTransferObjects
{
    public class RoleDTO
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public int Id { get; set; }
        public string[] Claims { get; set; }
        public string RolesDescription { get; set; }
        public int CompanyInfoId { get; set; }
    }

     public class RolesDTO
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public int Id { get; set; }
        public string RolesDescription { get; set; }
        public int CompanyInfoId { get; set; }
    }

}