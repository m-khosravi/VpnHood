using System.Net;

namespace VpnHood.Core.Client;

public record VpnEndPoint(
    IPEndPoint TcpEndPoint,
    string HostName,
    string? SniHostName,
    byte[]? CertificateHash,
    string? PathBase);