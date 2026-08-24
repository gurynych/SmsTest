Тестовые задания для «СМАРТ МИЛ СЕРВИС»: библиотека обмена с SMS API (HTTP и gRPC), консольное приложение и WPF-редактор переменных среды. .NET 8, PostgreSQL, Serilog.

### Структура
```
src/
  SmsTest.Domain/          сущности и правила: MenuItem, Order, OrderItem, Quantity
  SmsTest.Client/          библиотека обмена с SMS API (задание №1, части 1 и 2)
  SmsTest.Application/     сценарии: получение меню, сборка и отправка заказа
  SmsTest.Infrastructure/  EF Core + PostgreSQL
  SmsTest.ConsoleApp/      консольное приложение (задание №1, часть 3)
  SmsTest.WpfApp/          редактор переменных среды (задание №2)
tests/SmsTest.Tests/
```

1. Поднять PostgreSQL (или указать свою строку подключения в `src/SmsTest.ConsoleApp/appsettings.json`):
```sh
docker compose up -d
```
2. Прописать в `appsettings.json` адрес и учетные данные SMS API. Транспорт выбирается там же:
   `"Transport": "Http"` или `"Transport": "Grpc"`.

БД и таблица создаются при старте, если их нет. Позиции заказа вводятся одной строкой:
`A1004292:1;A1004293:0.408`, где код — артикул из выведенного меню. Логи — в `logs/test-sms-console-app-yyyyMMdd.log`
рядом с исполняемым файлом.

Набор переменных задаётся массивом строк в `src/SmsTest.WpfApp/appsettings.json`. Значения пишутся
в переменные среды пользователя (`EnvironmentVariableTarget.User`): видны другим приложениям и переживают
перезапуск ОС. Комментарии хранятся в `%LOCALAPPDATA%\SmsTest.WpfApp\comments.json`. Логи изменений — в
`logs/test-sms-wpf-app-yyyyMMdd.log`.
