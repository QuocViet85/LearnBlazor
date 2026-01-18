namespace TodoListBlazorWasm.Features
{
    public class PagingLink
    {
        public string Text { set; get;  }
        public int PageNumber { set; get; }
        public bool Enabled { set; get; }
        public bool Active { set; get;  }

        public PagingLink(int pageNumber, bool enabled, string text) 
        {
            PageNumber = pageNumber;    
            Enabled = enabled;  
            Text = text;    
        }
    }
}
