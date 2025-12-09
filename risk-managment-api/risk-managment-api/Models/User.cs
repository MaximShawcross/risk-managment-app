using System.ComponentModel.DataAnnotations.Schema;

namespace risk_managment_api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";

        [Column("last_login_date")]
        public DateTime? LastLoginDate { get; set; }
        public DateTime Created { get; set; }

        [Column("current_context_id")]
        public int? CurrentContextId { get; set; }
        public Company? Company { get; set; }
    }
}
