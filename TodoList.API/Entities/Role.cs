using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Entities;

public class Role : IdentityRole<Guid>
{
    [MaxLength(250)]
    [Required]
    public string Description {set; get;}
}