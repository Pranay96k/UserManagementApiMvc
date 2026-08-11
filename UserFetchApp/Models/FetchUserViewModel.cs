using System.ComponentModel.DataAnnotations;

namespace UserFetchApp.Models
{
    public class FetchUserViewModel
    {
        [Required(ErrorMessage = "Username is required")]
        [Display(Name = "Username")]
        public string Username { get; set; }
    }
}
