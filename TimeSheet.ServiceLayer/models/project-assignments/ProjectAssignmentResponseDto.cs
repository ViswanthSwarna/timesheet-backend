namespace TimeSheet.ServiceLayer.models
{
    public class ProjectAssignmentResponseDto
    {
        public Guid Id { get; set; }
        public string EmployeeName { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectCode { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }

}
