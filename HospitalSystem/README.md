# نظام إدارة المستشفى - HospitalSystem
## ASP.NET Core MVC 7 | Entity Framework Core | SQL Server

## خطوات تشغيل المشروع

### 1 - افتح ملف HospitalSystem.sln في Visual Studio

### 2 - تأكد من SQL Server
افتح appsettings.json وتأكد من connection string:
  Server=.;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True;
لو عندك SQLEXPRESS غيّر Server=. الى Server=.\SQLEXPRESS

### 3 - أنشئ الداتابيز
افتح Package Manager Console واكتب:
  Add-Migration InitialCreate
  Update-Database

### 4 - شغّل المشروع بـ F5

## مميزات النظام
- لوحة تحكم بإحصائيات كاملة
- إدارة المرضى (إضافة / تعديل / حذف / بحث / تفاصيل)
- إدارة الأطباء (إضافة / تعديل / حذف / بحث / تفاصيل)
- إدارة المواعيد (حجز / تعديل / تصفية بالحالة)
- الوصفات الطبية (إضافة لكل موعد / تعديل / حذف)
- واجهة عربية RTL احترافية
- بيانات تجريبية جاهزة (3 أطباء + 2 مرضى)
