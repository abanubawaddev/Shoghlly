using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Chat;
using Shoghlly.Application.DTOs.Offers;
using Shoghlly.Application.Services.Interfaces;

namespace Shoghlly.API.Controllers;

[ApiController]
[Authorize]
[Route("api/conversations")]
public class ConversationsController(IChatService chat, IOfferService offers) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Start(StartConversationDto dto, CancellationToken ct)
        => Ok(await chat.StartAsync(dto, ct));

    [HttpGet]
    public async Task<IActionResult> Mine(CancellationToken ct) => Ok(await chat.GetMineAsync(ct));

    [HttpGet("{id:int}/messages")]
    public async Task<IActionResult> Messages(int id, int? beforeId, int take = 30, CancellationToken ct = default)
        => Ok(await chat.GetMessagesAsync(id, beforeId, take, ct));

    // multipart/form-data: type, body, latitude, longitude, file
    [HttpPost("{id:int}/messages")]
    public async Task<IActionResult> Send(int id, [FromForm] SendMessageDto dto, IFormFile? file, CancellationToken ct)
    {
        await using var stream = file?.OpenReadStream();
        var upload = stream is null ? null : new FileUpload(stream, file!.FileName);
        return Ok(await chat.SendAsync(id, dto, upload, ct));
    }

    [HttpPost("{id:int}/offers")]
    public async Task<IActionResult> SendOffer(int id, CreateOfferDto dto, CancellationToken ct)
        => Ok(await offers.CreateInChatAsync(id, dto, ct));
}