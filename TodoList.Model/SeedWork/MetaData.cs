using System;
using System.Collections.Generic;
using System.Text;

namespace TodoList.Model.SeedWork
{
    public class MetaData
    {
        public int CurrentPage { set; get; }
        public int TotalPages { set; get; }
        public int PageSize { set; get; }
        public int TotalCount { set; get; }
        public bool HasPrevious => CurrentPage > 0;
        public bool HasNext => CurrentPage < TotalPages;
    }
}
