//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace TcpTimeClient
//{
//    internal class FramingHelper
//    {
//    }
//}
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;


public static class FramingHelper
{
    public static async Task SendMessageAsync(NetworkStream stream, byte[] payload)
    {
        // Use network byte order (big endian) for length
        var lenBuf = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(payload.Length));
        await stream.WriteAsync(lenBuf, 0, lenBuf.Length);
        await stream.WriteAsync(payload, 0, payload.Length);
        await stream.FlushAsync();
    }


    public static async Task<byte[]> ReceiveMessageAsync(NetworkStream stream)
    {
        var lenBuf = new byte[4];
        await ReadExactAsync(stream, lenBuf, 0, 4);
        int len = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(lenBuf, 0));
        if (len <= 0) return Array.Empty<byte>();
        var payload = new byte[len];
        await ReadExactAsync(stream, payload, 0, len);
        return payload;
    }


    private static async Task ReadExactAsync(Stream stream, byte[] buffer, int offset, int count)
    {
        int read = 0;
        while (read < count)
        {
            int r = await stream.ReadAsync(buffer, offset + read, count - read);
            if (r == 0) throw new IOException("Remote socket closed unexpectedly");
            read += r;
        }
    }
}
