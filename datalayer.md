# IGeneicRepository:
Cung cấp các chức năng để làm việc với các bảng trong DB
## - SupplierRepository
## - ShipperRepository
## - CategoryRepository


# IProductRepository:
## ProductRepository

# ICustomerRepository:
## - CustomerRepository

# IEmployeeRepository:
## - EmployeeRepository

# IOrderRepository:
## - OrderRepository

# IDataDictionaryRepository:
## - ProvinceRepository

# IUserAccountRepository:
## - EmployeeAccountRepository
## - CustomerAccountRepository


cho 1 csdl được cài đặt như sau:
-- 1. Bảng Provinces: Lưu danh sách các tỉnh/thành phố
CREATE TABLE [dbo].[Provinces]
(
	[ProvinceName] [nvarchar](255) NOT NULL PRIMARY KEY
) 
GO
-- 2. Bảng Suppliers: Lưu danh sách nhà cung cấp
CREATE TABLE [dbo].[Suppliers]
(
	[SupplierID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[SupplierName] [nvarchar](255) NOT NULL,
	[ContactName] [nvarchar](255) NOT NULL,
	[Province] [nvarchar](255) NULL,
	[Address] [nvarchar](255) NULL,
	[Phone] [nvarchar](255) NULL,
	[Email] [nvarchar](255) NULL
)
GO
-- 3. Bảng Customers: Lưu danh sách khách hàng
CREATE TABLE [dbo].[Customers]
(
	[CustomerID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[CustomerName] [nvarchar](255) NOT NULL,
	[ContactName] [nvarchar](255) NOT NULL,
	[Province] [nvarchar](255) NULL,
	[Address] [nvarchar](255) NULL,
	[Phone] [nvarchar](255) NULL,
	[Email] [nvarchar](50) NULL,
	[Password] [nvarchar](50) NULL,
	[IsLocked] [bit] NULL
)
GO

-- 4. Bảng Employees: Lưu dữ liệu nhân viên
CREATE TABLE [dbo].[Employees]
(
	[EmployeeID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[FullName] [nvarchar](255) NOT NULL,
	[BirthDate] [date] NULL,
	[Address] [nvarchar](255) NULL,
	[Phone] [nvarchar](255) NULL,
	[Email] [nvarchar](50) NULL UNIQUE,
	[Password] [nvarchar](50) NULL,
	[Photo] [nvarchar](255) NULL,
	[IsWorking] [bit] NULL,
	[RoleNames] [nvarchar](500) NULL
)
GO

-- 5. Bảng Shippers: Lưu dữ liệu người giao hàng
CREATE TABLE [dbo].[Shippers]
(
	[ShipperID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[ShipperName] [nvarchar](255) NOT NULL,
	[Phone] [nvarchar](255) NULL
)
GO

-- 6. Bảng Categories: Lưu danh mục loại hàng
CREATE TABLE [dbo].[Categories]
(
	[CategoryID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[CategoryName] [nvarchar](255) NOT NULL,
	[Description] [nvarchar](255) NULL
)
GO

-- 7. Bảng Products: Lưu dữ liệu mặt hàng
CREATE TABLE [dbo].[Products]
(
	[ProductID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[ProductName] [nvarchar](255) NOT NULL,
	[ProductDescription] [nvarchar](2000) NULL,
	[SupplierID] [int] NULL,
	[CategoryID] [int] NULL,
	[Unit] [nvarchar](255) NOT NULL,
	[Price] [money] NOT NULL,
	[Photo] [nvarchar](255) NULL,
	[IsSelling] [bit] NULL
)
GO

-- 8. Bảng ProductAttributes: Lưu danh sách các thuộc tính của mặt hàng
CREATE TABLE [dbo].[ProductAttributes]
(
	[AttributeID] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[ProductID] [int] NOT NULL,
	[AttributeName] [nvarchar](255) NOT NULL,
	[AttributeValue] [nvarchar](500) NOT NULL,
	[DisplayOrder] [int] NOT NULL
)
GO

-- 9. Bảng ProductPhotos: Lưu danh sách ảnh của mặt hàng
CREATE TABLE [dbo].[ProductPhotos]
(
	[PhotoID] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[ProductID] [int] NOT NULL,
	[Photo] [nvarchar](255) NOT NULL,
	[Description] [nvarchar](255) NOT NULL,
	[DisplayOrder] [int] NOT NULL,
	[IsHidden] [bit] NOT NULL
)
GO

-- 10. Bảng OrderStatus: Lưu dữ liệu định nghĩa các trạng thái của đơn hàng
CREATE TABLE [dbo].[OrderStatus]
(
	[Status] [int] NOT NULL PRIMARY KEY,
	[Description] [nvarchar](50) NOT NULL
)
GO

-- 11. Bảng Orders: Lưu dữ liệu đơn hangf
CREATE TABLE [dbo].[Orders]
(
	[OrderID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
	[CustomerID] [int] NULL,
	[OrderTime] [datetime] NOT NULL,
	[DeliveryProvince] [nvarchar](255) NULL,
	[DeliveryAddress] [nvarchar](255) NULL,
	[EmployeeID] [int] NULL,
	[AcceptTime] [datetime] NULL,
	[ShipperID] [int] NULL,
	[ShippedTime] [datetime] NULL,
	[FinishedTime] [datetime] NULL,
	[Status] [int] NOT NULL	
)
GO

-- 12. Bảng OrderDetails: Lưu thông tin chi tiết các mặt hàng được bán trong đơn hàng
CREATE TABLE [dbo].[OrderDetails]
(
	[OrderID] [int] NOT NULL,
	[ProductID] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SalePrice] [money] NOT NULL,
	PRIMARY KEY ([OrderID], [ProductID])
)
GO

-- Thiết lập mối quan hệ giữa các bảng
ALTER TABLE [dbo].[Suppliers]  
ADD FOREIGN KEY([Province])
	REFERENCES [dbo].[Provinces] ([ProvinceName])
GO

ALTER TABLE [dbo].[Customers]  
ADD	FOREIGN KEY([Province])
	REFERENCES [dbo].[Provinces] ([ProvinceName])
GO

ALTER TABLE [dbo].[Products]
ADD	FOREIGN KEY([CategoryID])
	REFERENCES [dbo].[Categories] ([CategoryID])
GO

ALTER TABLE [dbo].[Products]  
ADD	FOREIGN KEY([SupplierID])
	REFERENCES [dbo].[Suppliers] ([SupplierID])
GO

ALTER TABLE [dbo].[ProductAttributes] 
ADD	FOREIGN KEY([ProductID])
	REFERENCES [dbo].[Products] ([ProductID])
GO

ALTER TABLE [dbo].[ProductPhotos]
ADD	FOREIGN KEY([ProductID])
	REFERENCES [dbo].[Products] ([ProductID])
GO

ALTER TABLE [dbo].[Orders]  
ADD	FOREIGN KEY([CustomerID])
	REFERENCES [dbo].[Customers] ([CustomerID])
GO

ALTER TABLE [dbo].[Orders]  
ADD FOREIGN KEY([EmployeeID])
	REFERENCES [dbo].[Employees] ([EmployeeID])
GO

ALTER TABLE [dbo].[Orders]
ADD	FOREIGN KEY([ShipperID])
	REFERENCES [dbo].[Shippers] ([ShipperID])
GO

ALTER TABLE [dbo].[Orders]
ADD	FOREIGN KEY([Status])
	REFERENCES [dbo].[OrderStatus] ([Status])
GO

ALTER TABLE [dbo].[OrderDetails]  
ADD	FOREIGN KEY([OrderID])
	REFERENCES [dbo].[Orders] ([OrderID])
GO

ALTER TABLE [dbo].[OrderDetails]  
ADD FOREIGN KEY([ProductID])
	REFERENCES [dbo].[Products] ([ProductID])
GO


cho các lớp sau:
namespace SV22T1020218.Models.Common
{
    /// <summary>
    /// Lớp dùng để biểu diễn thông tin đầu vào của một truy vấn/tìm kiếm 
    /// dữ liệu đơn giản dưới dạng phân trang
    /// </summary>
    public class PaginationSearchInput
    {
        private const int MaxPageSize = 100; //Giới hạn tối đa 100 dòng mỗi trang
        private int _page = 1;
        private int _pageSize = 20;
        private string _searchValue = "";
        
        /// <summary>
        /// Trang cần được hiển thị (bắt đầu từ 1)
        /// </summary>
        public int Page 
        { 
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }
        /// <summary>
        /// Số dòng được hiển thị trên mỗi trang
        /// (0 có nghĩa là hiển thị tất cả các dòng trên một trang, tức là không phân trang)
        /// </summary>
        public int PageSize 
        { 
            get => _pageSize; 
            set
            {
                if (value < 0)
                    _pageSize = 0;
                else if (value > MaxPageSize)
                    _pageSize = MaxPageSize;
                else
                    _pageSize = value;
            }
        }
        /// <summary>
        /// Giá trị tìm kiếm (nếu có) được sử dụng để lọc dữ liệu 
        /// (Nếu không có giá trị tìm kiếm, thì để rỗng)
        /// </summary>
        public string SearchValue
        { 
            get => _searchValue; 
            set => _searchValue = value?.Trim() ?? ""; 
        }        
        /// <summary>
        /// Số dòng cần bỏ qua (tính từ dòng đầu tiên của tập dữ liệu) 
        /// để lấy dữ liệu cho trang hiện tại
        /// </summary>
        public int Offset => PageSize > 0 ? (Page - 1) * PageSize : 0;
    }
}

namespace SV22T1020218.Models.Common
{
    /// <summary>
    /// Phần tử trên thanh phân trang, có thể là một số trang hoặc dấu "..." để phân cách các nhóm trang
    /// </summary>
    public class PageItem
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="pageNumber">0 nếu là phần tử dùng để thể hiện dấu "..." phân cách</param>
        /// <param name="isCurrent"></param>
        public PageItem(int pageNumber, bool isCurrent = false)
        {
            Page = pageNumber;
            IsCurrent = isCurrent;
        }
        /// <summary>
        /// Số trang (có giá trị là 0 nếu là dấu "..." để phân cách các nhóm trang)
        /// </summary>
        public int Page { get; set; }
        /// <summary>
        /// Có phải là trang hiện tại hay không?
        /// </summary>
        public bool IsCurrent { get; set; }
        /// <summary>
        /// Có phải là vị trí hiển thị dấu "..." để phân cách các nhóm trang hay không?
        /// </summary>
        public bool IsEllipsis => Page == 0;
    }
}


namespace SV22T1020218.Models.Common
{
    /// <summary>
    /// Lớp dùng để biểu diễn kết quả truy vấn/tìm kiếm dữ liệu dưới dạng phân trang
    /// </summary>
    /// <typeparam name="T">Kiểu của dữ liệu truy vấn được</typeparam>
    public class PagedResult<T> where T : class
    {
        /// <summary>
        /// Trang đang được hiển thị
        /// </summary>
        public int Page { get; set; }
        /// <summary>
        /// Số dòng được hiển thị trên mỗi trang (0 có nghĩa là hiển thị tất cả các dòng trên một trang/không phân trang)
        /// </summary>
        public int PageSize { get; set; }        
        /// <summary>
        /// Tổng số dòng dữ liệu được tìm thấy
        /// </summary>
        public int RowCount { get; set; }
        /// <summary>
        /// Danh sách các dòng dữ liệu được hiển thị trên trang hiện tại
        /// </summary>
        public List<T> DataItems { get; set; } = new List<T>();

        /// <summary>
        /// Tổng số trang
        /// </summary>
        public int PageCount
        {
            get
            {
                if (PageSize == 0)
                    return 1;
                return (int)Math.Ceiling((decimal)RowCount / PageSize);
            }
        }
        /// <summary>
        /// Có trang trước không?
        /// </summary>
        public bool HasPreviousPage => Page > 1;
        /// <summary>
        /// Có trang sau không?
        /// </summary>
        public bool HasNextPage => Page < PageCount;             
        /// <summary>
        /// Lấy danh sách các trang được hiển thị trên thanh phân trang
        /// </summary>
        /// <param name="n">Số lượng trang lân cận trang hiện tại cần được hiển thị</param>
        /// <returns></returns>
        public List<PageItem> GetDisplayPages(int n = 5)
        {
            var result = new List<PageItem>();

            if (PageCount == 0)
                return result;

            n = n > 0 ? n : 5; //Giá trị n không hợp lệ, đặt lại về mặc định            

            int currentPage = Page;
            if (currentPage < 1) 
                currentPage = 1;
            else if (currentPage > PageCount)
                currentPage = PageCount;

            int displayedPages = 2 * n + 1;     //Số lượng trang tối đa hiển thị trên thanh phân trang (bao gồm cả trang hiện tại)
            int startPage = currentPage - n;    //Trang bắt đầu hiển thị
            int endPage = currentPage + n;      //Trang kết thúc hiển thị

            //Nếu thiếu bên trái
            if (startPage < 1)
            {
                endPage += (1 - startPage);
                startPage = 1;
            }

            //Nếu thiếu bên phải
            if (endPage > PageCount)
            {
                startPage -= (endPage - PageCount);
                endPage = PageCount;
            }

            //Gán lại bằng 1 nếu startPage bị âm sau khi trừ
            if (startPage < 1)
                startPage = 1;

            //Đảm bảo không vượt quá displayedPages
            if (endPage - startPage + 1 > displayedPages)
                endPage = startPage + displayedPages - 1;

            //Trang đầu
            if (startPage > 1)
            {
                result.Add(new PageItem(1, currentPage == 1));
                //Thêm dấu "..." để phân cách nếu có nhiều trang ở giữa
                if (startPage > 2)
                    result.Add(new PageItem(0));
            }

            //Trang hiện tại và các trang lân cận
            for (int i = startPage; i <= endPage; i++)
            {
                result.Add(new PageItem(i, i == currentPage));
            }

            //Trang cuối
            if (endPage < PageCount)
            {
                //Thêm dấu "..." để phân cách nếu có nhiều trang ở giữa
                if (endPage < PageCount - 1)
                    result.Add(new PageItem(0));
                result.Add(new PageItem(PageCount, currentPage == PageCount));
            }

            return result;
        }
    }
}

Cho interface như sau:
using SV22T1020218.Models.Common;

namespace SV22T1020218.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu đơn giản trên một
    /// kiểu dữ liệu T nào đó (T là một Entity/DomainModel nào đó)
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>
        /// Truy vấn, tìm kiếm dữ liệu và trả về kết quả dưới dạng được phân trang
        /// </summary>
        /// <param name="input">Đầu vào tìm kiếm, phân trang</param>
        /// <returns></returns>
        Task<PagedResult<T>> ListAsync(PaginationSearchInput input);
        /// <summary>
        /// Lấy dữ liệu của một bản ghi có mã là id (trả về null nếu không có dữ liệu)
        /// </summary>
        /// <param name="id">Mã của dữ liệu cần lấy</param>
        /// <returns></returns>
        Task<T?> GetAsync(int id);
        /// <summary>
        /// Bổ sung một bản ghi vào bảng trong CSDL
        /// </summary>
        /// <param name="data">Dữ liệu cần bổ sung</param>
        /// <returns>Mã của dòng dữ liệu được bổ sung (thường là IDENTITY)</returns>
        Task<int> AddAsync(T data);
        /// <summary>
        /// Cập nhật một bản ghi trong bảng của CSDL
        /// </summary>
        /// <param name="data">Dữ liệu cần cập nhật</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(T data);
        /// <summary>
        /// Xóa bản ghi có mã là id
        /// </summary>
        /// <param name="id">Mã của bản ghi cần xóa</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int id);
        /// <summary>
        /// Kiểm tra xem một bản ghi có mã là id có dữ liệu liên quan hay không?
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> IsUsed(int id);
    }
}

Viết lớp SupplierRepository cho entity Supplier sau, cài đặt interface trên.
namespace SV22T1020218.Models.Partner
{
    /// <summary>
    /// Nhà cung cấp
    /// </summary>
    public class Supplier
    {
        /// <summary>
        /// Mã nhà cung cấp
        /// </summary>
        public int SupplierID { get; set; }
        /// <summary>
        /// Tên nhà cung cấp
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;
        /// <summary>
        /// Tên giao dịch
        /// </summary>
        public string ContactName { get; set; } = string.Empty;
        /// <summary>
        /// Tỉnh thành
        /// </summary>
        public string? Province { get; set; }
        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// Điện thoại
        /// </summary>
        public string? Phone { get; set; }
        /// <summary>
        /// Email
        /// </summary>
        public string? Email { get; set; }
    }
}

Yêu cầu: 
- Contructer của lớp có tham số đầu vào là connetionString.
- Sử dụng Dapper, Microsoft.Data.SqlClient để làm việc với CSDL SQL Server
- Lớp thuộc namespace SV22T1020218.DataLayers.SQLServer
- viết đầy đủ summary cho lớp và hàm

- Viết lớp ShipperRepository cho entity Supplier sau, cài đặt interface trên.
namespace SV22T1020218.Models.Partner
{
    /// <summary>
    /// Người giao hàng
    /// </summary>
    public class Shipper
    {
        /// <summary>
        /// Mã người giao hàng
        /// </summary>
        public int ShipperID { get; set; }
        /// <summary>
        /// Tên người giao hàng
        /// </summary>
        public string ShipperName { get; set; } = string.Empty;
        /// <summary>
        /// Điện thoại
        /// </summary>
        public string? Phone { get; set; }
    }
}

- Viết lớp CategoryRepository cho entity Supplier sau, cài đặt interface trên.
- namespace SV22T1020218.Models.Catalog
{
    /// <summary>
    /// Loại hàng
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Mã loại hàng
        /// </summary>
        public int CategoryID { get; set; }
        /// <summary>
        /// Tên loại hàng
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;
        /// <summary>
        /// Mô tả loại hàng
        /// </summary>
        public string? Description { get; set; }
    }
}



using SV22T1020218.Models.Partner;

namespace SV22T1020218.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên Customer
    /// </summary>
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        /// <summary>
        /// Kiểm tra xem một địa chỉ email có hợp lệ hay không?
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <param name="id">
        /// Nếu id = 0: Kiểm tra email của khách hàng mới.
        /// Nếu id <> 0: Kiểm tra email đối với khách hàng đã tồn tại
        /// </param>
        /// <returns></returns>
        Task<bool> ValidateEmailAsync(string email, int id = 0);
    }
}

