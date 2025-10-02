using System.ComponentModel.DataAnnotations;

namespace Lab1SSD.Models
{
    public class Company
    {
        [Key]
        ///Unique identifier for a company
        public int Id { get; set; }
        [Required]
        ///Name of the company
        public string Name { get; set; }
        [Required, Range(0,100)]
        ///How long the company has been running
        public int YearsInBusiness { get; set; }
        [Required]
        ///companies main webpage
        public string Website { get; set; }
        [RegularExpression("^(AB|BC|MB|NB|NL|NS|NT|NU|ON|PE|QC|SK|YT)$", ErrorMessage = "Must be a valid Canadian province code.")]
        ///Province the company resides in
        public string? Province { get; set; }
    }
}
