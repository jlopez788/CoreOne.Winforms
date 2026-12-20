using CoreOne.Winforms.Services;
using Microsoft.Extensions.Hosting;
using Moq;

namespace Tests.Services;

public class FormContainerHostServiceTests
{
    private class TestHostedService : IHostedService
    {
        public bool StartCalled { get; private set; }
        public bool StopCalled { get; private set; }
        public int StartCallCount { get; private set; }
        public int StopCallCount { get; private set; }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            StartCalled = true;
            StartCallCount++;
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            StopCalled = true;
            StopCallCount++;
            return Task.CompletedTask;
        }
    }

    [Test]
    public async Task Initialize_WithNoServices_CompletesSuccessfully()
    {
        await using var container = new FormContainerHostService([]);

        await container.Initialize();

        Assert.Pass("Initialize completed without throwing");
    }

    [Test]
    public async Task Initialize_WithMultipleServices_CallsAllStartAsync()
    {
        var service1 = new TestHostedService();
        var service2 = new TestHostedService();
        await using var container = new FormContainerHostService([service1, service2]);

        await container.Initialize();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(service1.StartCalled, Is.True);
            Assert.That(service2.StartCalled, Is.True);
            Assert.That(service1.StartCallCount, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task Stop_WithMultipleServices_CallsStopAsyncOnce()
    {
        var service1 = new TestHostedService();
        var service2 = new TestHostedService();
        await using var container = new FormContainerHostService([service1, service2]);

        await container.Stop();
        await container.Stop();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(service1.StopCalled, Is.True);
            Assert.That(service2.StopCalled, Is.True);
            Assert.That(service1.StopCallCount, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task DisposeAsync_StopsHostedServicesIfNotAlreadyStopped()
    {
        var mockService = new Mock<IHostedService>();
        mockService.Setup(s => s.StartAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        mockService.Setup(s => s.StopAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var container = new FormContainerHostService([mockService.Object]);
        await container.Initialize();
        await container.DisposeAsync();

        mockService.Verify(s => s.StartAsync(It.IsAny<CancellationToken>()), Times.Once);
        mockService.Verify(s => s.StopAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
