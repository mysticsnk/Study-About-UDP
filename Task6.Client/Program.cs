using System.Net;
using System.Net.Sockets;
using System.Text;

UdpClient client = new UdpClient();
Console.WriteLine("Enter which server ports you want to send messages to: ");
int[] ports = Console.ReadLine().Split().Select(port => Convert.ToInt32(port)).ToArray();
IPEndPoint[] endPoints = ports.Select(port => new IPEndPoint(IPAddress.Loopback, port)).ToArray();

while (true)
{
    string message = Console.ReadLine();
    byte[] messageBytes = Encoding.ASCII.GetBytes(message);
    foreach (var endPoint in endPoints)
    {
        await client.SendAsync(messageBytes, messageBytes.Length, endPoint);
        var response = await client.ReceiveAsync();
        string responseMessage = Encoding.ASCII.GetString(response.Buffer);
        Console.WriteLine($"{responseMessage} received from server:{endPoint.Port}");
    }
}