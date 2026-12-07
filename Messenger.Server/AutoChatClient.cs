using System.Net;
using System.Net.Sockets;

namespace Messenger.Server
{
    public static class AutoChatClient
    {
        public static async Task RunAsync(string name)
        {
            Console.WriteLine("Ищу серверы мессенджера...");
            List<ServerInfo> servers = await DiscoveryClient.FindServersAsync(Program.MessengerUdpPort);

            if (servers.Count == 0)
            {
                Console.WriteLine("Серверы не найдены");
                return;
            }

            for (int i = 0; i < servers.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + servers[i].Name + " — " + servers[i].Address + ", TCP-порт " + servers[i].TcpPort);
            }

            int choice = 0;
            while (choice < 1 || choice > servers.Count)
            {
                Console.Write("Выберите номер: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out choice) == false)
                {
                    choice = 0;
                }
            }

            ServerInfo server = servers[choice - 1];

            using UdpClient udp = new UdpClient();
            udp.Connect(new IPEndPoint(server.Address, Program.MessengerUdpPort));
            CancellationTokenSource cts = new CancellationTokenSource();
            Task beating = PresenceClient.HeartbeatLoopAsync(udp, name, cts.Token);

            await ChatClient.RunAsync(server.Address.ToString(), name, server.TcpPort);

            cts.Cancel();
            await beating;
            await PresenceClient.SendAsync(udp, "BYE|" + name);
        }
    }
}
