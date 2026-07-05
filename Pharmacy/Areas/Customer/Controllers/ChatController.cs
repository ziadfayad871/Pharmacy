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
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            var answer = await _ai.GetResponseFromAiAgent(request.Message);

            return Ok(new ChatResponse
            {
                Response = answer
            });
        }
    }
}