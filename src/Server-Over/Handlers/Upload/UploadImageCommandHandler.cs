using Mediator;
using Microsoft.EntityFrameworkCore;
using ServerOver.Models.Cards;
using ServerOver.Models.Cards.Upload;
using ServerOver.Persistence;

namespace ServerOver.Handlers.Upload;

public record UploadImageCommand(string CardId, string AccessToken, HttpRequest HttpRequest) : IRequest<string>;

public class UploadImageCommandHandler(ServerDbContext context, IConfiguration config) : IRequestHandler<UploadImageCommand, string>
{
    public async ValueTask<string> Handle(UploadImageCommand request, CancellationToken cancellationToken)
    {
        if (config.GetValue<bool>("CardServerConfig:IgnoreUploadSaving"))
        {
            return await Task.FromResult("Done");
        }
        
        var cardProfile = context.CardProfiles
            .Include(x => x.UploadImages)
            .FirstOrDefault(x => x.Id.ToString() == request.CardId 
                 && x.UploadToken == request.AccessToken 
                 && x.UploadTokenExpiry >= DateTime.Now.AddMinutes(-1) 
                 && x.UploadTokenExpiry < DateTime.Now.AddMinutes(2)
            );

        if (cardProfile is null)
        {
            throw new NullReferenceException("Card Profile is invalid");
        }

        var fileName = request.CardId + "_" + request.AccessToken + ".jpg";
        
        cardProfile.UploadImages.Add(new UploadImage
        {
            Filename = fileName
        });
        
        using var ms = new MemoryStream(2048);
        await request.HttpRequest.Body.CopyToAsync(ms);
        var byteArray = ms.ToArray();

        var targetPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploadimage/" + fileName);
        var folderPath = Path.GetDirectoryName(targetPath) ?? throw new InvalidOperationException("Destination Folder is invalid");
        Directory.CreateDirectory(folderPath);
        
        await using StreamWriter outputFile = new StreamWriter(targetPath);
        outputFile.BaseStream.Write(byteArray, 0, byteArray.Length);

        cardProfile.UploadToken = Guid.NewGuid().ToString("n").Substring(0, 16);
        cardProfile.UploadTokenExpiry = DateTime.Now;
        
        context.SaveChanges();

        return await Task.FromResult("Done");
    }
}