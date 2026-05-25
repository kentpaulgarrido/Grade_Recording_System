# Kent Paul Garrido Grade Recording System

A complete shared-database grade recording system with:

- PHP + MySQL web application
- Visual Studio C# WinForms desktop application
- One shared MySQL database so both apps read/write the same students, subjects, and grades

## Default Login

Username: `admin`  
Password: `admin123`

## Database Setup

1. Open MySQL / phpMyAdmin.
2. Import `database/schema.sql`.
3. Import `database/seed_admin.sql`.
4. Confirm this database exists: `kent_grade_system`.

## PHP Web App Setup

1. Copy the `php-web` folder into your local server folder:
   - XAMPP: `htdocs/kent-grade-system`
   - WAMP: `www/kent-grade-system`
2. Open `php-web/config.php` and update the MySQL username/password if needed.
3. Visit:
   - `http://localhost/kent-grade-system/login.php`
4. Login with `admin / admin123`.

## Visual Studio Desktop Setup

1. Open `visual-studio-desktop/KentPaulGradeDesktop.sln` in Visual Studio.
2. Restore NuGet packages if Visual Studio asks.
3. Open `KentPaulGradeDesktop/AppConfig.cs` and update the MySQL username/password if needed.
4. Build and run.
5. Login with `admin / admin123`.

## Notes

- Both apps connect to the same MySQL database.
- The PHP app uses PDO prepared statements.
- The desktop app uses MySqlConnector and BCrypt.Net-Next.
- For school use, change the default admin password after installation.
