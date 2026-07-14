using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Settings;

namespace TagerAI.BLL.Services.Channels;

public sealed class AesGcmChannelTokenProtector : IChannelTokenProtector
{
    private const string Prefix = "v1.";
    private readonly byte[] _key;

    public AesGcmChannelTokenProtector(IOptions<InstagramSettings> options)
    {
        try
        {
            _key = Convert.FromBase64String(options.Value.TokenEncryptionKey);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("Instagram:TokenEncryptionKey must be a Base64-encoded 32-byte key.", exception);
        }

        if (_key.Length != 32)
        {
            throw new InvalidOperationException("Instagram:TokenEncryptionKey must decode to exactly 32 bytes.");
        }
    }

    public string Protect(string plaintext)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plaintext);
        var nonce = RandomNumberGenerator.GetBytes(12);
        var tag = new byte[16];
        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        var ciphertext = new byte[plaintextBytes.Length];

        using var aes = new AesGcm(_key, tag.Length);
        aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);

        var payload = new byte[nonce.Length + tag.Length + ciphertext.Length];
        Buffer.BlockCopy(nonce, 0, payload, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, payload, nonce.Length, tag.Length);
        Buffer.BlockCopy(ciphertext, 0, payload, nonce.Length + tag.Length, ciphertext.Length);
        return Prefix + Convert.ToBase64String(payload);
    }

    public string Unprotect(string protectedValue)
    {
        if (!IsProtected(protectedValue))
        {
            throw new CryptographicException("The channel token is not protected with the current token format.");
        }

        var payload = Convert.FromBase64String(protectedValue[Prefix.Length..]);
        if (payload.Length < 29) throw new CryptographicException("The protected channel token is malformed.");

        var nonce = payload.AsSpan(0, 12);
        var tag = payload.AsSpan(12, 16);
        var ciphertext = payload.AsSpan(28);
        var plaintext = new byte[ciphertext.Length];
        using var aes = new AesGcm(_key, tag.Length);
        aes.Decrypt(nonce, ciphertext, tag, plaintext);
        return Encoding.UTF8.GetString(plaintext);
    }

    public bool IsProtected(string value) => value.StartsWith(Prefix, StringComparison.Ordinal);
}
