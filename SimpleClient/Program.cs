using System.Net.Sockets;

const string serverIp = "127.0.0.1";
const int port = 5000;

Console.WriteLine("Client started.");
Console.Write("Enter your name: ");
string? clientName = Console.ReadLine();

Console.WriteLine("Type a message and press Enter.");
Console.WriteLine("Type 'exit' to close the client.");

using TcpClient client = new TcpClient(serverIp, port);
using NetworkStream stream = client.GetStream();
using StreamReader reader = new StreamReader(stream);
using StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

writer.WriteLine(clientName);
Console.WriteLine(reader.ReadLine());

while (true)
{
    Console.Write("Message: ");
    string? message = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(message))
    {
        continue;
    }

    if (message.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    writer.WriteLine(message);

    string? response = reader.ReadLine();
    Console.WriteLine(response);
}

Console.WriteLine("Client closed.");