Viết customerRepository cài đặt cho cái Customer, cài đặt interface trên: 
namespace SV22T1020218.Models.Partner
{
    /// <summary>
    /// Khách hàng
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Mã khách hàng
        /// </summary>
        public int CustomerID { get; set; }
        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;
        /// <summary>
        /// Tên giao dịch
        /// </summary>
        public string ContactName { get; set; } = string.Empty;
        /// <summary>
        /// Tỉnh/thành
        /// </summary>
        public string? Province { get; set; }
        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// Điện thoại
        /// </summary>
        public string? Phone { get; set; }
        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Khách hàng hiện có bị khóa hay không?
        /// </summary>
        public bool? IsLocked { get; set; }
    }
}


using SV22T1020218.Models.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020218.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên Employee
    /// </summary>
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        /// <summary>
        /// Kiểm tra xem email của nhân viên có hợp lệ không
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <param name="id">
        /// Nếu id = 0: Kiểm tra email của nhân viên mới
        /// Nếu id <> 0: Kiểm tra email của nhân viên có mã là id
        /// </param>
        /// <returns></returns>
        Task<bool> ValidateEmailAsync(string email, int id = 0);
    }
}
Viết EmployeeRepository cài đặt cho cái Employee, cài đặt interface trên: 
namespace SV22T1020218.Models.Partner
namespace SV22T1020218.Models.HR
{
    /// <summary>
    /// Nhân viên
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Mã nhân viên
        /// </summary>
        public int EmployeeID { get; set; }
        /// <summary>
        /// Họ và tên
        /// </summary>
        public string FullName { get; set; } = string.Empty;
        /// <summary>
        /// Ngày sinh
        /// </summary>
        public DateTime? BirthDate { get; set; }
        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string? Address { get; set; }
        /// <summary>
        /// Điện thoại
        /// </summary>
        public string? Phone { get; set; }
        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// Tên file ảnh (nếu có)
        /// </summary>
        public string? Photo { get; set; }
        /// <summary>
        /// Nhân viên đang làm việc hay không?
        /// </summary>
        public bool? IsWorking { get; set; }        
    }
}


