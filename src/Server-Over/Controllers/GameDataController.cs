using Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using ServerOver.Caches;
using ServerOver.Commands.SaveBattle.Triad;
using ServerOver.Handlers.Game;
using ServerOver.Mapper.Card.Setting;
using ServerOver.Models.Config;
using ServerOver.Utils;
using System.Diagnostics;
using WebUIOver.Shared.Dto.Response;

namespace ServerOver.Controllers;

[ApiController]
[Route("gamedata")]
public class GameDataController(IMediator mediator, IVsrbStageDataCache vsrbStageDataCache,
    ILogger<GameDataController> logger) 
    : BaseController<GameDataController>
{
    [HttpGet("configs")]
    [Produces("application/json")]
    public ConfigsResponse GetConfigs([FromServices] IOptions<CardServerConfig> opt)
    {
        var config = opt.Value;
        var r = config.ToConfigsResponse();
        return r;
    }


}