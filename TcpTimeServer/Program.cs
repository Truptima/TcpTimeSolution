// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Enter port to listen on (default 5000): ");
        string portInput = Console.ReadLine();
        if (!int.TryParse(portInput, out int port)) port = 5000;

        Console.Write("Enter the shared password (used for AES) (press enter to use 'password123'): ");
        string password = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(password)) password = "password123";

        Console.Write("Enter path to sets JSON file (default sets.json): ");
        string setsPath = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(setsPath)) setsPath = "sets.json";

        var sets = LoadSetsOrDefault(setsPath);

        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        Console.WriteLine($"✅ Listening on port {port}. Waiting for clients...");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            _ = Task.Run(() => HandleClientAsync(client, sets, password));
        }
    }

    static Dictionary<string, Dictionary<string, string>> LoadSetsOrDefault(string path)
    {
        if (File.Exists(path))
        {
            var json = File.ReadAllText(path);
            try
            {
                var dict = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(json);
                if (dict != null) return dict;
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Failed to parse sets.json: " + ex.Message);
            }
        }

        // Default fallback
        return new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["SetA"] = new() { ["One"] = "1", ["Two"] = "2" },
            ["SetB"] = new() { ["Three"] = "3", ["Four"] = "4" },
            ["SetC"] = new() { ["Five"] = "5", ["Six"] = "6" },
            ["SetD"] = new() { ["Seven"] = "7", ["Eight"] = "8" },
            ["SetE"] = new() { ["Nine"] = "9", ["Ten"] = "10" }
        };
    }
    static async Task HandleClientAsync(TcpClient tcpClient, Dictionary<string, Dictionary<string, string>> sets, string password)
    {
        var remote = tcpClient.Client.RemoteEndPoint?.ToString() ?? "?";
        Console.WriteLine($"📡 Client connected: {remote}");

        try
        {
            using var stream = tcpClient.GetStream();

            while (true) // ✅ keep connection alive
            {
                byte[] requestBytes;
                try
                {
                    requestBytes = await FramingHelper.ReceiveMessageAsync(stream);
                }
                catch
                {
                    break; // client closed connection
                }

                var request = CryptoHelper.Decrypt(requestBytes, password);
                Console.WriteLine($"[{remote}] Request (decrypted): {request}");

                if (request.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                // ✅ Use helper to process the request
                string response = ProcessRequest(request, sets);

                // ✅ Encrypt response
                var encrypted = CryptoHelper.Encrypt(response, password);
                await FramingHelper.SendMessageAsync(stream, encrypted);

                Console.WriteLine($"[{remote}] Sent (encrypted): {response}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Error: {ex.Message}");
        }
        finally
        {
            tcpClient.Close();
            Console.WriteLine($"❌ Client disconnected: {remote}");
        }
    }
    static string ProcessRequest(string request, Dictionary<string, Dictionary<string, string>> sets)
    {
        var parts = request.Split('-', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2)
        {
            string setName = parts[0];
            string keyName = parts[1];

            if (sets.ContainsKey(setName) && sets[setName].ContainsKey(keyName))
            {
                if (int.TryParse(sets[setName][keyName], out int repeatCount))
                {
                    return string.Join("\n", Enumerable.Range(0, repeatCount)
                        .Select(_ => DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")));
                }
                return "Invalid number format in set.";
            }
            return "Invalid set or key requested.";
        }
        return "Invalid request format. Use SetName-KeyName.";
    }




}

