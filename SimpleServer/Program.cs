using System.Net;
using System.Net.Sockets;

const int port = 5000;
int nextClientId = 1;

TcpListener server = new TcpListener(IPAddress.Any, port);
server.Start();

Console.WriteLine("Server started.");
Console.WriteLine($"Listening on port {port}...");
Console.WriteLine("Press Ctrl + C to stop the server.");

while (true)
{
    TcpClient client = server.AcceptTcpClient();
    int clientId = nextClientId++;

    Thread clientThread = new Thread(HandleClient);
    clientThread.Start(new ClientInfo(client, clientId));
}

static void HandleClient(object? obj)
{
    ClientInfo clientInfo = (ClientInfo)obj!;
    TcpClient client = clientInfo.Client;
    int clientId = clientInfo.Id;
    string clientAddress = client.Client.RemoteEndPoint?.ToString() ?? "Unknown client";
    int threadId = Environment.CurrentManagedThreadId;

    Console.WriteLine($"Client {clientId} connected from {clientAddress}");
    Console.WriteLine($"Client {clientId} is handled by thread {threadId}");

    try
    {
        using NetworkStream stream = client.GetStream();
        using StreamReader reader = new StreamReader(stream);
        using StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

        string? clientName = reader.ReadLine();
        clientName = string.IsNullOrWhiteSpace(clientName) ? $"Client {clientId}" : clientName;

        writer.WriteLine($"Welcome {clientName}. You are Client {clientId}.");

        while (true)
        {
            string? message = reader.ReadLine();

            if (message == null)
            {
                break;
            }

            Console.WriteLine($"Message from Client {clientId} ({clientName}) on thread {threadId}: {message}");

            string response = $"Server received your message, {clientName}: {message}";
            writer.WriteLine(response);
        }
    }
    catch (IOException)
    {
        Console.WriteLine($"Connection lost with Client {clientId}");
    }
    finally
    {
        client.Close();
        Console.WriteLine($"Client {clientId} disconnected");
    }
}

class ClientInfo
{
    public TcpClient Client { get; }
    public int Id { get; }

    public ClientInfo(TcpClient client, int id)
    {
        Client = client;
        Id = id;
    }
}
