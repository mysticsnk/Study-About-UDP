using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Task4
{
    class SimpleUdpServer
    {
        static void Main()
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            socket.Bind(new IPEndPoint(IPAddress.Any, 5005));

            while (true)
            {
                byte[] buffer = new byte[1024];
                EndPoint sender = new IPEndPoint(IPAddress.Any, 0);
                int byteCount = socket.ReceiveFrom(buffer, ref sender);
                string message = Encoding.ASCII.GetString(buffer, 0, byteCount);
                Console.WriteLine(message);

                string responseMessage = $"Echo: {message}";
                socket.SendTo(Encoding.ASCII.GetBytes(responseMessage), SocketFlags.None, sender);
            }
        }
    }
}