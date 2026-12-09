НОМЫН САНГИЙН БҮРТГЭЛИЙН СИСТЕМ — C# Windows Forms бие даалт
==============================================================

АЖИЛЛУУЛАХ
1. Visual Studio 2022 нээнэ (".NET desktop development" workload суусан байх).
2. File > Open > Project/Solution > LibraryApp.sln сонгоно.
3. F5 дарж ажиллуулна.
4. Нэвтрэх: хэрэглэгч = admin, нууц үг = 1234
   эсвэл "Шинэ бүртгэл үүсгэх" товчоор өөрийн бүртгэл үүсгэнэ.

SQL SERVER
- Хэрэглэгчийн бүртгэл SQL Server дээр хадгалагдана (NomiinSanDB өгөгдлийн сан, dbo.Khereglegch хүснэгт).
- Анхдагч сервер: (localdb)\MSSQLLocalDB. Visual Studio Installer-ээр
  "SQL Server Express LocalDB" суусан байх ёстой.
- Өөр сервер (жишээ нь .\SQLEXPRESS) ашиглах бол Data\KhereglegchiinSan.cs доторх Server-ийн утгыг солино.
- Өгөгдлийн сан, хүснэгтийг програм анх ажиллахдаа өөрөө үүсгэнэ. Гараар үүсгэх бол NomiinSanDB.sql.
- Нууц үгийг шууд биш, давс нэмсэн hash (PBKDF2-SHA256) хэлбэрээр хадгална.
- Microsoft.Data.SqlClient NuGet багцыг Visual Studio анх build хийхдээ автоматаар татна (интернэт хэрэгтэй).

ФОРМУУД
1. NevtrekhForm — Нэвтрэх, SQL-ээр шалгана (3 удаа буруу бол хаагдана)
   BurtgelForm  — Шинэ хэрэглэгч бүртгэх (SQL-д хадгална)
2. UndsenForm   — Үндсэн цонх: номын жагсаалт, хайлт, төрлөөр шүүх, цэс, төлөвийн мөр
3. NomForm    — Ном нэмэх / засах (шалгалт: ErrorProvider)
4. ZeelForm   — Ном зээлдүүлэх, буцаан авах, хугацаа хэтэрсэн бол торгууль
5. MedeelelForm — Програмын тухай (өөрийн нэрээ бичээрэй)

АШИГЛАСАН CONTROL-ууд
Form, Label, TextBox, Button, ComboBox, CheckBox, NumericUpDown, DateTimePicker,
DataGridView, GroupBox, Panel, FlowLayoutPanel, MenuStrip, StatusStrip,
ErrorProvider, MessageBox

ӨГӨГДӨЛ
Хэрэглэгч SQL Server дээр. Ном, зээлийн мэдээлэл програм ажиллах хавтасны data\books.txt, data\loans.txt файлд хадгалагдана
(bin\Debug\net8.0-windows\data\). Анх ажиллуулахад жишээ 5 ном үүснэ.

ТЭМДЭГЛЭЛ
- Бүх форм Designer-тэй (*.Designer.cs). Файл дээр давхар дарахад Designer цонх нээгдэнэ, F7 дарвал код руу шилжинэ.
