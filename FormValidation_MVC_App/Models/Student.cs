using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FormValidation_MVC_App.Models
{
    public class Student
    {
        [Required]
        [DisplayName("Student Id")]
        public  int Id { get; set; }
        [Required]
        [DisplayName("Student Name")]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        [DisplayName("Email Address")]
        public string Email { get; set; }
        [Required]
        [DisplayName("Mobile Number")]
        public string Mobile { get; set; }
    }
}
