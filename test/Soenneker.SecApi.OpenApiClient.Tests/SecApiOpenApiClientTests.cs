using System;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.SecApi.OpenApiClient.Tests;

public sealed class SecApiOpenApiClientTests
{
    [Test]
    public async Task GeneratedRoutesPreserveServersAndFileNames()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new SecApiOpenApiClient(adapter);

        await Assert.That(client.Datasets["reports"].ToGetRequestInformation().URI.AbsoluteUri)
            .IsEqualTo("https://api.sec-api.io/datasets/reports.json");
        await Assert.That(client.Datasets["reports"]["2026/2026-01.zip"].ToGetRequestInformation().URI.AbsoluteUri)
            .IsEqualTo("https://api.sec-api.io/datasets/reports/2026/2026-01.zip");
        await Assert.That(client["123"]["456"]["report.htm"].ToGetRequestInformation().URI.AbsoluteUri)
            .IsEqualTo("https://edgar-mirror.sec-api.io/123/456/report.htm");
    }
}
