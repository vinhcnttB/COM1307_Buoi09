# Buổi 9 · Kiểm thử tự động

Dự án mẫu **EduReg** được xây dựng theo phiếu thực hành và slide Buổi 9.

## Quy ước áp dụng

- **Điểm trung bình:** làm tròn nửa ra xa 0; số tín chỉ phải dương; điểm số nhận kiểu `double`.
- **Học phí:** mã diện không xác định được xử lý theo nhánh mặc định trong slide.

## Hướng dẫn chạy lại

**Java** (Java 17+, Maven)

1. Vào thư mục `java/edureg-java`.
2. Chạy `mvn -B verify`.
3. Xem báo cáo tại `target/surefire-reports` và `target/site/jacoco`.

Bước `verify` yêu cầu độ bao phủ nhánh tối thiểu 80% cho lớp `KiemTraTrungLich`.

**.NET** (SDK 8)

1. Vào thư mục `dotnet`.
2. Chạy `dotnet test --collect "XPlat Code Coverage"`.

Bộ kiểm thử gồm 44 ca: 10 ca gốc học phí, 20 ca CSV, 8 ca AI và 6 ca điểm trung bình.
