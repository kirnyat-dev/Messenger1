
## Задание 1
    dotnet run --project Messenger.Server -- server
    dotnet run --project Messenger.Server -- client 127.0.0.1

## Задание 2
    dotnet run --project Messenger.Server -- chat-server
    dotnet run --project Messenger.Server -- chat-client 127.0.0.1 qweqwe
    dotnet run --project Messenger.Server -- chat-client 192.168.1.5 ewqewq

## Задание 3
    /list — список участников (только вам)
    /w Имя текст — личное сообщение

# (UDP)
    dotnet run --project Messenger.Server -- discover-server Класс-101
    dotnet run --project Messenger.Server -- discover-client

    dotnet run --project Messenger.Server -- presence-server
    dotnet run --project Messenger.Server -- presence-client 127.0.0.1 qweqweq

## Шаг проекта
    dotnet run --project Messenger.Server -- messenger-server Класс-101
    dotnet run --project Messenger.Server -- chat-auto qweqweq

## Задание 3:
    dotnet run --project Messenger.Server -- flood-receiver
    dotnet run --project Messenger.Server -- flood-sender 127.0.0.1 100000
    dotnet run --project Messenger.Server -- reliable-receiver 30
    dotnet run --project Messenger.Server -- reliable-sender 127.0.0.1
