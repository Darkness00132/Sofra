using Sofra.Application.Common.Jobs;
using System.Linq.Expressions;

namespace Sofra.Application.Common.Interfaces;

public interface IJobScheduler
{
    void Schedule(Expression<Func<Task>> function, string criticality);
}


