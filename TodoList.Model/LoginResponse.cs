using System;
using System.Collections.Generic;
using System.Text;

namespace TodoList.Model
{
    public class LoginResponse
    {
        public bool Success { set; get; }
        public string Error { set; get; }
        public string Token { set; get;  }
    }
}
