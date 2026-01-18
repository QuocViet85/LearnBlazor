using Enum;
using System;
using System.Collections.Generic;
using System.Text;
using TodoList.Model.SeedWork;

namespace TodoList.Model
{
    public class TaskListSearch : PagingParameters
    {
        public string? Name { set; get; }
        public Guid? AssigneeId { set; get; }
        public Priority? Priority { set; get; }
    }
}
