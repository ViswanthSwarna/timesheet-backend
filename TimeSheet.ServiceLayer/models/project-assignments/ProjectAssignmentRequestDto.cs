using System.ComponentModel.DataAnnotations;

namespace TimeSheet.ServiceLayer.models
{
    public class ProjectAssignmentRequestDto
    {
        [Required]
        public Guid UserId { get; set; }
        [Required]
        public Guid ProjectId { get; set; }
        [Required]
        public DateOnly StartDate { get; set; }
        [Required]
        public DateOnly EndDate { get; set; }
    }

}
