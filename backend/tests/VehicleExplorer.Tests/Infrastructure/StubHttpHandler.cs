using System.Net;
using System.Text;

namespace VehicleExplorer.Tests.Infrastructure;

/// <summary>Answers HTTP requests without a network, so the real NHTSA adapter can be tested.</summary>
public sealed class StubHttpHandler(Func<HttpResponseMessage> answer) : HttpMessageHandler
{
    public Uri? RequestedUri { get; private set; }

    public static StubHttpHandler Returning(string body, HttpStatusCode status = HttpStatusCode.OK, string type = "application/json") =>
        new(() => new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, type) });

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestedUri = request.RequestUri;
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(answer());
    }
}