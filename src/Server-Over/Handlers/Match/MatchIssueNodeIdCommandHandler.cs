using Mediator;
using Microsoft.Extensions.Caching.Memory;
using nue.protocol.mms;
using ServerOver.Persistence;

namespace ServerOver.Handlers.Match;

public record MatchIssueNodeIdCommand(Request Request) : IRequest<Response>;

public class MatchIssueNodeIdCommandHandler(IMemoryCache memoryCache, ServerDbContext context) : IRequestHandler<MatchIssueNodeIdCommand, Response>
{
    public ValueTask<Response> Handle(MatchIssueNodeIdCommand request, CancellationToken cancellationToken)
    {
        var nodeList = new List<uint> { 1 };
        
        var response = new Response
        {
            Type = request.Request.Type,
            RequestId = request.Request.RequestId,
            Code = ErrorCode.Success,
            issue_node_id = new Response.IssueNodeId
            {
                NodeIds = nodeList.ToArray()
            }
        };

        return ValueTask.FromResult(response);
    }
}