using System.ComponentModel.DataAnnotations;

public class ResumeFileDto
{
    [Required]
    public IFormFile File { get; set; }
}