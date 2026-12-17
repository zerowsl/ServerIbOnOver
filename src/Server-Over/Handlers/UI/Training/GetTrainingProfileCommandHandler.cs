using Mediator;
using ServerOver.Mapper.Card.Training;
using ServerOver.Persistence;
using WebUIOver.Shared.Dto.Training;
using WebUIOver.Shared.Exception;

namespace ServerOver.Handlers.UI.Training;

public record GetTrainingProfileCommand(string AccessCode, string ChipId) : IRequest<TrainingProfile>;

public class GetTrainingProfileCommandHandler(ServerDbContext context) : IRequestHandler<GetTrainingProfileCommand, TrainingProfile>
{
    public ValueTask<TrainingProfile> Handle(GetTrainingProfileCommand request, CancellationToken cancellationToken)
    {
        var cardProfile = context.CardProfiles
            .FirstOrDefault(x => x.AccessCode == request.AccessCode && x.ChipId == request.ChipId);

        if (cardProfile is null)
        {
            throw new InvalidCardDataException("Card Profile is invalid");
        }

        var trainingProfile = context.TrainingProfileDbSet
            .FirstOrDefault(x => x.CardProfile == cardProfile);

        trainingProfile ??= new()
        {
            CardId = cardProfile.Id,
            MstMobileSuitId = 1,
        };

        var r = trainingProfile.ToTrainingProfile();
        return ValueTask.FromResult(r);
    }
}