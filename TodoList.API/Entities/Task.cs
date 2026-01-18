using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

namespace Entities;

public class Task
{
    [Key]
    public Guid Id {set; get;}

    [MaxLength(250)]
    [Required]
    public string Name {set; get;}
    public Guid? AssigneeId {set; get;}

    [ForeignKey("AssigneeId")]
    public User? Assignee {set; get;} 
    public DateTime CreatedDate {set; get;}
    public Priority Priority {set; get;}
    public Status Status {set; get;}
}