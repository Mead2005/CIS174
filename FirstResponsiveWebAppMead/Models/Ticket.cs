using System.ComponentModel.DataAnnotations;

namespace FirstResponsiveWebAppMead.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a ticket name.")]
        [StringLength(50, ErrorMessage = "Name cannot be longer than 50 characters.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Please enter a description.")]
        [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters.")]
        public string Description { get; set; } = "";

        [Range(1, 100, ErrorMessage = "Sprint number must be between 1 and 100.")]
        public int SprintNumber { get; set; }

        [Range(1, 100, ErrorMessage = "Point value must be between 1 and 100.")]
        public int PointValue { get; set; }

        [Required(ErrorMessage = "Please select a status.")]
        public string Status { get; set; } = "To Do";
    }
}
