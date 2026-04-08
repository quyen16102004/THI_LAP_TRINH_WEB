Nhược điểm:
*Customer*
- khi tiềm kiếm dẫn đến load lại toàn trang web
- chưa lưu lại "bookmark" tìm kiếm khi chuyển trang
	- khi thực heinej tìm kiếm(Search) thì lưu điều kiện tìm kiếm lại
	- Khi nhập đầu vào tìm kiếm(Index): kiểm tra xem có điều kiện đnag lưu không? nếu có thì dùng luôn, ko thì tạo điều kiến mới
	sử dụng session để lưu.
	Trong ASP.Net core MVC, muốn dùng session thì phải đăng ký.

- Khi action truyền dư xlieuejc ho view(Dưới dạng model) 
		return View(DuLieu);
- (Dữ liệu này là 1 object thuộc class nào đó)
- Phải biết được kiểu dữu liệu của dữ liệu đó là gì?
- trong View nhận dữ liệu, phải khia báo kiểu dữ liệu nhận được là gì

- nhữngg đối tượng nhập dữ liệu vào form, muốn gửi được dữ liệu lên server:
- phải có thuộc tính name 
- giá trị thuộc tính phải trùng với tên thuộc tham số của 