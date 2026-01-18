using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Entities;

public class User : IdentityUser<Guid>
{
    [MaxLength(250)]
    [Required]
    public string FirstName {set; get;}

    [MaxLength(250)]
    public string LastName {set; get;}
}