using Mediator;
using nue.protocol.exvs;

namespace ServerOver.Handlers.Game;

public record CheckMovieReleaseQuery(Request Request) : IRequest<Response>;

public class CheckMovieReleaseQueryHandler : IRequestHandler<CheckMovieReleaseQuery, Response>
{
    public ValueTask<Response> Handle(CheckMovieReleaseQuery request, CancellationToken cancellationToken)
    {
        return ValueTask.FromResult(new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Error = Error.Success,
            check_movie_release = new()
        });
    }
}
