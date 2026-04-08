using System;
using System.Collections.Generic;
using SV22T1020724.Models.Common;

namespace SV22T1020724.Models.Catalog
{
    /// <summary>
    /// Biểu diễn dữ liệu đầu vào tìm kiếm, phân trang đối với mặt hàng
    /// </summary>
    public class ProductSearchInput : PaginationSearchInput
    {
        public int CategoryID { get; set; }
        public int SupplierID { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }

        // 👇 CHỈ DÙNG STRING
        public List<string> Provinces { get; set; } = new List<string>();
    }
}