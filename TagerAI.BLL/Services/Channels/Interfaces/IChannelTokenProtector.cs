namespace TagerAI.BLL.Services.Channels.Interfaces;

public interface IChannelTokenProtector
{
    string Protect(string plaintext);
    string Unprotect(string protectedValue);
    bool IsProtected(string value);
}
