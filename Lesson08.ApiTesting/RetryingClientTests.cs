using System.Net;
using NUnit.Framework;

namespace SeleniumCSharp.Lesson08.ApiTesting;

/// <summary>
/// Lesson 8.2: test a client's behaviour when the service misbehaves. A fake HttpMessageHandler
/// answers instead of the network, so a test can return 503 twice, then 200, on purpose.
/// </summary>
[TestFixture]
[Category("Unit")]
public class RetryingClientTests
{
    /// <summary>Answers with the given status codes in order, and counts the calls.</summary>
    private sealed class ScriptedHandler(params HttpStatusCode[] answers) : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpStatusCode status = answers[Math.Min(Calls, answers.Length - 1)];
            Calls++;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(status.ToString()) });
        }
    }

    /// <summary>A DelegatingHandler adds behaviour around every request: here, retries on 503.</summary>
    private sealed class RetryOn503(int attempts) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
            for (int attempt = 1; attempt < attempts && response.StatusCode == HttpStatusCode.ServiceUnavailable; attempt++)
            {
                response.Dispose();
                response = await base.SendAsync(request, cancellationToken);
            }
            return response;
        }
    }

    [Test]
    public async Task RetriesUntilTheServiceAnswers()
    {
        var service = new ScriptedHandler(HttpStatusCode.ServiceUnavailable, HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);
        using var client = new HttpClient(new RetryOn503(3) { InnerHandler = service }) { BaseAddress = new Uri("http://practice.test") };

        HttpResponseMessage response = await client.GetAsync("/api/health");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(service.Calls, Is.EqualTo(3));
        }
    }

    [Test]
    public async Task GivesUpAfterTheLastAttempt()
    {
        var service = new ScriptedHandler(HttpStatusCode.ServiceUnavailable);
        using var client = new HttpClient(new RetryOn503(2) { InnerHandler = service }) { BaseAddress = new Uri("http://practice.test") };

        HttpResponseMessage response = await client.GetAsync("/api/health");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.ServiceUnavailable));
            Assert.That(service.Calls, Is.EqualTo(2));
        }
    }

    [Test]
    public async Task ATimeoutIsATaskCanceledException()
    {
        var slow = new SlowHandler();
        using var client = new HttpClient(slow) { BaseAddress = new Uri("http://practice.test"), Timeout = TimeSpan.FromMilliseconds(100) };

        await Assert.ThrowsAsync<TaskCanceledException>(() => client.GetAsync("/api/slow"));
    }

    private sealed class SlowHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
