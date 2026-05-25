using System.Net;
using System.Net.Sockets;
using System.Text;

UdpClient client = new UdpClient();
client.EnableBroadcast = true;

while (true)
{
    string message = Console.ReadLine();
    byte[] bytes = Encoding.ASCII.GetBytes(message);

    IPEndPoint endPoint = new IPEndPoint(IPAddress.Broadcast, 5005);
    
    await client.SendAsync(bytes, bytes.Length, endPoint);
}