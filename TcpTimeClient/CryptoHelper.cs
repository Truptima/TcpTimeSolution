//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace TcpTimeClient
//{
//    internal class CryptoHelper
//    {
//    }
//}
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;


public static class CryptoHelper
{
    // NOTE: For demo only. In real apps use per-user salt and never commit secrets.
    private static readonly byte[] Salt = Encoding.UTF8.GetBytes("MyFixedSaltValue123");
    private const int Iterations = 100_000;


    // Encrypts plainText and returns (IV + ciphertext)
    public static byte[] Encrypt(string plainText, string password)
    {
        using var aes = Aes.Create();
        using var pdb = new Rfc2898DeriveBytes(password, Salt, Iterations);
        aes.Key = pdb.GetBytes(32); // AES-256
        aes.GenerateIV();


        using var ms = new MemoryStream();
        // write IV first (16 bytes)
        ms.Write(aes.IV, 0, aes.IV.Length);


        using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
        using (var sw = new StreamWriter(cs, Encoding.UTF8))
        {
            sw.Write(plainText);
        }


        return ms.ToArray();
    }


    // Decrypt expects (IV + ciphertext)
    public static string Decrypt(byte[] cipherWithIv, string password)
    {
        using var aes = Aes.Create();
        using var pdb = new Rfc2898DeriveBytes(password, Salt, Iterations);
        aes.Key = pdb.GetBytes(32);


        // Extract IV
        var iv = new byte[16];
        Array.Copy(cipherWithIv, 0, iv, 0, iv.Length);
        aes.IV = iv;


        using var ms = new MemoryStream(cipherWithIv, iv.Length, cipherWithIv.Length - iv.Length);
        using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using var sr = new StreamReader(cs, Encoding.UTF8);
        return sr.ReadToEnd();
    }
}
