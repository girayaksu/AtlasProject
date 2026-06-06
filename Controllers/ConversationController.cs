using AtlasProject.Models;
using AtlasProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace AtlasProject.Controllers
{
    // Kullanıcıdan gelen mesajları yöneten API endpoint'i
    [ApiController]
    [Route("api/chat")]
    public class ConversationController : ControllerBase
    {
        private readonly IMessageProcessor _messageProcessor;

        public ConversationController(IMessageProcessor messageProcessor)
        {
            _messageProcessor = messageProcessor;
        }

        // Kullanıcı mesajını işleyerek yapay zeka yanıtı döndürür
        [HttpPost]
        public async Task<IActionResult> Post(
            [FromBody] UserMessage request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new
                {
                    Error = "Message cannot be empty."
                });
            }

            var response =
                await _messageProcessor
                    .ProcessMessageAsync(request);

            return Ok(response);
        }
    }
}
