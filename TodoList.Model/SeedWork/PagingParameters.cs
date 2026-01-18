using System;
using System.Collections.Generic;
using System.Text;

namespace TodoList.Model.SeedWork
{
    //yêu cầu phân trang
    public class PagingParameters
    {
        const int maxPageSize = 50;
        public int PageNumber { set; get; } = 1;
        private int _pageSize = 4;

        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = (value > maxPageSize) ? maxPageSize : value;
            }
        }
    }
}
