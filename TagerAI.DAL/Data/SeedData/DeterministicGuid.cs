using System;
using System.Security.Cryptography;
using System.Text;

namespace TagerAI.DAL.Data.SeedData;

public static class DeterministicGuid
{
    public static Guid Create(string input)
    {
        using var md5 = MD5.Create();
        byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
        return new Guid(hash);
    }
}
