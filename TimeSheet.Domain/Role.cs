using System.ComponentModel.DataAnnotations;
using TimeSheet.Domain;

public class Role
{
    public Guid Id { get; set; }

    [Required, MaxLength(30)]
    public string Name { get; set; } = null!;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
