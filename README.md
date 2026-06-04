# Threaded Client Server Demo

This is a simple C# console example where:

- The server waits for clients.
- Each client is handled in a separate thread.
- The client sends a message.
- The server sends a response back.

## How to run

Open one terminal for the server:

```powershell
dotnet run --project SimpleServer
```

Open a second terminal for Client 1:

```powershell
dotnet run --project SimpleClient
```

Open a third terminal for Client 2:

```powershell
dotnet run --project SimpleClient
```

Now both clients are connected at the same time. Type messages in both client windows.

The server will show which client sent each message and which server thread is handling that client.

## How it works

The server uses `TcpListener` to listen on port `5000`.

When a client connects, the server accepts it with:

```csharp
TcpClient client = server.AcceptTcpClient();
```

Then the server creates a new thread:

```csharp
Thread clientThread = new Thread(HandleClient);
clientThread.Start(client);
```

That means every client gets its own execution path. One client can send messages without blocking the others.

The client uses `TcpClient` to connect to the server, sends one line of text, and waits for one line of response.

## Presentation idea

1. Start the server.
2. Start Client 1 in a second terminal.
3. Start Client 2 in a third terminal.
4. Give the clients different names.
5. Send messages from both clients.
6. Show that the server prints the client number, client name, and thread ID.

This demonstrates a basic multithreaded server.

## Best demo for class

1. Run the server:

```powershell
dotnet run --project SimpleServer
```

2. In another terminal, run Client 1:

```powershell
dotnet run --project SimpleClient
```

3. In another terminal, run Client 2:

```powershell
dotnet run --project SimpleClient
```

The server will print both clients being handled by different threads.
