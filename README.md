dotnet run --project Messenger.Server -- server
dotnet run --project Messenger.Server -- client 127.0.0.1

dotnet run --project Messenger.Server -- chat-server
dotnet run --project Messenger.Server -- chat-client 127.0.0.1 ИМЯ
dotnet run --project Messenger.Server -- chat-client 192.168.1.5 ИМЯ

/list — список участников (только вам)
/w Имя текст — личное сообщение
