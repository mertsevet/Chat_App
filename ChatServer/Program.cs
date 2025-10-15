using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Collections.Concurrent;

namespace ChatServer;

internal sealed class Program
{
    private static async Task Main(string[] args)
    {
        int port = ParsePort(args, 5000);
        var server = new TcpChatServer(IPAddress.Any, port);
        Console.Title = $"ChatServer : {port}";
        Console.WriteLine($"[INFO] Starting server on port {port}...");
        Console.WriteLine("[INFO] Press Ctrl+C to stop.");
        await server.RunAsync();
    }

    private static int ParsePort(string[] args, int defaultPort)
    {
        if (args.Length > 0 && int.TryParse(args[0], out var port) && port > 0 && port < 65536)
        {
            return port;
        }
        return defaultPort;
    }
}

internal sealed class TcpChatServer
{
    private readonly TcpListener _listener;
    private readonly ConcurrentDictionary<Guid, ClientConnection> _clients = new();
    private int _guestCounter = 1;

    public TcpChatServer(IPAddress ipAddress, int port)
    {
        _listener = new TcpListener(ipAddress, port);
    }

    public async Task RunAsync()
    {
        try
        {
            try { _listener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true); } catch { }
            try { _listener.Server.ExclusiveAddressUse = false; } catch { }
            _listener.Start();
        }
        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse)
        {
            Console.WriteLine("[ERROR] Port kullanımda. Farklı bir port deneyin veya portu kullanan işlemi kapatın.");
            Console.WriteLine("[HINT] PowerShell: netstat -ano | findstr :<port>  ve  taskkill /PID <pid> /F");
            return;
        }
        Console.WriteLine("[READY] Server is listening for connections...");

        while (true)
        {
            TcpClient tcpClient;
            try
            {
                tcpClient = await _listener.AcceptTcpClientAsync();
            }
            catch (ObjectDisposedException)
            {
                break;
            }

            _ = HandleClientAsync(tcpClient);
        }
    }

    private async Task HandleClientAsync(TcpClient tcpClient)
    {
        var id = Guid.NewGuid();
        var stream = tcpClient.GetStream();
        var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true, NewLine = "\n" };
        var reader = new StreamReader(stream, Encoding.UTF8);
        var connection = new ClientConnection(id, tcpClient, reader, writer);

        try
        {
            _clients[id] = connection;

            // Expect optional nickname as first line: NICK <name>
            connection.Nickname = await ReceiveInitialNicknameAsync(reader) ?? GenerateGuestName();

            await SendAsync(writer, $":server:WELCOME {connection.Nickname}");
            await BroadcastAsync($":server:JOIN {connection.Nickname}", exceptId: id);
            await SendUserListAsync(connection);

            Console.WriteLine($"[JOIN] {connection.Nickname} connected. Total: {_clients.Count}");

            while (true)
            {
                var line = await reader.ReadLineAsync();
                if (line == null)
                {
                    break;
                }

                line = line.Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                if (line.StartsWith("/nick ", StringComparison.OrdinalIgnoreCase))
                {
                    var requested = line[6..].Trim();
                    if (string.IsNullOrWhiteSpace(requested))
                    {
                        await SendAsync(writer, ":server:ERROR Nickname cannot be empty");
                        continue;
                    }
                    var old = connection.Nickname;
                    connection.Nickname = requested;
                    await BroadcastAsync($":server:NICK {old} -> {connection.Nickname}");
                    await BroadcastUserListAsync();
                    continue;
                }

                var timestamp = DateTime.Now.ToString("HH:mm");
                await BroadcastAsync($"[{timestamp}] {connection.Nickname}: {line}");
            }
        }
        catch (IOException)
        {
            // client disconnected abruptly
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            if (_clients.TryRemove(id, out var removed))
            {
                removed.Dispose();
                Console.WriteLine($"[LEAVE] {removed.Nickname} disconnected. Total: {_clients.Count}");
                _ = BroadcastAsync($":server:LEAVE {removed.Nickname}");
                _ = BroadcastUserListAsync();
            }
        }
    }

    private async Task<string?> ReceiveInitialNicknameAsync(StreamReader reader)
    {
        // Wait briefly for an initial line; if not present, treat as guest
        var task = reader.ReadLineAsync();
        var timeout = Task.Delay(TimeSpan.FromSeconds(5));
        var completed = await Task.WhenAny(task, timeout);
        if (completed == task)
        {
            var first = await task;
            if (first != null && first.StartsWith("NICK ", StringComparison.OrdinalIgnoreCase))
            {
                var nick = first[5..].Trim();
                return string.IsNullOrWhiteSpace(nick) ? null : nick;
            }
        }
        return null;
    }

    private string GenerateGuestName()
    {
        var num = Interlocked.Increment(ref _guestCounter);
        return $"Guest{num}";
    }

    private async Task BroadcastAsync(string message, Guid? exceptId = null)
    {
        foreach (var kvp in _clients)
        {
            if (exceptId.HasValue && kvp.Key == exceptId.Value) continue;
            try
            {
                await SendAsync(kvp.Value.Writer, message);
            }
            catch
            {
                // ignore send errors; cleanup occurs on read loop end
            }
        }
    }

    private async Task SendUserListAsync(ClientConnection connection)
    {
        var users = string.Join(',', _clients.Values.Select(c => c.Nickname));
        await SendAsync(connection.Writer, $":server:USERS {users}");
    }

    private Task BroadcastUserListAsync()
    {
        var users = string.Join(',', _clients.Values.Select(c => c.Nickname));
        return BroadcastAsync($":server:USERS {users}");
    }

    private static Task SendAsync(StreamWriter writer, string message)
    {
        return writer.WriteLineAsync(message);
    }
}

internal sealed class ClientConnection : IDisposable
{
    public Guid Id { get; }
    public TcpClient TcpClient { get; }
    public StreamReader Reader { get; }
    public StreamWriter Writer { get; }
    public string Nickname { get; set; }

    public ClientConnection(Guid id, TcpClient tcpClient, StreamReader reader, StreamWriter writer)
    {
        Id = id;
        TcpClient = tcpClient;
        Reader = reader;
        Writer = writer;
        Nickname = "";
    }

    public void Dispose()
    {
        try { Reader.Dispose(); } catch { }
        try { Writer.Dispose(); } catch { }
        try { TcpClient.Close(); } catch { }
    }
}
