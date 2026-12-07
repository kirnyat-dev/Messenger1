using System.Text;

namespace Messenger.Server
{
    public class Program
    {
        public const int Port = 5000;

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
            else
            {
                PrintHelp();
            }
        }

        private static void PrintHelp()
        {
            Console.WriteLine("Режимы:");
            Console.WriteLine("  server                      - эхо-сервер");
            Console.WriteLine("  client <host>               - эхо-клиент");
            Console.WriteLine("  chat-server                 - сервер чата");
            Console.WriteLine("  chat-client <host> <имя>    - клиент чата");
        }
    }
}