using SV22T1020218.Models.Common;
using SV22T1020218.Models.Sales;

namespace SV22T1020218.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các chức năng xử lý dữ liệu cho đơn hàng
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Tìm kiếm và lấy danh sách đơn hàng dưới dạng phân trang
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input);
        /// <summary>
        /// Lấy thông tin 1 đơn hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        Task<OrderViewInfo?> GetAsync(int orderID);
        /// <summary>
        /// Bổ sung đơn hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Mã đơn hàng được bổ sung</returns>
        Task<int> AddAsync(Order data);
        /// <summary>
        /// Cập nhật đơn hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(Order data);
        /// <summary>
        /// Xóa đơn hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int orderID);


        /// <summary>
        /// Lấy danh sách mặt hàng trong đơn hàng
        /// </summary>
        /// <param name="orderID">Mã đơn hàng</param>
        /// <returns></returns>
        Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID);
        /// <summary>
        /// Lấy thông tin chi tiết của một mặt hàng trong một đơn hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID);
        /// <summary>
        /// Bổ sung mặt hàng vào đơn hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> AddDetailAsync(OrderDetail data);
        /// <summary>
        /// Cập nhật số lượng và giá bán của một mặt hàng trong đơn hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> UpdateDetailAsync(OrderDetail data);
        /// <summary>
        /// Xóa một mặt hàng khỏi đơn hàng
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        Task<bool> DeleteDetailAsync(int orderID, int productID);
    }
}
Viết OrderRepository cài đặt cho cái Order, cài đặt interface trên: 
namespace SV22T1020218.Models.Sales
{
    /// <summary>
    /// Đơn hàng
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Mã đơn hàng
        /// </summary>
        public int OrderID { get; set; }
        /// <summary>
        /// Mã khách hàng
        /// </summary>
        public int? CustomerID { get; set; }
        /// <summary>
        /// Thời điểm đặt hàng (thời điểm tạo đơn hàng)
        /// </summary>
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// Tỉnh/thành giao hàng
        /// </summary>
        public string? DeliveryProvince { get; set; }
        /// <summary>
        /// Địa chỉ giao hàng
        /// </summary>
        public string? DeliveryAddress { get; set; }
        /// <summary>
        /// Mã nhân viên xử lý đơn hàng (người nhận/duyệt đơn hàng)
        /// </summary>
        public int? EmployeeID { get; set; }
        /// <summary>
        /// Thời điểm duyệt đơn hàng (thời điểm nhân viên nhận/duyệt đơn hàng)
        /// </summary>
        public DateTime? AcceptTime { get; set; }
        /// <summary>
        /// Mã người giao hàng
        /// </summary>
        public int? ShipperID { get; set; }
        /// <summary>
        /// Thời điểm người giao hàng nhận đơn hàng để giao
        /// </summary>
        public DateTime? ShippedTime { get; set; }
        /// <summary>
        /// Thời điểm kết thúc đơn hàng
        /// </summary>
        public DateTime? FinishedTime { get; set; }
        /// <summary>
        /// Trạng thái hiện tại của đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
    }
}
namespace SV22T1020218.Models.Sales
{
    /// <summary>
    /// Thông tin chi tiết của mặt hàng được bán trong đơn hàng
    /// </summary>
    public class OrderDetail
    {
        /// <summary>
        /// Mã đơn hàng
        /// </summary>
        public int OrderID { get; set; }
        /// <summary>
        /// Mã mặt hàng
        /// </summary>
        public int ProductID { get; set; }
        /// <summary>
        /// Số lượng
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// Giá bán
        /// </summary>
        public decimal SalePrice { get; set; }
        /// <summary>
        /// Tổng số tiền
        /// </summary>
        public decimal TotalPrice => Quantity * SalePrice;        
    }
}
namespace SV22T1020218.Models.Sales
{
    /// <summary>
    /// DTO hiển thị thông tin chi tiết của mặt hàng trong đơn hàng
    /// </summary>
    public class OrderDetailViewInfo : OrderDetail
    {
        /// <summary>
        /// Tên hàng
        /// </summary>
        public string ProductName { get; set; } = "";
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        public string Unit { get; set; } = "";
        /// <summary>
        /// Tên file ảnh
        /// </summary>
        public string Photo { get; set; } = "";
    }
}
using SV22T1020218.Models.Common;

