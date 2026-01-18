using System;
using System.Collections.Generic;
using System.Text;

namespace TodoList.Model.SeedWork
{
    //Danh sách data đã phân trang kèm dữ liệu về phân trang
    public class PagedList<T>
    {
        public List<T> Items { set; get; }
        public MetaData MetaData { set; get; }

        public PagedList() { }
        public PagedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            Items = items;
            MetaData = new MetaData()
            {
                TotalCount = count,
                PageSize = pageSize,
                CurrentPage = pageNumber,
                TotalPages = (int) Math.Ceiling(count / (double) pageSize)
            };
        }
    }
}
