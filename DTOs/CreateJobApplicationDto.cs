using System.ComponentModel.DataAnnotations;

public class CreateJobApplicationDto
{
    [Required(ErrorMessage = "Company Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Company Name must be 2 and 100 characters")]
    public string Company { get; set; }

    [Required(ErrorMessage = "Position is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Company Name must be 2 and 50 characters")]
    public string Position { get; set; }

    [Required(ErrorMessage = "Status is required")]
    [StringLength(10, MinimumLength = 2, ErrorMessage = "Company Name must be 2 and 10 characters")]
    public string Status { get; set; }
}
