# ỨNG DỤNG WEB BÁN TRÀ SỮA - TRÀ SỮA LYLY

- **Đề tài tiểu luận cuối kỳ:** Phân tích, thiết kế và đề xuất xây dựng ứng dụng Web bán trà sữa sử dụng ASP.NET MVC và Entity Framework
- **MSSV:** `2400000348`
- **Tên CSDL (DB Name):** `2400000348`
- **SQL Server (local):** `localhost`

---

## 1. Công nghệ sử dụng
- ASP.NET Web Application (.NET Framework 4.8) — **ASP.NET MVC 5.2.9**
- **ADO.NET - Entity Framework 6.4.4** (ánh xạ CSDL SQL Server)
- **LINQ** (truy vấn sản phẩm, đăng nhập, đơn hàng, tính tổng tiền)
- **Microsoft SQL Server** (tương thích SQL Server 2019 trở lên)

---

## 2. Các chức năng chính
- **Đăng nhập / Đăng xuất:** `/Account/Login`, `/Account/Logout`
- **Danh sách sản phẩm & lọc danh mục:** `/Product` (tên sản phẩm, giá tiền, nút xem giỏ hàng)
- **Chi tiết sản phẩm:** `/Product/Details/{id}` (tên sản phẩm, giá tiền, mô tả chi tiết, nút cho vào giỏ hàng, nút xem giỏ hàng)
- **Giỏ hàng:** `/Cart` (danh sách sản phẩm trong giỏ, giá tiền từng món, tăng/giảm số lượng, nút gỡ bỏ từng món, tổng tiền giỏ hàng, nút thanh toán)
- **Thanh toán & Hóa đơn:** `/Cart/Checkout`, `/Cart/Invoice/{id}` (danh sách sản phẩm đã thanh toán, giá tiền từng món, tổng tiền thanh toán, hỗ trợ in hóa đơn)
- **Lịch sử đơn hàng:** `/Cart/OrderHistory` (`Customer` xem đơn của mình, `Admin` xem toàn bộ đơn)

---

## 3. Hướng dẫn cài đặt và chạy chương trình (Local)
1. Mở **SQL Server Management Studio (SSMS)**, kết nối `localhost`, mở và chạy file:
   - `Database\2400000348.sql` — tạo CSDL `2400000348` cùng 4 bảng (`Users`, `Products`, `Orders`, `OrderDetails`) và dữ liệu mẫu.
   - *(Lưu ý: `Database\TraSuaLyLyDB_Host_SQL2019.sql` chỉ dùng khi import lên hosting đã tạo sẵn CSDL, không dùng chạy tạo mới ở local).*
2. Mở file `TraSuaLyLyMVC.sln` bằng **Visual Studio**.
3. Kiểm tra chuỗi kết nối trong `TraSuaLyLyMVC\Web.config`:
   ```xml
   connectionString="Data Source=localhost;Initial Catalog=2400000348;Integrated Security=True;MultipleActiveResultSets=True;"
   ```
   *(Nếu máy sử dụng SQL Server Express thì đổi `localhost` thành `localhost\SQLEXPRESS` khi test trên máy đó).*
4. Nhấn **F5** để build và chạy ứng dụng.

### Tài khoản đăng nhập mẫu
| Tài khoản | Mật khẩu | Vai trò |
| :--- | :--- | :--- |
| `admin` | `admin` | `Admin` |
| `khachhang` | `123` | `Customer` |
