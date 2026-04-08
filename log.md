Tạo Blank Solution có tên MSV
Bổ sung cho solution các project:
Trình diễn

-	 MSV.Admin: Project dangj ASP.NET core (MVC). (VD: 22T1020218.Admin)
-	MSV.Shop: Project dangj ASP.NET  core (MVC).
Dữ liệu
-	MSV.Models: Project dang class Library.
-	MSV.DataLayers: Project dang class Library.
Nghiệp vụ
-	MSV.BusinessLayers: Project dang class Library.
# Thiết kế layout cho app Admin
-	Sử dụng theme AdminLTE4, Bootstap 5
- thêm trước thể file bằng ~/
-	copy nội dung của file layout.html sang file _Layout.cshtml trong project MSV.Admin 
-  sửa lại trang _layout.cshtml cho phù hợp,xoá page title @ViewBag.title xoá nội dung cũ @rederbody 
viết nội dung viết vào đây của @rederbody trong 1 file layout bắt buộc chỉ có 1 lệnh renderbody duy nhất
- bản chất của 1 file layout bản chất là 1 file html thuần tuý, trong file html đó ta chèn các lệnh của C#
vào các vị trí phù hợp.
- bổ sung view trong thư mục Shared để phân chia bố cục của layout, đặt vào câu lệnh:        
@{
  await Html.RenderPartialAsync("name file"); // bất đồng bộ
}
- thay đổi các link liên kết cho link trong _layout thêm các controller phù hợp với các link
- sử dụng IActionResult để trả về view trong các action của controller đa dạng file tổng quát, trả về bất
cứ gì.

- Ứng dụng quản lý bán hàng, sử dụng theme ADminTEL4 và bootrap5 . yêu cầu viết code cho view có chưng năng
hiển thị và tìm kiếm khách theo mẫu trong ảnh được gửi: 
- Ô tìm kiếm và nút search
- Bảng hiển thị dnah sacsh khách hàng với các thông tin: Tên KH, Địa chỉ, Điện thoại, Email,
trạng thái(khoá hay không khoá), nút dạng link sửa hoặc xoá.
- thanh phân trang ở dưới bảng.
- chỉ viết code html và css
- sau đó copy code trên chat rồi bỏ vào phần view
# dự tính các controller  và action dự kiến cho app Admin
## Home: 
- Home/Index
## Account: các chức năng liên quan đến tài khoản đăng nhập, đăng xuất, đổi mật khẩu
- Account/Login
- Account/Logout
- Account/ChangePassword
## Supplier: 
- Supplier/Index:
	- hiển thị danh sách nhà cung cấp
- Supplier/Create:
	- tạo mới nhà cung cấp
- Supplier/Edit/{id}:
	- chỉnh sửa nhà cung cấp
- Supplier/Delete/{id}:
	- xoá nhà cung cấp
## Customer
- Customer/Index:
	- hiển thị danh sách khách hàng dưới dạng phân trang
	- tìm kiếm khách hàng theo tên,...
	- Điều hướng đến các chức năng khách liên quan đến khách hàng: tạo, xoá, sửa
- Customer/Create: 
	- tạo mới khách hàng
- Customer/Edit/{id} 
	- chỉnh sửa khách hàng
- Customer/Delete/{id}:
	- xoá khách hàng
- Customer/ChangePassword/{id}:
	- đổi mật khẩu cho khách hàng
## Employee
- Employee/Index:
	- hiển thị danh sách nhân viên
- Employee/Create:
	- tạo mới nhân viên
- Employee/Edit/{id}:
	- chỉnh sửa nhân viên
- Employee/Delete/{id}:
	- xoá nhân viên
- Employee/ChangePassword/{id}:
	- đổi mật khẩu cho nhân viên
- Employee/ChangeRole/{id}:
	- phân quyền cho nhân viên
## Shipper
- Shipper/Index:
- Hiển thị danh sách shipper
- tìm kiếm shipper theo tên, theo điện thoại
- Shipper/Create:
	- tạo mới shipper
