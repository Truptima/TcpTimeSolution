// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
using System.Net.Sockets;
using System.Threading.Tasks;

//class Program
//{
//    static async Task Main()
//    {
//        Console.Write("Enter server IP (default 127.0.0.1): ");
//        string serverIp = Console.ReadLine();
//        if (string.IsNullOrWhiteSpace(serverIp)) serverIp = "127.0.0.1";

//        Console.Write("Enter port (default 5000): ");
//        string portInput = Console.ReadLine();
//        if (!int.TryParse(portInput, out int port)) port = 5000;

//        Console.Write("Enter shared password (default password123): ");
//        string password = Console.ReadLine();
//        if (string.IsNullOrWhiteSpace(password)) password = "password123";

//        using var client = new TcpClient();
//        await client.ConnectAsync(serverIp, port);
//        Console.WriteLine($"✅ Connected to {serverIp}:{port}");

//        using var stream = client.GetStream();

//        while (true)
//        {
//            Console.Write("Enter request (e.g., SetA-Two) or type 'exit' to quit: ");
//            string request = Console.ReadLine();
//            if (string.IsNullOrWhiteSpace(request)) continue;
//            if (request.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;

//            try
//            {
//                // Encrypt and send request
//                var encrypted = CryptoHelper.Encrypt(request, password);
//                await FramingHelper.SendMessageAsync(stream, encrypted);

//                // Keep reading until server closes connection for this request
//                while (true)
//                {
//                    try
//                    {
//                        var responseBytes = await FramingHelper.ReceiveMessageAsync(stream);
//                        var response = CryptoHelper.Decrypt(responseBytes, password);
//                        Console.WriteLine($"Decrypted response: {response}");
//                    }
//                    catch
//                    {
//                        Console.WriteLine("Server finished sending responses.");
//                        break; // go back and ask for next request
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"⚠️ Error: {ex.Message}");
//                break;
//            }
//        }

//        Console.WriteLine("❌ Disconnected from server.");
//    }
//}
using System;
using System.Net.Sockets;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Enter server IP (default 127.0.0.1): ");
        string serverIp = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(serverIp)) serverIp = "127.0.0.1";

        Console.Write("Enter port (default 5000): ");
        string portInput = Console.ReadLine();
        if (!int.TryParse(portInput, out int port)) port = 5000;

        Console.Write("Enter shared password (default password123): ");
        string password = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(password)) password = "password123";

        using var client = new TcpClient();
        await client.ConnectAsync(serverIp, port);
        using var stream = client.GetStream();

        Console.WriteLine($"✔ Connected to {serverIp}:{port}");

        while (true) // 🔹 loop for multiple requests
        {
            Console.Write("Enter request (e.g., SetA-Two) or type 'exit' to quit: ");
            string request = Console.ReadLine() ?? "";

            // Send encrypted request
            var encryptedRequest = CryptoHelper.Encrypt(request, password);
            await FramingHelper.SendMessageAsync(stream, encryptedRequest);

            if (request.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            // Receive encrypted response
            var encryptedResponse = await FramingHelper.ReceiveMessageAsync(stream);
            var response = CryptoHelper.Decrypt(encryptedResponse, password);

            Console.WriteLine($"Decrypted response:\n{response}");
        }

        Console.WriteLine("❌ Disconnected from server.");
    }
}
