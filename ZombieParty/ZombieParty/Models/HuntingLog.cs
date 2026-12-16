using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ZombieParty.Models
{
    public class HuntingLog
    {
        [Display(Name = "Title")]
        public int Id { get; set; }
        [StringLength(25, MinimumLength = 5, ErrorMessage = "ValidationStringMinMax")]
        public string Title { get; set; }

        [Display(Name = "Description")]

        [StringLength(255, ErrorMessage = "ValidationStringMax")]

        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        public string Description { get; set; }
        public DateTime AdventureDate { get; set; }

        [Display(Name = "Zombies")]
        [ValidateNever]
        public virtual List<Zombie> Zombies { get; set; }
    }
}