- Shipper/Edit/{id}:
	- chỉnh sửa shipper
- Shipper/Delete/{id}:
	- xoá shipper
## Product
- Product/Index:
	- hiển thị danh sách sản phẩm
	- tìm kiếm sản phẩm theo tên, theo category, theo nhà cung cấp
- Product/Details/{id}:
- Product/Create:
- Product/Edit/{id}:
- Product/Delete/{id}:
- Product/ListAttribute/{id}:
- Product/CreateAttribute/{id}:
- Product/EditAttribute/{id}?attributeId={attributeId}:
- Product/DeleteAttribute/{id}attributeId={attributeId}:
- Product/ListPhotos/{id}:
- Product/CreatePhotos/{id}:
- Product/EditPhotos/{id}?PhotoId={PhotoId}:
- Product/DeletePhotos/{id}PhotoId={PhotoId}:
## Category
- Category/Index:
- Category/Create:
- Category/Edit/{id}:
- Category/Delete/{id}:
## Order
- Order/Index:
	- Hiển thị list đơn hàng
	- tìm kiếm đơn hàng theo mã đơn hàng, theo tên khách hàng, theo trạng thái đơn hàng
- Order/Details/{id}:
	- chi tiết đơn hàng
- Order/ChangeStatus/{id}:
	- thay đổi trạng thái đơn hàng

thiết kế giao diện cho controller:
Tôi đang xây dựng 1 ứng dung web bằng ASP.NET core MVC sử dụng theme AdminLTE4, Bootstrap5 .
Layout sử dụng cho ưng dụng của các view:
<!doctype html>
<html lang="en">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>LiteCommerce</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=yes" />
    <link rel="stylesheet" href="~/lib/overlay-scrollbars/overlayscrollbars.min.css">
    <link rel="stylesheet" href="~/lib/bootstrap/bootstrap-icons.min.css" />
    <link rel="stylesheet" href="~/lib/adminlte/css/adminlte.css" />
</head>

<body class="layout-fixed fixed-header fixed-footer sidebar-expand-lg sidebar-open bg-body-tertiary">
<div class="app-wrapper">

    @{
        await Html.RenderPartialAsync("_Header");
        await Html.RenderPartialAsync("_SideBar");
    }

    <!--begin::App Main-->
    <main class="app-main">
        <!--begin::App Content Header-->
        <div class="app-content-header">
            <div class="container-fluid">
                <div class="row">
                    <div class="col-sm-12">
                        <h3 class="mb-0">@ViewBag.Title</h3>
                    </div>
                </div>
            </div>
        </div>
        <!--end::App Content Header-->

        <!--begin::App Content-->
        <div class="app-content">
            <div class="container-fluid">
                @RenderBody()
            </div>
        </div>
        <!--end::App Content-->

    </main>
    <!--end::App Main-->

    @{
        await Html.RenderPartialAsync("_Footer");
    }

</div>
    <script src="~/lib/overlay-scrollbars/overlayscrollbars.browser.es6.min.js"></script>
    <script src="~/lib/popperjs/popper.min.js"></script>
    <script src="~/lib/bootstrap/bootstrap.bundle.min.js"></script>
    <script type="module" src="~/lib/adminlte/js/adminlte.js"></script>

</body>
</html>

# Đổi mật khẩu
- Viết mã html cho view đăng nhập:
    - Nhập email
    - Nhập mật khẩu
    - nút đăng nhập
