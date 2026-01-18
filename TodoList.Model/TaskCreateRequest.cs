using Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.NetworkInformation;
using System.Text;

namespace TodoList.Model
{
    public class TaskCreateRequest
    {
        [MaxLength(20, ErrorMessage = "You cannot fill task name over than 20 character")]
        [Required(ErrorMessage = "Please enter your task name")]
        public string Name { set; get; }

        [Required(ErrorMessage = "Please select your task priority")]
        public Priority Priority { set; get; }
    }
}
