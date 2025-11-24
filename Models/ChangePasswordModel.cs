using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class ChangePasswordModel
    {
        public int? UserId { get; set; }

        public string UserName { get; set; }

        [Required(ErrorMessage = "Please enter email"), EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter current password"), Display(Name = "Current Password")]
        public string CurrentPassword { get; set; }

        [Required, Display(Name = "New Password"), RegularExpression("(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$",
             ErrorMessage = " Password length 8 , must Contain 1 UpperCase 1 LowerCase 1 Digit, 1 Special Character")]
        public string NewPassword { get; set; }

        [Required, Display(Name = "Confirm New Password"), RegularExpression("(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$",
             ErrorMessage = " Password length 8 , must Contain 1 UpperCase 1 LowerCase 1 Digit, 1 Special Character")]
        public string ConfirmNewPassword { get; set; }

        public string UserPassword { get; set; }
    }
}