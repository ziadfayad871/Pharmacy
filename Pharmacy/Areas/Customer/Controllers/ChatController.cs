using Microsoft.AspNetCore.Mvc;
using Pharmacy.Models;
using Pharmacy.Services;

namespace Pharmacy.Controllers
{
  
    public class ChatController : Controller
    {
        private readonly AiAgentServices _ai;

        public ChatController(AiAgentServices ai)
        {
            _ai = ai;
        }

        [HttpPost]
        [Route("Chat/Ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request, CancellationToken cancellationToken)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new ChatResponse
                {
                    Response = "Please write a message first."
                });
            }

            var answer = await _ai.GetResponseFromAiAgent(request.Message, cancellationToken);

            return Ok(new ChatResponse
            {
                Response = answer
            });
        }
    }
}
