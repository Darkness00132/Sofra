using Moq;
using Sofra.Application.Common.Interfaces;
using System.Linq.Expressions;

namespace Sofra.ApplicationTests.Setup;

/// <summary>
/// Captures the work handlers hand to <see cref="IJobScheduler"/> (with the
/// criticality they marked it with) so a test can run the scheduled email jobs
/// immediately instead of waiting on a background worker.
/// </summary>
internal sealed class ScheduledJobRecorder
{
    private readonly List<Func<Task>> _jobs = [];
    private int _consumed;

    public ScheduledJobRecorder(Mock<IJobScheduler> jobScheduler) =>
        jobScheduler
            .Setup(scheduler => scheduler.Schedule(It.IsAny<Expression<Func<Task>>>(), It.IsAny<string>()))
            .Callback<Expression<Func<Task>>, string>((expression, criticality) =>
            {
                Criticalities.Add(criticality);
                _jobs.Add(expression.Compile());
            });

    public List<string> Criticalities { get; } = [];

    public async Task RunAllAsync()
    {
        for (; _consumed < _jobs.Count; _consumed++)
            await _jobs[_consumed]();
    }
}
