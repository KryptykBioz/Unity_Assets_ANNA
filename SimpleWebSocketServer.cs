using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Collections.Generic;

public class SimpleWebSocketServer
{
    private TcpListener listener;
    private bool running = false;
    private List<Client> clients = new List<Client>();

    public event Action<string, Client> OnMessage;

    public SimpleWebSocketServer(int port)
    {
        listener = new TcpListener(IPAddress.Any, port);
    }

    public void Start()
    {
        running = true;
        listener.Start();
        Task.Run(AcceptClients);
    }

    public void Stop()
    {
        running = false;
        listener?.Stop();
        lock (clients)
        {
            foreach (var client in clients)
                client.Close();
            clients.Clear();
        }
    }

    private async Task AcceptClients()
    {
        while (running)
        {
            try
            {
                var tcpClient = await listener.AcceptTcpClientAsync();
                var client = new Client(tcpClient);
                lock (clients)
                    clients.Add(client);
                _ = HandleClient(client);
            }
            catch { }
        }
    }

    private async Task<string> HandleClient(Client client)
    {
        try
        {
            var stream = client.TcpClient.GetStream();
            var buffer = new byte[4096];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            if (request.Contains("Upgrade: websocket"))
            {
                string key = ExtractWebSocketKey(request);
                string acceptKey = ComputeWebSocketAcceptKey(key);
                string response =
                    "HTTP/1.1 101 Switching Protocols\r\n" +
                    "Upgrade: websocket\r\n" +
                    "Connection: Upgrade\r\n" +
                    $"Sec-WebSocket-Accept: {acceptKey}\r\n\r\n";
                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                while (running && client.TcpClient.Connected)
                {
                    string message = await client.ReceiveMessage();
                    if (message == null) break;
                    // Fire handler on a separate task so the receive loop
                    // never blocks waiting for QueueOnMainThread dispatch
                    _ = Task.Run(() => OnMessage?.Invoke(message, client));
                }
            }
        }
        catch { }
        finally
        {
            lock (clients)
                clients.Remove(client);
            client.Close();
        }
        return null;
    }

    private string ExtractWebSocketKey(string request)
    {
        var match = Regex.Match(request, @"Sec-WebSocket-Key: (.*)");
        return match.Success ? match.Groups[1].Value.Trim() : "";
    }

    private string ComputeWebSocketAcceptKey(string key)
    {
        string combined = key + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
        byte[] hash = SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(combined));
        return Convert.ToBase64String(hash);
    }

    public class Client
    {
        public TcpClient TcpClient { get; }
        private NetworkStream stream;

        public Client(TcpClient tcpClient)
        {
            TcpClient = tcpClient;
            stream = tcpClient.GetStream();
        }

        public async Task<string> ReceiveMessage()
        {
            try
            {
                byte[] header = new byte[2];
                await ReadExactAsync(header, 2);
                int opcode = header[0] & 0x0F;
                bool masked = (header[1] & 0x80) != 0;
                int payloadLen = header[1] & 0x7F;
                if (opcode == 0x8) return null;
                if (payloadLen == 126)
                {
                    byte[] lenBytes = new byte[2];
                    await ReadExactAsync(lenBytes, 2);
                    payloadLen = (lenBytes[0] << 8) | lenBytes[1];
                }
                else if (payloadLen == 127)
                {
                    byte[] lenBytes = new byte[8];
                    await ReadExactAsync(lenBytes, 8);
                    payloadLen = 0;
                    for (int i = 0; i < 8; i++)
                        payloadLen = (payloadLen << 8) | lenBytes[i];
                }
                byte[] mask = new byte[4];
                if (masked)
                    await ReadExactAsync(mask, 4);
                byte[] payload = new byte[payloadLen];
                await ReadExactAsync(payload, payloadLen);
                if (masked)
                    for (int i = 0; i < payloadLen; i++)
                        payload[i] ^= mask[i % 4];
                return Encoding.UTF8.GetString(payload);
            }
            catch { return null; }
        }

        private async Task ReadExactAsync(byte[] buffer, int count)
        {
            int offset = 0;
            while (offset < count)
            {
                int read = await stream.ReadAsync(buffer, offset, count - offset);
                if (read == 0) throw new System.IO.EndOfStreamException();
                offset += read;
            }
        }

        public void Send(string message)
        {
            try
            {
                byte[] messageBytes = Encoding.UTF8.GetBytes(message);
                byte[] frame;
                if (messageBytes.Length < 126)
                {
                    frame = new byte[2 + messageBytes.Length];
                    frame[0] = 0x81;
                    frame[1] = (byte)messageBytes.Length;
                    Array.Copy(messageBytes, 0, frame, 2, messageBytes.Length);
                }
                else if (messageBytes.Length < 65536)
                {
                    frame = new byte[4 + messageBytes.Length];
                    frame[0] = 0x81;
                    frame[1] = 126;
                    frame[2] = (byte)(messageBytes.Length >> 8);
                    frame[3] = (byte)(messageBytes.Length & 0xFF);
                    Array.Copy(messageBytes, 0, frame, 4, messageBytes.Length);
                }
                else
                {
                    frame = new byte[10 + messageBytes.Length];
                    frame[0] = 0x81;
                    frame[1] = 127;
                    for (int i = 0; i < 8; i++)
                        frame[2 + i] = (byte)((messageBytes.Length >> (8 * (7 - i))) & 0xFF);
                    Array.Copy(messageBytes, 0, frame, 10, messageBytes.Length);
                }
                stream.Write(frame, 0, frame.Length);
            }
            catch { }
        }

        public void Close()
        {
            try { TcpClient?.Close(); }
            catch { }
        }
    }
}