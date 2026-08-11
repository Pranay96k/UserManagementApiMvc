using System.ComponentModel.DataAnnotations;

namespace UserManagementApiMvc.Models
{
    public class ApiRequestModel
    {
        [Required]
        public string Username { get; set; }
    }
}
