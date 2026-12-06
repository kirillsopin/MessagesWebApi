MessagesWebApi — ASP.NET Core Web API (.NET 8)

Як відкрити у Visual Studio:
1. Розпакуйте ZIP-архів у зручну папку.
2. Відкрийте Visual Studio 2022 або новішу.
3. Оберіть File -> Open -> Project/Solution.
4. Відкрийте файл MessagesWebApi.csproj.
5. Переконайтеся, що встановлений .NET 8 SDK.
6. Натисніть F5 або Ctrl+F5 для запуску.

API:
GET    /api/messages
GET    /api/messages/{id}
GET    /api/messages/sender?address=user1@example.com
POST   /api/messages
DELETE /api/messages/{id}

Тестування:
Після запуску відкрийте MessagesApi.http у Visual Studio.
Натискайте Send Request над потрібним запитом.

Важливо:
Повідомлення зберігаються у статичному списку в пам'яті.
Після перезапуску програми список повертається до початкових тестових даних.
Для навчального завдання база даних не використовується.
