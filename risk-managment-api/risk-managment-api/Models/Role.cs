namespace risk_managment_api.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Created { get; }
        public int? CompanyId { get; set; }
    }
}
