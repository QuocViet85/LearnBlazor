using Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TodoList.Model
{
    public class TaskDto
    {
        public Guid Id { set; get; }
        public string Name { set; get; }
        public Guid? AssigneeId { set; get; }
        public string AssigneeName { set; get;  }
        public DateTime CreatedDate { set; get; }
        public Priority Priority { set; get; }
        public Status Status { set; get; }
    }
}
