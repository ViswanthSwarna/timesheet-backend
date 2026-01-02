namespace TimeSheet.ServiceLayer.models.projects
{
    public class ProjectCreateDto
    {
        public Guid? Id { get; set; }
        public string ProjectCode { get; set; }
        public string ProjectName { get; set; }
        public string ClientName { get; set; }
        public bool Billable { get; set; }
        public bool IsActive { get; set; }
    }


}