- trước các ô nhập dữ liệu có sử dụng icon của bootstrap
- viết mã HTML cho view dùng để đổi mật khẩu:
- nhập mật khẩu cũ.
- nhập mật khẩu mới
- nhập lại mật khẩu mới
- nút "Đổi mật khẩu" và link (nút ) "bỏ qua" (Quay lại trang chủ ~/) các nút bố trí lệnh về bên phải
# viết mã HTML cho view có chức năg tìm kiếm, hiển thị danh sách nhà cung cấp.
yêu cầu:
- trên cùng của trang có ô để nhập tên nhà cung cấp cần tìm, sau ô là button search, sau nút search là
link nút liên kết đến trang ~/Supplier/Create (Bổ sung) để tạo mới nhà cung cấp. các ô và nút phải nằm trong
1 btn-group. 
- bên dưới là 1 dòng thống báo số dòng dữ liệu tìm được bao nhiêu.
- Tiếp theo là 1 bảng hiển thị danh sách nhà cung cấp với các thông tin cần hiển thị là: tên nhà cc, tên
giao dịch, điện thoại, email, đia chỉ, tỉnh/thành phố. cuối mỗi ô trong bảng có 2 link dưới dạng nút
đến chức năng ~/Supplier/Edit/{id} (Sửa) và ~/Supplier/Delete/{id} (Xoá).
- dưới cùng là thanh phân trang(pagination), bố trí lệnh về bên phải.
## Viết mã HTML cho view có chức năng nhập dữ liệu của nhà cung cấp với các thông tin cần nhập:
- tên nhà cung cấp, tên giao dịch, điện thoại, email, địa chỉ, tỉnh/thành phố(select).
- ## Viết mã HTML cho view xoá nhà cung cấp nhằm hiển thị thông tin của nhà cung cấp cần xoá và xác nhận 
trước khi cần xoá
## view còn lại:
- Index trước:

Các view sử dụng cho chức năng tìm kiếm hiển thị được làm theo cách của nhà cung cấp như sau: 
@{
    ViewBag.Title = "Quản lý Nhà cung cấp";
    // Giả lập dữ liệu để hiển thị demo
    // Trong thực tế bạn sẽ loop qua Model
}