namespace SV22T1020218.Models.Sales
{
    /// <summary>
    /// Đầu vào tìm kiếm, phân trang đơn hàng
    /// </summary>
    public class OrderSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Trạng thái đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
        /// <summary>
        /// Từ ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateFrom { get; set; }
        /// <summary>
        /// Đến ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateTo { get; set; }
    }
}
namespace SV22T1020218.Models.Sales
{
    /// <summary>
    /// Định nghĩa các trạng thái của đơn hàng
    /// </summary>
    public enum OrderStatusEnum
    {
        /// <summary>
        /// Đơn hàng bị từ chối
        /// </summary>
        Rejected = -2,
        /// <summary>
        /// Đơn hàng bị hủy
        /// </summary>
        Cancelled = -1,
        /// <summary>
        /// Đơn hàng vừa được tạo, chưa được xử lý
        /// </summary>
        New = 1,
        /// <summary>
        /// Đơn hàng đã được duyệt chấp nhận
        /// </summary>
        Accepted = 2,
        /// <summary>
        /// Đơn hàng đang được giao cho người giao hàng để vận chuyển đến khách hàng
        /// </summary>
        Shipping = 3,
        /// <summary>
        /// Đơn hàng đã hoàn tất (thành công)
        /// </summary>
        Completed = 4
    }
}
namespace SV22T1020218.Models.Sales
{
    /// <summary>
    /// Mở rộng các phương thức cho enum OrderStatusEnum
    /// </summary>
    public static class OrderStatusExtensions
    {
        /// <summary>
        /// Lấy chuỗi mô tả cho từng trạng thái của đơn hàng
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public static string GetDescription(this OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.Rejected => "Đơn hàng bị từ chối",
                OrderStatusEnum.Cancelled => "Đơn hàng đã bị hủy",
                OrderStatusEnum.New => "Đơn hàng vừa tạo",
                OrderStatusEnum.Accepted => "Đơn hàng đã được duyệt",
                OrderStatusEnum.Shipping => "Đơn hàng đang được vận chuyển",
                OrderStatusEnum.Completed => "Đơn hàng đã hoàn tất",
                _ => "Không xác định"
            };
        }
    }
}
namespace SV22T1020218.Models.Sales
{
    /// <summary>
    /// Thông tin đầy đủ của một đơn hàng (DTO)
    /// </summary>
    public class OrderViewInfo : Order
    {
        /// <summary>
        /// Tên nhân viên phụ trách đơn hàng
        /// </summary>
        public string EmployeeName { get; set; } = "";

        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; } = "";
        /// <summary>
        /// Tên giao dịch của khách hàng
        /// </summary>
        public string CustomerContactName { get; set; } = "";
        /// <summary>
        /// Email của khách hàng
        /// </summary>
        public string CustomerEmail { get; set; } = "";
        /// <summary>
        /// Điện thoại khách hàng
        /// </summary>
        public string CustomerPhone { get; set; } = "";
        /// <summary>
        /// Địa chỉ của khách hàng
        /// </summary>
        public string CustomerAddress { get; set; } = "";

