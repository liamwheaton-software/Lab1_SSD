using System.ComponentModel.DataAnnotations;

namespace Lab1_SSD.Models
{
    public class Company
    {
        [Required]
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; } = default!;

        [Required]
        [Display(Name = "Years in Business")]
        public int YearsInBusiness { get; set; }

        [Url]
        [Display(Name = "Website")]
        public string Website { get; set; } = default!;

        [Display(Name = "Province")]
        public string? Province { get; set; }
    }
}
