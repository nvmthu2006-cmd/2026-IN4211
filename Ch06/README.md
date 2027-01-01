# EduHub — Bài tập Chương 6 (IN4211)

![Ch06 CI](https://github.com/nvmthu2006-cmd/2026-IN4211/actions/workflows/ch06-ci.yml/badge.svg?branch=main)

Bài tập Chương 6 tiếp tục hệ thống EduHub đã xây dựng ở Chương 1–5. Nội dung bổ sung gồm unit test với xUnit/Moq, integration test cho Web API, Docker multi-stage, Docker Compose và GitHub Actions CI/CD.

## 1. Công nghệ

- .NET 10, C# và ASP.NET Core Web API.
- xUnit, Moq, FluentAssertions và Coverlet.
- EF Core, PostgreSQL; integration test dùng EF Core InMemory khi không cấu hình connection string.
- Docker, Docker Compose và GitHub Container Registry (GHCR).
- GitHub Actions để tự động restore, build, test, đo coverage và push image.

## 2. Cấu trúc thư mục

```text
Ch06/
├── EduHub.Domain/
├── EduHub.Application/
├── EduHub.Infrastructure/
├── EduHub.API/
│   └── Dockerfile
├── EduHub.Tests/
│   ├── Auth/
│   ├── CheckIns/
│   ├── Clubs/
│   ├── Events/
│   ├── Integration/
│   └── Registrations/
├── EduHub.sln
├── docker-compose.yml
├── .env.example
└── README.md

.github/workflows/ch06-ci.yml   # workflow đặt ở thư mục gốc repository
```

## 3. Chạy kiểm thử

Mở terminal tại thư mục `Ch06`:

```powershell
dotnet restore EduHub.sln
dotnet build EduHub.sln --configuration Release
dotnet test EduHub.sln --configuration Release
```

Đo coverage:

```powershell
dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage
```

Nếu muốn tạo báo cáo HTML (cài công cụ một lần):

```powershell
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"coverage/**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html
```

Mở `coverage-report/index.html` để xem kết quả. Mục tiêu bài tập là coverage từ 50% trở lên, tập trung vào logic nghiệp vụ. Không ghi một tỷ lệ coverage vào báo cáo nếu chưa chạy và kiểm tra báo cáo thực tế.

## 4. Chạy API trực tiếp

PowerShell:

```powershell
$env:JwtSettings__Secret = "thay-bang-chuoi-ngau-nhien-it-nhat-32-ky-tu"
dotnet run --project EduHub.API --urls http://localhost:5099
```

Mở Swagger tại `http://localhost:5099/swagger` và health endpoint tại `http://localhost:5099/healthz`.

## 5. Chạy bằng Docker Compose

Tạo file `.env` từ file mẫu và thay các giá trị mẫu:

```powershell
Copy-Item .env.example .env
```

Mở `.env`, đặt `DB_PASSWORD` thành mật khẩu riêng và `JwtSettings__Secret` thành chuỗi ngẫu nhiên dài ít nhất 32 ký tự. Không commit file `.env` lên GitHub.

Sau đó chạy:

```powershell
docker compose up -d --build
docker compose ps
```

Kiểm tra API:

```powershell
Invoke-WebRequest http://localhost:8080/healthz
```

Swagger: `http://localhost:8080/swagger`.

Dừng hệ thống:

```powershell
docker compose down
```

Muốn xóa cả dữ liệu PostgreSQL trong volume (chỉ làm khi chấp nhận mất dữ liệu):

```powershell
docker compose down -v
```

## 6. Integration test chính

Bộ integration test dùng `WebApplicationFactory<Program>` để khởi động API trong bộ nhớ và kiểm tra các luồng HTTP, gồm:

- `GET /api/clubs` — trả `200 OK` khi request hợp lệ.
- `POST /api/clubs` — trả `201 Created` khi tạo CLB hợp lệ.
- `GET /api/clubs/{id}` — trả `404 Not Found` khi không tồn tại.
- Các trường hợp bổ sung: chưa đăng nhập, sai quyền, tên CLB rỗng và `/healthz`.

Khi không có connection string, ứng dụng dùng database InMemory cho kiểm thử. Khi chạy bằng Compose, API kết nối PostgreSQL qua hostname `postgres`.

## 7. GitHub Actions và Docker image

Workflow nằm tại `.github/workflows/ch06-ci.yml` ở **thư mục gốc repository**, không đặt bên trong `Ch06`, vì GitHub chỉ tự nhận workflow ở vị trí này.

- Mỗi lần push hoặc mở Pull Request: restore → build → test → lưu báo cáo coverage.
- Chỉ khi push trực tiếp vào `main` và job kiểm thử thành công: build Docker image và push lên GHCR.
- Image được gắn hai tag `latest` và mã commit SHA.

Image dự kiến có tên:

```text
ghcr.io/nvmthu2006-cmd/eduhub-api:latest
```

## 8. Lưu ý bảo mật

- Không đưa `.env`, mật khẩu database hoặc JWT secret thật lên GitHub.
- Chỉ commit `.env.example` với giá trị hướng dẫn.
- Không dùng secret mẫu trong môi trường triển khai thật.
- Không tự nhận CI xanh, coverage đạt 50% hoặc image dưới 200 MB khi chưa có kết quả chạy thực tế.
