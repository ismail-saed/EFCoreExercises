# EF Core Exercises

## قبل ما تبدأ
- .NET 8 SDK و SQL Server
- `dotnet tool install --global dotnet-ef --version 8.*`
- راجع اسم السيرفر في ملفين الـ DbContext

شغّل كل الأوامر من الفولدر اللي فيه الملف ده.

## P01_StudentSystem
```
dotnet ef migrations add InitialCreate --project P01_StudentSystem
dotnet run --project P01_StudentSystem
```

## P02_SalesDatabase
نفّذ الخطوات بالترتيب.

**STEP 1**
```
dotnet ef migrations add InitialCreate --project P02_SalesDatabase
dotnet run --project P02_SalesDatabase
```

**STEP 2:** شيل الكومنتات المكتوب عليها STEP 2 في `Models/Product.cs` و `Data/SalesContext.cs`
```
dotnet ef migrations add ProductsAddColumnDescription --project P02_SalesDatabase
dotnet ef database update --project P02_SalesDatabase
```

**STEP 3:** شيل كومنت STEP 3 في `Data/SalesContext.cs`
```
dotnet ef migrations add SalesAddDateDefault --project P02_SalesDatabase
dotnet run --project P02_SalesDatabase
```
آخر سطر في الـ output المفروض يعرض تاريخ ووقت دلوقتي.
