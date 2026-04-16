===============================================
   نظام إدارة المستشفى - HospitalSystem
   ASP.NET Core 7 MVC
===============================================

خطوات تشغيل المشروع:
---------------------
1. افتح الملف: HospitalSystem.sln في Visual Studio 2022

2. افتح Package Manager Console وشغّل:
   Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 7.0.14
   Install-Package Microsoft.EntityFrameworkCore.Tools -Version 7.0.14
   Install-Package Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation -Version 7.0.14

3. في appsettings.json تأكد من connection string صح:
   "Server=.;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True;"

4. شغّل في Package Manager Console:
   Add-Migration InitialCreate
   Update-Database

5. اضغط F5 أو Ctrl+F5 للتشغيل ✅

===============================================
المميزات:
- لوحة تحكم Dashboard مع إحصائيات
- إدارة المرضى (CRUD + بحث + تفاصيل)
- إدارة الأطباء (CRUD + بحث + بطاقات)
- إدارة المواعيد (CRUD + فلتر بالحالة)
- إدارة الوصفات الطبية (CRUD)
- واجهة عربية احترافية (Bootstrap 5 RTL)
- بيانات تجريبية جاهزة (Seed Data)
===============================================
