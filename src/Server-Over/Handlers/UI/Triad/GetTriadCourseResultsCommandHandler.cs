using Mediator;
using ServerOver.Mapper.Card.Triad;
using ServerOver.Persistence;
using ServerOver.Utils;
using WebUIOver.Shared.Dto.Triad;
using WebUIOver.Shared.Exception;

namespace ServerOver.Handlers.UI.Triad;

public record GetTriadCourseResultsCommand(string AccessCode, string ChipId) : IRequest<TriadCourseOverallResult>;

public class GetTriadCourseResultsCommandHandler(ServerDbContext context) : IRequestHandler<GetTriadCourseResultsCommand, TriadCourseOverallResult>
{
    public ValueTask<TriadCourseOverallResult> Handle(GetTriadCourseResultsCommand request, CancellationToken cancellationToken)
    {
        var cardProfile = context.CardProfiles
            .FirstOrDefault(x => x.AccessCode == request.AccessCode && x.ChipId == request.ChipId);
        
        if (cardProfile is null)
        {
            throw new InvalidCardDataException("Card Profile is invalid");
        }

        var triadCourseDatas = context.TriadCourseDataDbSet
            .Where(x => x.CardProfile == cardProfile)
            .Select(cpuScenes => cpuScenes.ToTriadCourseResult())
            .ToList();

        var triadMiscInfo = context.TriadMiscInfoDbSet
            .First(x => x.CardProfile == cardProfile);

        var triadCourseOverallResult = new TriadCourseOverallResult
        {
            TriadCourseResults = triadCourseDatas,
            CpuRibbons = ArrayUtil.FromString(triadMiscInfo.CpuRibbons)
        };
        
        return ValueTask.FromResult(triadCourseOverallResult);
    }
}