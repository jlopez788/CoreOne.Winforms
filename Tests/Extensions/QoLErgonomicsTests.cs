using CoreOne;
using CoreOne.Winforms;
using CoreOne.Winforms.Extensions;
using CoreOne.Winforms.Forms;
using CoreOne.Winforms.Models;
using CoreOne.Winforms.Transitions;
using CoreOne.Winforms.Transitions.Animations;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;

namespace Tests.Extensions;

public class QoLErgonomicsTests
{
    public class SampleDropdownProvider : IDropdownSourceProviderSync
    {
        public void Dispose() { }
        public void Initialize(IWatchHandler handler) { }
        public IEnumerable<DropdownItem> GetItems(object model) => [new DropdownItem("One", 1)];
    }

    private class DialogTestModel
    {
        [Required]
        public string Name { get; set; } = "Initial";
    }

    private class AnimationTarget
    {
        public int Value { get; set; }
    }

    [Test]
    public void AddDropdownProvidersFromTypeAssembly_RegistersConcreteProviders()
    {
        var services = new ServiceCollection();
        services.AddDropdownProvidersFromTypeAssembly<SampleDropdownProvider>();
        using var provider = services.BuildServiceProvider();

        var resolved = provider.GetService<SampleDropdownProvider>();
        Assert.That(resolved, Is.Not.Null);
    }

    [Test]
    public async Task CrossThreadAsync_ExecutesSyncAndAsyncCallbacks()
    {
        var previousContext = SynchronizationContext.Current;
        try
        {
            using var control = new Control();
            var actionRan = false;

            var r1 = await control.CrossThreadAsync(() => actionRan = true).ConfigureAwait(false);
            var r2 = await control.CrossThreadAsync(async () => {
                await Task.Delay(1).ConfigureAwait(false);
                return 42;
            }).ConfigureAwait(false);
            var r3 = await control.CrossThreadAsync(async () => {
                await Task.Delay(1).ConfigureAwait(false);
                throw new InvalidOperationException("boom");
            }).ConfigureAwait(false);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(actionRan, Is.True);
                Assert.That(r1.Success, Is.True);
                Assert.That(r2.Success, Is.True);
                Assert.That(r2.Model, Is.EqualTo(42));
                Assert.That(r3.Success, Is.False);
                Assert.That(r3.Message, Does.Contain("boom"));
            }
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previousContext);
        }
    }

    [Test]
    public async Task Transition_RunAsync_CompletesAndReachesFinalValue()
    {
        var target = new AnimationTarget { Value = 0 };
        var transition = new Transition(Animation.Linear(60))
            .Add(target, nameof(AnimationTarget.Value), 100);

        var task = transition.RunAsync();
        var deadline = DateTime.UtcNow.AddSeconds(2);
        while (!task.IsCompleted && DateTime.UtcNow < deadline)
        {
            Application.DoEvents();
            Thread.Sleep(5);
        }

        await task.ConfigureAwait(false);
        Assert.That(target.Value, Is.EqualTo(100));
    }

    [Test]
    public void Transition_RunAsync_WithCancelledToken_ReturnsCanceledTask()
    {
        var target = new AnimationTarget { Value = 0 };
        var transition = new Transition(Animation.Linear(200))
            .Add(target, nameof(AnimationTarget.Value), 100);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var task = transition.RunAsync(cts.Token);

        Assert.That(task.IsCanceled, Is.True);
    }

    [Test]
    public void ModelDialog_InitializesWithTitleAndBindsModel()
    {
        var services = new ServiceCollection();
        services.AddFormServices();
        using var provider = services.BuildServiceProvider();

        var model = new DialogTestModel { Name = "Alice" };
        using var context = new ModelContext(model);
        using var dialog = new ModelDialog(provider, context, "Edit User");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(dialog.Text, Is.EqualTo("Edit User"));
            Assert.That(dialog.ModelControl.GetModel<DialogTestModel>(), Is.SameAs(model));
            Assert.That(dialog.CancelButton, Is.Not.Null);
        }
    }
}
