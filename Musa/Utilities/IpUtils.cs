using System.Net;
using System;
using System.Text;

namespace Musa.Utilities;

public class IpUtils
{
    public static string? GetLIP()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return ip.ToString();
            }
        }

        return null;
    }

    public static string? GetNid() => GetPass(GetLIP());

    private static string? GetPass(string ia)
    {
        if (string.IsNullOrWhiteSpace(ia))
        {
            return null;
        }

        var hex = GetHex(ia);
        var p = new StringBuilder(100);

        foreach (var symbol in hex)
        {
            var value = (char)(Convert.ToInt32(symbol.ToString(), 16) + 107);
            p.Append(value);
        }

        return p.ToString();
    }

    private static string? GetHex(string ia)
    {
        var chs = ia.Split('\\', '.');
        var p = new StringBuilder(100);

        for (int index = 0; index < chs.Length; ++index)
        {
            var c = chs[index];

            if (!int.TryParse(c, out var parsed))
            {
                return null;
            }

            var hv = parsed.ToString("X2");

            p.Append(hv);
        }

        return p.ToString();
    }
}