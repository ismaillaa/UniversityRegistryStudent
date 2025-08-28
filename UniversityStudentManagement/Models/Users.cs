using Microsoft.AspNetCore.Identity;

namespace UniversityStudentManagement.Models
{
    public class Users : IdentityUser
    {
        public string  fullName { get; set; }
    }
}
 