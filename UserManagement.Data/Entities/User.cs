using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Models;

public class User
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    [MaxLength(100)]
    public string Forename { get; set; } = default!;
    [MaxLength(100)]
    public string Surname { get; set; } = default!;
    [MaxLength(250)]
    public string Email { get; set; } = default!;
    public bool IsActive { get; set; }
}
