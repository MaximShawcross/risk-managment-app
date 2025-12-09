using System.ComponentModel.DataAnnotations;

namespace risk_managment_api.Models
{

    public class Company
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public DateTime? Created { get; }
        public DateTime? Updated { get; }
        public string? ImagePath { get; set; }
        public string? Description { get; set; }
        public bool IsTopCompany { get; } = false;
        public int? ParentCompanyId { get; } 
        //public ICollection<User>? Users { get; set; }
    }
}
