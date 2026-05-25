using System;
using System.Dynamic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Task5
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            var socket = new Socket(SocketType.Dgram, ProtocolType.Udp);
            while (true)
            {
                string message = Console.ReadLine();
                EndPoint endPoint = new IPEndPoint(IPAddress.Loopback, 5005);
                socket.SendTo(Encoding.ASCII.GetBytes(message), SocketFlags.None, endPoint);
                
                byte[] responseBuffer = new byte[1024];
                try
                {
                    socket.ReceiveFrom(responseBuffer, ref endPoint);
                }
                catch (SocketException ex)
                {
                    Console.WriteLine(ex.Message);
                    break;
                }

                string responseMessage = Encoding.ASCII.GetString(responseBuffer);
                Console.WriteLine(responseMessage);
            }
        }
    }
}