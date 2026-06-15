using Microsoft.AspNetCore.Mvc;
using SemanticKernel.Api.Models;
using SemanticKernel.Application.Chat;
using SemanticKernel.Domain.Models;

namespace SemanticKernel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController(ChatApplicationService chatService) : ControllerBase
{
    [HttpGet("info")]
    public ActionResult<ChatInfoResponse> GetInfo()
    {
        return Ok(new ChatInfoResponse(
            Provider: chatService.ProviderName,
            Model: chatService.ModelId,
            Suggestions:
            [
                new ChatSuggestion("Clima", "Qual o tempo em São Paulo?"),
                new ChatSuggestion("Horário", "Que horas são em Tokyo?"),
                new ChatSuggestion("Cálculo", "Quanto é 150 dividido por 3?"),
                new ChatSuggestion("Produtos", "Liste os produtos disponíveis"),
                new ChatSuggestion("Preço", "Qual o preço do Mouse Wireless?"),
            ]));
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Post(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var reply = await chatService.SendMessageAsync(
                request.SessionId,
                request.Message,
                cancellationToken);

            return Ok(new ChatResponse(request.SessionId, reply));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("reset")]
    public IActionResult Reset([FromBody] ResetSessionRequest request)
    {
        chatService.ResetSession(request.SessionId);
        return NoContent();
    }
}
