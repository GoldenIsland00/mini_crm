# پنل مدیریت تیم و CRM فروش (C# Windows Forms + SQL Server)

نسخه دسکتاپ پروژه HTML قبلی، با معماری کلاینت/سرور روی شبکه داخلی.

## ساختار پوشه‌ها

```
TeamPanelCRM/
├── App.config                 ← Connection String (مهم)
├── Program.cs
├── TeamPanelCRM.csproj
├── Database/
│   └── 01_CreateDatabase.sql  ← اسکریپت ساخت دیتابیس
├── Models/
│   ├── User.cs
│   ├── TaskItem.cs
│   ├── NoteItem.cs
│   ├── Lead.cs
│   └── HistoryItem.cs
├── Data/
│   ├── Db.cs
│   ├── UserRepository.cs
│   ├── TaskRepository.cs
│   ├── NoteRepository.cs
│   └── LeadRepository.cs
├── Forms/
│   ├── LoginForm.cs
│   ├── MainForm.cs
│   └── AdminForm.cs
└── Properties/
    └── AssemblyInfo.cs
```

---

## قدم ۱ – آماده‌سازی سرور (ماشین اصلی)

1. **نصب SQL Server Express** (یا بالاتر)
2. در نصب، حالت **Mixed Mode** را انتخاب کنید و رمز `sa` را تنظیم کنید.
3. SQL Server Configuration Manager:
   - Protocols → **TCP/IP = Enabled**
   - TCP Port = **1433**
   - سرویس را Restart کنید
4. فایروال ویندوز: پورت **1433** را باز کنید (Inbound).
5. SSMS را باز کنید و فایل `Database/01_CreateDatabase.sql` را اجرا کنید.
6. IP ماشین سرور را یادداشت کنید (مثلاً `192.168.1.10`).

---

## قدم ۲ – تنظیم Connection String

فایل `App.config` را باز کنید و این بخش را ویرایش کنید:

```xml
<add name="TeamPanelDb"
     connectionString="Server=192.168.1.10;Database=TeamPanelCRM;User Id=sa;Password=YourStrongPassword;TrustServerCertificate=True;"
     providerName="System.Data.SqlClient" />
```

| محل اجرا | مقدار Server |
|----------|--------------|
| روی خود سرور | `localhost` یا `.` یا `.\SQLEXPRESS` |
| روی کلاینت‌ها | IP سرور، مثلاً `192.168.1.10` |

اگر Instance Name دارید (مثلاً SQLEXPRESS):
`Server=192.168.1.10\SQLEXPRESS;...`

---

## قدم ۳ – باز کردن پروژه در Visual Studio

1. Visual Studio 2019/2022 را باز کنید.
2. File → Open → Project/Solution → فایل `TeamPanelCRM.csproj` را انتخاب کنید.
3. Build → Build Solution (یا F6).
4. F5 برای اجرا.

### کاربران پیش‌فرض (رمز همه: `110`)

| شناسه | نام       | نقش  |
|-------|-----------|------|
| u1    | تقی‌زاده  | مدیر |
| u2    | استاد     | کاربر |
| u3    | محمدی     | کاربر |
| u4    | حق‌پرست   | کاربر |

---

## قدم ۴ – نصب روی کلاینت‌ها

1. پروژه را در حالت **Release** بیلد کنید.
2. محتویات پوشه `bin\Release` را روی هر کلاینت کپی کنید.
3. روی هر کلاینت فقط `App.config` را طوری ویرایش کنید که IP سرور درست باشد.
4. نیازی به نصب SQL Server روی کلاینت نیست.

---

## قابلیت‌ها

- ورود چندکاربره با رمز
- **تنظیمات اتصال سرور از صفحه ورود** (IP / تست اتصال / ذخیره — مناسب کلاینت‌ها)
- وظایف روزانه (+۱ / −۱ / ویرایش / حذف)
- جابه‌جایی خودکار شمارنده به روز بعد (Rollover)
- یادداشت و یادآوری با فیلتر امروز / گذشته / آینده
- ماژول CRM فروش (قیف فروش ۶ مرحله‌ای)
- **هدف فروش ماهانه فقط بر اساس تعداد**
- **خروجی اکسل (CSV)** از سرنخ‌ها و گزارش‌ها
- **اشتراک‌گذاری سرنخ** با سایر کاربران (تغییر مسئول)
- مدیریت کاربران (فقط مدیر)
- تغییر رمز توسط هر کاربر
- ظاهر مدرن‌تر و پنل‌های بهبودیافته

---

## عیب‌یابی اتصال

| مشکل | راه‌حل |
|------|--------|
| Cannot connect to server | IP و پورت ۱۴۳۳ و فایروال را چک کنید |
| Login failed for user sa | رمز sa یا Mixed Mode را بررسی کنید |
| Network-related error | TCP/IP را در Configuration Manager Enable کنید |
| Instance | اگر SQLEXPRESS است در Server بنویسید: `IP\SQLEXPRESS` |

تست سریع از کلاینت:
```
telnet 192.168.1.10 1433
```
یا در PowerShell:
```powershell
Test-NetConnection 192.168.1.10 -Port 1433
```

---

## توسعه بعدی (پیشنهادی)

- نمودار ۳۰ روزه با Chart control
- تقویم شمسی کامل
- اعلان یادآوری‌های امروز هنگام ورود
- سرویس Windows برای Backup خودکار دیتابیس
