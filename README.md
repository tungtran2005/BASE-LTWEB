PM> Scaffold-DbContext "Server=YOUR_SERVER_NAME;Database=School;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -Project YourProjectName -OutputDir Models
PM> Scaffold-DbContext "Server=.;Database=School;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -Project DBFirstApp -OutputDir Models

import bootstrap
<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

| Ký hiệu | Nghĩa                 |    |
| ------- | --------------------- | -- |
| `^`     | Bắt đầu chuỗi         |    |
| `$`     | Kết thúc chuỗi        |    |
| `.`     | Bất kỳ ký tự nào      |    |
| `\`     | Escape ký tự đặc biệt |    |
| `|'     | OR                    |
| `()`    | Nhóm                  |
| Ký hiệu | Nghĩa                 |
| ------- | --------------------- |
| `\d`    | số (0–9)              |
| `\D`    | không phải số         |
| `\w`    | chữ + số + _          |
| `\W`    | không phải \w         |
| `\s`    | khoảng trắng          |
| `\S`    | không có khoảng trắng |
| Ký hiệu | Nghĩa            |
| ------- | ---------------- |
| `*`     | 0 hoặc nhiều lần |
| `+`     | 1 hoặc nhiều lần |
| `?`     | 0 hoặc 1         |
| `{n}`   | đúng n lần       |
| `{n,}`  | từ n lần trở lên |
| `{n,m}` | từ n đến m lần   |
