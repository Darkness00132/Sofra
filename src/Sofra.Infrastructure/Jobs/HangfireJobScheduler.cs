using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using Sofra.Application.Common.Interfaces;
using System.Linq.Expressions;

namespace Sofra.Infrastructure.Jobs;

public sealed class HangfireJobScheduler(IBackgroundJobClient backgroundJobs) : IJobScheduler
{
    public void Schedule(Expression<Func<Task>> function, string criticality) =>
        backgroundJobs.Create(Job.FromExpression(function), new EnqueuedState(criticality));
}


