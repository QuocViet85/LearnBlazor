using Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TodoList.Model
{
    public class TaskUpdateRequest
    {
        [MaxLength(250)]
        [Required]
        public string Name { set; get; }
        public Priority Priority { set; get; }
        public Status Status { set; get; }
    }
}
