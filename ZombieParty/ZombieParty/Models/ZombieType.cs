using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations; //avoir ceci

namespace ZombieParty.Models
{
    public class ZombieType
    {
        public int Id { get; set; }
        [Display(Name = "TypeName")]

        [StringLength(25, MinimumLength = 5, ErrorMessage = "ValidationRequired")]

        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        public string TypeName { get; set; }

        [Range(2, 5, ErrorMessage = "RangeValidation")]

        public int Point { get; set; }
        [Display(Name = "Zombies")]

        [ValidateNever]
        public virtual List<Zombie>? Zombies { get; set; }
    }
}
//Avant                                    Après
//[DisplayName("Type Name")]              [Display(Name = "TypeName")]
//StringLength sans message personnalisé	ErrorMessage = "ValidationStringMinMax"
//Message Required écrit en anglais	    ErrorMessage = "ValidationRequired"
//Message Range écrit en anglais	        ErrorMessage = "RangeValidation"
//Aucun Display pour Point	            [Display(Name = "Point")]
//Aucun Display pour Zombies	            [Display(Name = "Zombies")]