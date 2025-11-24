

namespace Models
{
    public class UserModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int EmployeeID { get; set; }
        public bool IsActive { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int CityID { get; set; }
        public int LocationId { get; set; }

    }
}
