using System.Net.Sockets;
using System.Text;

int port = Convert.ToInt32(args[0]);

UdpClient server = new UdpClient(port);

while (true)
{
    var receiveResult = await server.ReceiveAsync();
    string message = Encoding.ASCII.GetString(receiveResult.Buffer);
    Console.WriteLine(message);

    string response = $"Echo: {message}";
    byte[] responseBytes = Encoding.ASCII.GetBytes(response);

    await server.SendAsync(responseBytes, responseBytes.Length, receiveResult.RemoteEndPoint);
}