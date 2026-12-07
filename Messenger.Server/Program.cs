using System.Text;

namespace Messenger.Server
{
    public class Program
    {
        public const int Port = 5000;
        public const int UdpPort = 5001;
        public const int MessengerUdpPort = 5082;

        public static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            if (args.Length == 0)
            {
                PrintHelp();
                return;
            }

            string mode = args[0];

            if (mode == "server")
            {
                await EchoServer.RunAsync();
            }
            else if (mode == "client" && args.Length >= 2)
            {
                await EchoClient.RunAsync(args[1]);
            }
            else if (mode == "chat-server")
            {
                await ChatServer.RunAsync();
            }
            else if (mode == "chat-client" && args.Length >= 3)
            {
                await ChatClient.RunAsync(args[1], args[2]);
            }
            else if (mode == "discover-server" && args.Length >= 2)
            {
                await DiscoveryServer.RunAsync(args[1], UdpPort, Port);
            }
            else if (mode == "discover-client")
            {
                await DiscoveryClient.RunAsync(UdpPort);
            }
            else if (mode == "presence-server")
            {
                await PresenceServer.RunAsync();
            }
            else if (mode == "presence-client" && args.Length >= 3)
            {
                await PresenceClient.RunAsync(args[1], args[2], UdpPort);
            }
            else if (mode == "messenger-server" && args.Length >= 2)
            {
                await Task.WhenAll(ChatServer.RunAsync(), UdpServer.RunAsync(args[1]));
            }
            else if (mode == "chat-auto" && args.Length >= 2)
            {
                await AutoChatClient.RunAsync(args[1]);
            }
            else if (mode == "flood-receiver")
            {
                int bufferSize = 0;
                if (args.Length >= 2)
                {
                    bufferSize = int.Parse(args[1]);
                }
                await Flood.ReceiverAsync(bufferSize);
            }
            else if (mode == "flood-sender" && args.Length >= 3)
            {
                bool useDelay = args.Length >= 4 && args[3] == "delay";
                await Flood.SenderAsync(args[1], int.Parse(args[2]), useDelay);
            }
            else if (mode == "reliable-receiver")
            {
                int lossPercent = 0;
                if (args.Length >= 2)
                {
                    lossPercent = int.Parse(args[1]);
                }
                await Reliable.ReceiverAsync(lossPercent);
            }
            else if (mode == "reliable-sender" && args.Length >= 2)
            {
                await Reliable.SenderAsync(args[1]);
            }
            else
            {
                PrintHelp();
            }
        }

        private static void PrintHelp()
        {
            Console.WriteLine("Занятие 1:");
            Console.WriteLine("  server | client <host> | chat-server | chat-client <host> <имя>");
            Console.WriteLine("Занятие 2:");
            Console.WriteLine("  discover-server <имя>              - отвечает на DISCOVER (UDP 5001)");
            Console.WriteLine("  discover-client                    - ищет серверы");
            Console.WriteLine("  presence-server                    - кто онлайн (UDP 5001)");
            Console.WriteLine("  presence-client <host> <имя>       - heartbeat, Enter - выход");
            Console.WriteLine("  messenger-server <имя>             - TCP-чат 5000 + UDP 5082 вместе");
            Console.WriteLine("  chat-auto <имя>                    - найти сервер по UDP и войти в чат");
            Console.WriteLine("  flood-receiver [размер_буфера]");
            Console.WriteLine("  flood-sender <host> <кол-во> [delay]");
            Console.WriteLine("  reliable-receiver [процент_потерь]");
            Console.WriteLine("  reliable-sender <host>");
        }
    }
}
