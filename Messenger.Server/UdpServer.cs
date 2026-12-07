using System.Net.Sockets;
using System.Text;

namespace Messenger.Server
{
    public static class UdpServer
    {
        public static async Task RunAsync(string serverName)
        {
            using UdpClient udp = new UdpClient(Program.MessengerUdpPort);
            Console.WriteLine("UDP-сервер мессенджера слушает порт " + Program.MessengerUdpPort);

            _ = PresenceServer.CheckLoopAsync();

            while (true)
            {
                UdpReceiveResult r;
                try
                {
                    r = await udp.ReceiveAsync();
                }
                catch (SocketException)
                {
                    continue;
                }

                string text = Encoding.UTF8.GetString(r.Buffer);

                if (text == "DISCOVER")
                {
                    byte[] answer = Encoding.UTF8.GetBytes("HERE|" + serverName + "|" + Program.Port);
                    await udp.SendAsync(answer, answer.Length, r.RemoteEndPoint);
                }
                else
                {
                    PresenceServer.HandleMessage(text);
                }
            }
        }
    }
}
