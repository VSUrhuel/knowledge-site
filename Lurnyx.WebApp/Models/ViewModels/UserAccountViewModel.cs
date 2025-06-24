
using static Lurnyx.Resources.Constants.Enums;


namespace Lurnyx.WebApp.Models
{
    public class UserAccountViewModel
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public UserRole Role { get; set; }
        public int CreatedBy { get; set; } =  1;
 }
}
