using System.Threading;

namespace DeviceApi.Common;

//prosty interfejs który posłuży do rejestracji i wstrzykiwania handlerów
public interface IQueryHandler<TQuery, TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}

