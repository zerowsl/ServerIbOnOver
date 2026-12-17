using Mediator;
using ServerOver.Mapper.Usage;
using ServerOver.Persistence;
using WebUIOver.Shared.Dto.Usage;

namespace ServerOver.Handlers.UI.Usage;

public record GetMobileSuitUsagesCommand : IRequest<List<MobileSuitUsageDto>>;

public class GetMobileSuitUsagesCommandHandler(ServerDbContext context) : IRequestHandler<GetMobileSuitUsagesCommand, List<MobileSuitUsageDto>>
{
    public ValueTask<List<MobileSuitUsageDto>> Handle(GetMobileSuitUsagesCommand request, CancellationToken cancellationToken)
    {
        var mobileSuitUsages = context.MobileSuitUsageViews
            .Select(mobileSuitUsage => mobileSuitUsage.ToMobileSuitUsageDto())
            .ToList();
        
        return ValueTask.FromResult(mobileSuitUsages);
    }
}