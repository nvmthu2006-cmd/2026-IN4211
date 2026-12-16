# SOLID Analysis - EduHub

Phân tích dựa trên `ClubManager.cs` ban đầu trong thư mục starter.

## 1. Single Responsibility Principle (SRP)

**Vị trí:** `ClubManager.cs`, dòng 35-64, phương thức `CreateClub`.

**Vi phạm:** Phương thức vừa kiểm tra dữ liệu, tạo và lưu câu lạc bộ, ghi nhật ký, vừa gửi thông báo.

**Hậu quả:** Nhiều trách nhiệm thay đổi cùng nằm trong một phương thức, khiến bảo trì và kiểm thử khó khăn.

**Khắc phục:** Tách nghiệp vụ câu lạc bộ vào `ClubService`, lưu trữ vào `IClubRepository`, ghi log vào `IAppLogger` và gửi thông báo vào `INotificationService`.

## 2. Open/Closed Principle (OCP)

**Vị trí:** `ClubManager.cs`, dòng 50-63, các nhánh `if/else` trong `CreateClub`.

**Vi phạm:** Muốn thêm kênh thông báo mới phải sửa trực tiếp chuỗi điều kiện trong phương thức.

**Hậu quả:** Mở rộng chức năng làm thay đổi code cũ và tăng nguy cơ phát sinh lỗi.

**Khắc phục:** Dùng `NotificationChannel`, `INotificationService` và `NotificationServiceFactory`.

## 3. Dependency Inversion Principle (DIP)

**Vị trí:** `ClubManager.cs`, dòng 47-48, 78-79 và 110-111.

**Vi phạm:** `ClubManager` gọi trực tiếp `File.AppendAllText` thay vì phụ thuộc vào một abstraction ghi log.

**Hậu quả:** Khó thay đổi nơi ghi log và khó thay thế logger trong unit test.

**Khắc phục:** Tạo `IAppLogger`, các implementation như `ConsoleLogger`, `FileLogger` và inject qua constructor.

## 4. SRP và OCP

**Vị trí:** `ClubManager.cs`, dòng 101-113, phương thức `PrintClubReport`.

**Vi phạm:** Phương thức vừa tổng hợp số liệu, hiển thị báo cáo, vừa ghi log. Muốn thêm CSV phải sửa phương thức này.

**Hậu quả:** Trách nhiệm báo cáo bị gắn chặt với cách trình bày cụ thể.

**Khắc phục:** Tách `ReportService` và dùng `IReportStrategy` với các chiến lược Console và CSV.

## 5. SRP và Observer

**Vị trí:** `ClubManager.cs`, dòng 86-98, phương thức `CreateEvent`.

**Vi phạm:** Tạo sự kiện đồng thời duyệt toàn bộ thành viên để gửi thông báo và ghi log.

**Hậu quả:** Nghiệp vụ tạo sự kiện phụ thuộc trực tiếp vào các hành động thông báo.

**Khắc phục:** `EventService` phát thông báo qua `IEventObserver`; `EmailNotifier` và `LogNotifier` tự xử lý trách nhiệm của mình.