        /// <summary>
        /// Tên người giao hàng
        /// </summary>
        public string ShipperName { get; set; } = "";
        /// <summary>
        /// Điện thoại người giao hàng
        /// </summary>
        public string ShipperPhone { get; set; } = "";
    }
}

//// Product

using SV22T1020218.Models.Catalog;
using SV22T1020218.Models.Common;

namespace SV22T1020218.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu cho mặt hàng
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Tìm kiếm và lấy danh sách mặt hàng dưới dạng phân trang
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResult<Product>> ListAsync(ProductSearchInput input);
        /// <summary>
        /// Lấy thông tin 1 mặt hàng
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        Task<Product?> GetAsync(int productID);
        /// <summary>
        /// Bổ sung mặt hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Mã mặt hàng được bổ sung</returns>
        Task<int> AddAsync(Product data);
        /// <summary>
        /// Cập nhật mặt hàng
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(Product data);
        /// <summary>
        /// Xóa mặt hàng
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int productID);
        /// <summary>
        /// Kiểm tra mặt hàng có dữ liệu liên quan không
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        Task<bool> IsUsedAsync(int productID);

        /// <summary>
        /// Lấy danh sách thuộc tính của mặt hàng
        /// </summary>
        /// <param name="productID">Mã của mặt hàng</param>
        /// <returns></returns>
        Task<List<ProductAttribute>> ListAttributesAsync(int productID);
        /// <summary>
        /// Lấy thông tin của một thuộc tính
        /// </summary>
        /// <param name="attributeID">Mã của thuộc tính</param>
        /// <returns></returns>
        Task<ProductAttribute?> GetAttributeAsync(long attributeID);
        /// <summary>
        /// Bổ sung thuộc tính
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<long> AddAttributeAsync(ProductAttribute data);
        /// <summary>
        /// Cập nhật thuộc tính
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> UpdateAttributeAsync(ProductAttribute data);
        /// <summary>
        /// Xóa thuộc tính
        /// </summary>
        /// <param name="attributeID"></param>
        /// <returns></returns>
        Task<bool> DeleteAttributeAsync(long attributeID);

        /// <summary>
        /// Lấy danh sách ảnh của mặt hàng
        /// </summary>
        /// <param name="productID">Mã mặt hàng</param>
        /// <returns></returns>
        Task<List<ProductPhoto>> ListPhotosAsync(int productID);
        /// <summary>
        /// Lấy thông tin 1 ảnh của mặt hàng
        /// </summary>
        /// <param name="photoID"></param>
        /// <returns></returns>
        Task<ProductPhoto?> GetPhotoAsync(long photoID);
        /// <summary>
        /// Bổ sung ảnh
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<long> AddPhotoAsync(ProductPhoto data);
        /// <summary>
        /// Cập nhật ảnh
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task<bool> UpdatePhotoAsync(ProductPhoto data);
        /// <summary>
        /// Xóa ảnh
        /// </summary>
        /// <param name="photoID"></param>
        /// <returns></returns>
        Task<bool> DeletePhotoAsync(long photoID);
    }
}
Viết ProductRepository cài đặt cho cái Product, cài đặt interface trên: 
namespace SV22T1020218.Models.Catalog
{
    /// <summary>
    /// Mặt hàng
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Mã mặt hàng
        /// </summary>
        public int ProductID { get; set; }
        /// <summary>
        /// Tên mặt hàng
        /// </summary>
        public string ProductName { get; set; } = string.Empty;
        /// <summary>
        /// Mô tả mặt hàng
        /// </summary>
        public string? ProductDescription { get; set; }
        /// <summary>
        /// Mã nhà cung cấp
        /// </summary>
        public int? SupplierID { get; set; }
        /// <summary>
        /// Mã loại hàng
        /// </summary>
        public int? CategoryID { get; set; }
        /// <summary>
        /// Đơn vi tính
        /// </summary>
        public string Unit { get; set; } = string.Empty;
        /// <summary>
        /// Giá
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// Tên file ảnh đại diện của mặt hàng (nếu có)
        /// </summary>
        public string? Photo { get; set; }
        /// <summary>
        /// Mặt hàng hiện có đang được bán hay không?
        /// </summary>
        public bool IsSelling { get; set; }
    }
}
namespace SV22T1020218.Models.Catalog
{
    /// <summary>
    /// Thuộc tính của mặt hàng
    /// </summary>
    public class ProductAttribute
    {
        /// <summary>
        /// Mã thuộc tính
        /// </summary>
        public long AttributeID { get; set; }
        /// <summary>
        /// Mã mặt hàng
        /// </summary>
        public int ProductID { get; set; }
        /// <summary>
        /// Tên thuộc tính (ví dụ: "Màu sắc", "Kích thước", "Chất liệu", ...)
        /// </summary>
        public string AttributeName { get; set; } = string.Empty;
        /// <summary>
        /// Giá trị thuộc tính
        /// </summary>
        public string AttributeValue { get; set; } = string.Empty;
        /// <summary>
        /// Thứ tự hiển thị thuộc tính (giá trị nhỏ sẽ hiển thị trước)
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
namespace SV22T1020218.Models.Catalog
{
    /// <summary>
    /// Ảnh của mặt hàng
    /// </summary>
    public class ProductPhoto
    {
        /// <summary>
        /// Mã ảnh
        /// </summary>
        public long PhotoID { get; set; }
        /// <summary>
        /// Mã mặt hàng
        /// </summary>
        public int ProductID { get; set; }
        /// <summary>
        /// Tên file ảnh
        /// </summary>
        public string Photo { get; set; } = string.Empty;
        /// <summary>
        /// Mô tả ảnh
        /// </summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>
        /// Thứ tự hiển thị (giá trị nhỏ sẽ hiển thị trước)
        /// </summary>
        public int DisplayOrder { get; set; }
        /// <summary>
        /// Có ẩn ảnh đối với khách hàng hay không?
        /// </summary>
        public bool IsHidden { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SV22T1020218.Models.Common;

namespace SV22T1020218.Models.Catalog
{
    /// <summary>
    /// Biểu diễn dữ liệu đầu vào tìm kiếm, phân trang đối với mặt hàng
    /// </summary>
    public class ProductSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Mã loại hàng (0 nếu bỏ qua)
        /// </summary>
        public int CategoryID { get; set; }
        /// <summary>
        /// Mã nhà cung cấp (0 nếu bỏ qua)
        /// </summary>
        public int SupplierID { get; set; }
        /// <summary>
        /// Giá tối thiểu (0 nếu bỏ qua)
        /// </summary>
        public decimal MinPrice { get; set; }
        /// <summary>
        /// Mức giá tối đa (0 nếu bỏ qua)
        /// </summary>
        public decimal MaxPrice { get; set; }
    }
}



/// dịa chi
namespace SV22T1020218.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu sử dụng cho từ điển dữ liệu
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IDataDictionaryRepository<T> where T : class
    {
        /// <summary>
        /// Lấy danh sách dữ liệu
        /// </summary>
        /// <returns></returns>
        Task<List<T>> ListAsync();
    }
}
Viết ProvinceRepository cài đặt cho cái Province, cài đặt interface trên: 
namespace SV22T1020218.Models.DataDictionary
{
    /// <summary>
    /// Tỉnh thành
    /// </summary>
    public class Province
    {
        /// <summary>
        /// Tên tỉnh thành
        /// </summary>
        public string ProvinceName { get; set; } = "";
    }
}

//// User Account
using SV22T1020218.Models.Security;

namespace SV22T1020218.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu liên quan đến tài khoản
    /// </summary>
    public interface IUserAccountRepository
    {
        /// <summary>
        /// Kiểm tra xem tên đăng nhập và mật khẩu có hợp lệ không
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns>
        /// Trả về thông tin của tài khoản nếu thông tin đăng nhập hợp lệ,
        /// ngược lại trả về null
        /// </returns>
        Task<UserAccount?> Authorize(string userName, string password);
        /// <summary>
        /// Đổi mật khẩu của tài khoản
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<bool> ChangePassword(string userName, string password);
    }
}
Viết CustomerAccountRepository cài đặt cho cái Customer, cài đặt interface trên: 
namespace SV22T1020218.Models.Security
{
    /// <summary>
    /// Thông tin tài khoản người dùng
    /// </summary>
    public class UserAccount
    {
        /// <summary>
        /// Mã tài khoản
        /// </summary>
        public string UserId { get; set; } = "";
        /// <summary>
        /// Tên đăng nhập
        /// </summary>
        public string UserName { get; set; } = "";
        /// <summary>
        /// Tên hiển thị (thường là họ tên của người dùng, hoặc có thể là tên đăng nhập nếu không có họ tên)
        /// </summary>
        public string DisplayName { get; set; } = "";
        /// <summary>
        /// Địa chỉ email (nếu có)
        /// </summary>
        public string Email { get; set; } = "";
        /// <summary>
        /// Tên fie ảnh đại diện của người dùng (nếu có)
        /// </summary>
        public string Photo { get; set; } = "";
        /// <summary>
        /// Danh sách tên các vai trò/quyền của người dùng, được phân cách bởi dấu chấm phẩy (nếu có)
        /// </summary>
        public string RoleNames { get; set; } = "";
    }
}
