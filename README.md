# Допуск к полугодовому экзамену

[Краткое описание (PDF)](about/about.pdf) · [Markdown](about/about.md)

## Приложение WPF

В каталоге есть фильтр по возрасту, отдельный состав команд, выгрузка в Excel и PDF-каталог с фотографиями.

Откройте wpf/publish/app/Admission.exe или запустите установщик wpf/publish/SportApp-Belaya-setup.exe. Для переноса скопируйте папку app целиком.

При запуске приложение использует SQLite. База хранится в %LOCALAPPDATA%\SportApp.Belaya\Demo\Sport.demo.ages.db. Если файла нет, приложение создаёт его и добавляет учебные данные.

Для сборки требуется .NET 9 SDK. Для запуска из Visual Studio откройте [решение Admission](wpf/Admission.slnx).

## Учебная база магазина SQLite

Создайте отдельный файл ExamShop.db в редакторе SQLite и выполните sql/ExamShop.sql целиком. Скрипт пересоздаёт учебные таблицы и заполняет их исходными данными. [ExamShop.sql](sql/ExamShop.sql)

Затем выполните sql/customer_purchase_summary.sql в том же файле базы.

[Дополнительный запрос](sql/customer_purchase_summary.sql)

[Примеры SQL и отличия от презентации](sql/upgrade.md)

Исходные материалы: [пример WPF](parent/Пример%20базовый%202026.pdf) и [лекция SQL Server](parent/SQL_Server3_1.pdf). Лекция служит источником задания. Рабочие скрипты используют SQLite.