<div class="card card-outline card-primary">
    <div class="card-body">

        <form action="~/Supplier" method="get">
            <div class="row">
                <div class="col-12">
                    <div class="input-group mb-3">

                        <input type="text" class="form-control" name="searchValue" placeholder="Nhập tên nhà cung cấp cần tìm..." value="@ViewBag.SearchValue">

                        <button class="btn btn-primary" type="submit">
                            <i class="bi bi-search"></i>
                        </button>

                        <a href="~/Supplier/Create" class="btn btn-success ms-3">
                            <i class="bi bi-plus-lg"></i> Bổ sung
                        </a>
                    </div>
                </div>
            </div>
        </form>

        <div class="mb-2">
            <p class="text-muted fst-italic">
                Danh sách này có <strong>15</strong> nhà cung cấp phù hợp.
            </p>
        </div>

        <div class="table-responsive">
            <table class="table table-bordered table-striped table-hover">
                <thead class="table-secondary">
                    <tr>
                        <th>Tên nhà cung cấp</th>
                        <th>Tên giao dịch</th>
                        <th>Điện thoại</th>
                        <th>Email</th>
                        <th>Địa chỉ</th>
                        <th>Tỉnh/Thành</th>
                        <th class="text-center" style="width: 100px;">Chức năng</th>
                    </tr>
                </thead>
                <tbody>
                    @for (int i = 1; i <= 10; i++)
                    {
                        <tr>
                            <td>Công ty TNHH ABC</td>
                            <td>ABC Corp</td>
                            <td>0901234567</td>
                            <td>contact@abc.com</td>
                            <td>123 Đường Lê Lợi</td>
                            <td>Hồ Chí Minh</td>
                            <td class="text-center">
                                <a href="~/Supplier/Edit/1" class="btn btn-sm btn-info" title="Sửa">
                                    <i class="bi bi-pencil-square"></i>
                                </a>
                                <a href="~/Supplier/Delete/1" class="btn btn-sm btn-danger" title="Xoá">
                                    <i class="bi bi-trash"></i>
                                </a>
                            </td>
                        </tr>

                        <tr>
                            <td>Công ty XNK Hải Hà</td>
                            <td>HaiHa Export</td>
                            <td>0988777666</td>
                            <td>info@haiha.vn</td>
                            <td>45 Nguyễn Trãi</td>
                            <td>Hà Nội</td>
                            <td class="text-center text-nowrap">
                                <a href="~/Supplier/Edit/2" class="btn btn-sm btn-info">
                                    <i class="bi bi-pencil-square"></i>
                                </a>
                                <a href="~/Supplier/Delete/2" class="btn btn-sm btn-danger">
                                    <i class="bi bi-trash"></i>
                                </a>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>

        <div class="mt-3">
            <ul class="pagination justify-content-end mb-0">

                <li class="page-item disabled">
                    <a class="page-link" href="#" tabindex="-1" aria-disabled="true">«</a>
                </li>

                <li class="page-item active"><a class="page-link" href="#">1</a></li>
                <li class="page-item"><a class="page-link" href="#">2</a></li>
                <li class="page-item"><a class="page-link" href="#">3</a></li>

                <li class="page-item">
                    <a class="page-link" href="#">»</a>
                </li>
            </ul>
        </div>

    </div>
</div>

### Lưu ý: 
- Đầu vào tìm kiếm/Lọc đối với Mặt hàng: Loại hàng(select), nhà cung cấp(selcet), khoảng giá, tên hàng
  - Đầu vào tìm kiếm đơn hàng: trạng thái(selcet), thời gian(từ ngày-đến ngày), tên khách hàng.

- Sử dụng cách làm như trên, viết mã HTML cho view tìm kiếm và hiển thị khách hàng với các thông tin:
Tên khách hàng, tên giao dịch, điện thoại, email, tỉnh/thành, trạng thái(Đang hoạt động or bị khoá).
- Viết mã HTML cho view tìm kiếm hiển thị người giao hàng với các thong tin: tên người giao hàng và điện thoại.


- Viết mã HTML cho view tìm kiếm hiển thị nhân viên với các thông tin hiển thị: Tên nhân viên, số điện thoại,
email, địa chỉ, ngày sinh.

- Viết mã HTML cho view tìm kiếm hiển thị loại hàng với các thông tin: tên loại hàng, miêu tả.


- Viết mã HTML cho view tìm kiếm hiển thị sản phẩm với các thông tin: ảnh,Tên sản phẩm, Mô tả sản phẩm, loại sản 
phẩm, tên nhà cung cấp, giá. Lưu ý: - Đầu vào tìm kiếm/Lọc đối với Mặt hàng: Loại hàng(select), nhà cung cấp(selcet), khoảng giá, tên hàng

- Viết mã HtML cho view tìm kiếm hiển thị Đơn hàng với các thông tin: Mã đơn hàng, Tên sản phẩm, tên shipper,
số điện thoại khách hàng, địa chỉ của khách hàng, thời gian đặt, trạng thái
Lưu ý: - Đầu vào tìm kiếm đơn hàng: trạng thái(selcet), thời gian(từ ngày-đến ngày), tên khách hàng.

- Tốt lắm: dựa vào view mẫu của nhập dữ liệu của nhà cung cấp với các thông tin cần nhập:
<div class="row justify-content-center">
    <div class="col-md-12">
        <div class="card card-primary card-outline">
            <div class="card-header">
                <h3 class="card-title">Thông tin nhà cung cấp</h3>
            </div>

            <form action="~/Supplier/Create" method="post">

                <input type="hidden" name="SupplierID" value="@Model?.SupplierID" />

                <div class="card-body">

                    <div class="mb-3">
                        <label class="form-label">Tên nhà cung cấp <span class="text-danger">*</span></label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="bi bi-building"></i></span>
                            <input type="text" class="form-control" name="SupplierName" placeholder="Nhập tên công ty..." required autofocus>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Tên giao dịch</label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-person-badge"></i></span>
                                <input type="text" class="form-control" name="ContactName" placeholder="Tên người liên hệ/giao dịch">
                            </div>
                        </div>

                        <div class="col-md-6 mb-3">
                            <label class="form-label">Điện thoại <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-telephone"></i></span>
                                <input type="text" class="form-control" name="Phone" placeholder="Số điện thoại" required>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <label class="form-label">Email <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-envelope"></i></span>
                                <input type="email" class="form-control" name="Email" placeholder="Email liên hệ" required>
                            </div>
                        </div>

                        <div class="col-md-6 mb-3">
                            <label class="form-label">Tỉnh/Thành phố <span class="text-danger">*</span></label>
                            <div class="input-group">
                                <span class="input-group-text"><i class="bi bi-geo-alt"></i></span>
                                <select class="form-select" name="City" required>
                                    <option value="">-- Chọn Tỉnh/Thành --</option>
                                    <option value="Hà Nội">Hà Nội</option>
                                    <option value="Hồ Chí Minh">Hồ Chí Minh</option>
                                    <option value="Đà Nẵng">Đà Nẵng</option>
                                    <option value="Cần Thơ">Cần Thơ</option>
                                    <option value="Hải Phòng">Hải Phòng</option>
                                </select>
                            </div>
                        </div>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Địa chỉ</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="bi bi-map"></i></span>
                            <input type="text" class="form-control" name="Address" placeholder="Số nhà, tên đường...">
                        </div>
                    </div>

                </div> <div class="card-footer text-end">
                    <a href="~/Supplier" class="btn btn-secondary">
                        <i class="bi bi-x-circle"></i> Bỏ qua
                    </a>

                    <button type="submit" class="btn btn-primary">
                        <i class="bi bi-save"></i> Lưu dữ liệu
                    </button>
                </div>

            </form>
        </div>
    </div>
</div>

- sử dụng cách làm như trên để Viết mã HTML cho view có chức năng nhập dữ liệu của khách hàng với các thông tin cần nhập:
- Tên khách hàng, Tên người liên hệ,Tỉnh/Thành phố,Địa chỉ,Số điện thoại,Email,Mật khẩu,trạng thái(select). hãy sắp xếp 
thông tin cho phù hợp.- Viết mã HTML cho view có chức năng nhập dữ liệu của shipper với các thông tin cần nhập:
- Tên shipper, số điện thoại

- Viết mã HTML cho view có chức năng nhập dữ liệu của nhân viên với các thông tin cần nhập:
- Họ và tên, Ngày sinh, Địa chỉ, Số điện thoại, Email, Mật khẩu,Ảnh,Tình trạng làm việc,Chức vụ
- Viết mã HTML cho view có chức năng nhập dữ liệu của loại hàng với các thông tin cần nhập:
- CategoryName, Description
- Viết mã HTML cho view có chức năng nhập dữ liệu của mặt hàng với các thông tin cần nhập:
- ProductName,ProductDescription,SupplierID,CategoryID(Select để chọn loại hàng(Tên hàng)),
 Unit,Price,Photo(PhotoID,ProductID,Photo,Description,DisplayOrder,IsHidden),IsSelling

- Viết mã HTML cho view có chức năng nhập dữ liệu của lập đơn hàng với các thông tin cần nhập:
CustomerID,OrderTime,DeliveryProvince,DeliveryAddress,EmployeeID,AcceptTime,ShipperID,ShippedTime,FinishedTime,Status


- Dự vào view mẫu của xoá nhà cung cấp hãy giúp tôi:
- Viết mã HTML cho view xoá khách hàng nhằm hiển thị thông tin của khách hàng cần xoá và xác nhận
- Viết mã HTML cho view xoá g nhằm hiển thị thông tin của khách hàng cần xoá và xác nhận

Viết mã HTML cho view có chức năng nhập dữ liệu của sản phẩm thêm ảnh với các thông tin cần nhập:
- Viết mã HTML cho view hiển thị hình ảnh của sản phẩm(Product Photo) với các thông tin hiển thị: hình ảnh, miêu tả hình ảnh
- không cần phải thêm tìm kiếm đâu, cái đó là 1 thể chung của product dự trên đường link này: - Product/ListAttribute/{id}:
- Product/CreateAttribute/{id}:
- Product/EditAttribute/{id}?attributeId={attributeId}:
- Product/DeleteAttribute/{id}attributeId={attributeId}:
- 