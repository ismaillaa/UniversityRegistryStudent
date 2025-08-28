using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace UniversityStudentManagement.Models
{
    public class UniversityStudent
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(50, ErrorMessage = "Name can't be longer than 50 characters")]
        [DisplayName("Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email ")]
        [DisplayName("Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [DisplayName("Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Major is required")]
        public string Major { get; set; }
       
    }
}
