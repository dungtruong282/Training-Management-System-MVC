# Training Management System

## 1. Giới thiệu

Training Management System là hệ thống quản lý đào tạo nội bộ được xây dựng nhằm hỗ trợ quản lý các hoạt động đào tạo trong doanh nghiệp.

Hệ thống cho phép quản lý phòng ban, người dùng, giảng viên, khóa học và lịch đào tạo. Ứng dụng được phát triển theo mô hình ASP.NET Core MVC, sử dụng Entity Framework Core để làm việc với cơ sở dữ liệu SQL Server và ASP.NET Core Identity để thực hiện xác thực và phân quyền người dùng.

Dự án được xây dựng với mục tiêu thực hành và áp dụng các kiến thức về lập trình C#, ASP.NET Core MVC, Entity Framework Core, SQL Server, xác thực người dùng, phân quyền và quản lý mã nguồn bằng Git/GitHub.

## Screenshots

### Đăng nhập

![Login](docs/images/01-login.png)

### Trang chủ

![Home](docs/images/02-home.png)

### Quản lý phòng ban

![Departments](docs/images/03-department.png)

### Quản lý người dùng

![Users](docs/images/04-user.png)

### Quản lý giảng viên

![Instructors](docs/images/05-instructors.png)

### Quản lý khóa học

![Courses](docs/images/06-courses.png)

### Quản lý lịch đào tạo

![Training Schedules](docs/images/07-training-schedule.png)

### Tạo lịch đào tạo

![Create Training Schedule](docs/images/08-create-training-schedule.png)


### Giao diện Employee

![Employee Role](docs/images/09-employee-role.png)

## 2. Chức năng chính

### Xác thực người dùng

- Đăng nhập.
- Đăng xuất.
- Xác thực người dùng bằng ASP.NET Core Identity.
- Sử dụng Cookie Authentication.
- Mật khẩu được lưu dưới dạng Password Hash.
- Ngăn người dùng chưa đăng nhập truy cập các chức năng quản lý.

### Phân quyền người dùng

Hệ thống hỗ trợ hai vai trò:

#### Admin

- Xem danh sách dữ liệu.
- Xem thông tin chi tiết.
- Thêm dữ liệu.
- Chỉnh sửa dữ liệu.
- Xóa dữ liệu.

#### Employee

- Xem danh sách dữ liệu.
- Xem thông tin chi tiết.
- Không được phép thêm dữ liệu.
- Không được phép chỉnh sửa dữ liệu.
- Không được phép xóa dữ liệu.

Việc phân quyền được kiểm tra tại Controller bằng ASP.NET Core Authorization.

---

## 3. Quản lý phòng ban

Module Department hỗ trợ:

- Hiển thị danh sách phòng ban.
- Thêm phòng ban.
- Xem chi tiết phòng ban.
- Chỉnh sửa thông tin phòng ban.
- Xóa phòng ban.
- Kiểm tra mã phòng ban trùng.
- Validation dữ liệu đầu vào.

---

## 4. Quản lý người dùng

Module User hỗ trợ:

- Hiển thị danh sách người dùng.
- Thêm người dùng.
- Xem thông tin chi tiết.
- Chỉnh sửa thông tin.
- Xóa người dùng.
- Liên kết người dùng với phòng ban.
- Chọn phòng ban bằng Dropdown List.
- Kiểm tra Email trùng.
- Kiểm tra định dạng Email.

Mỗi User thuộc một Department.

---

## 5. Quản lý giảng viên

Module Instructor hỗ trợ:

- Hiển thị danh sách giảng viên.
- Thêm giảng viên.
- Xem thông tin chi tiết.
- Chỉnh sửa thông tin.
- Xóa giảng viên.
- Liên kết giảng viên với phòng ban.
- Kiểm tra mã giảng viên trùng.
- Kiểm tra Email trùng.
- Validation dữ liệu.

Mỗi Instructor thuộc một Department.

---

## 6. Quản lý khóa học

Module Course hỗ trợ:

- Hiển thị danh sách khóa học.
- Thêm khóa học.
- Xem thông tin chi tiết.
- Chỉnh sửa khóa học.
- Xóa khóa học.
- Liên kết khóa học với phòng ban.
- Kiểm tra mã khóa học trùng.
- Kiểm tra thời lượng khóa học.
- Validation dữ liệu.

Mỗi Course thuộc một Department.

---

## 7. Quản lý lịch đào tạo

Module Training Schedule hỗ trợ:

- Hiển thị danh sách lịch đào tạo.
- Thêm lịch đào tạo.
- Xem thông tin chi tiết.
- Chỉnh sửa lịch đào tạo.
- Xóa lịch đào tạo.
- Chọn khóa học.
- Chọn giảng viên.
- Quản lý thời gian bắt đầu và kết thúc.
- Quản lý địa điểm đào tạo.
- Kiểm tra thời gian bắt đầu và kết thúc hợp lệ.
- Phát hiện lịch đào tạo bị trùng của cùng một giảng viên.

Mỗi Training Schedule liên kết với một Course và một Instructor.

---

## 8. Công nghệ sử dụng

### Backend

- C#
- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core
- LINQ
- Async/Await

### Frontend

- Razor Views
- HTML5
- CSS3
- Bootstrap
- JavaScript

### Database

- SQL Server
- SQL Server LocalDB
- Entity Framework Core Migrations

### Authentication & Authorization

- ASP.NET Core Identity
- Cookie Authentication
- Password Hashing
- Role-based Authorization

### Development Tools

- Visual Studio Code
- .NET CLI
- Git
- GitHub

---

## 9. Kiến trúc hệ thống

Dự án được xây dựng theo mô hình ASP.NET Core MVC.

```text
Browser
   |
   v
Routing
   |
   v
Controller
   |
   v
Entity Framework Core
   |
   v
SQL Server
   |
   v
Controller
   |
   v
Razor View
   |
   v
HTML Response
   |
   v
Browser