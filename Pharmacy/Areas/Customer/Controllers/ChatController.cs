using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.DTOs;
using Pharmacy.Services;

namespace Pharmacy.Controllers
{
    public class ChatController : Controller
    {
        private const string ChatCooldownKey = "ChatCooldown";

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
                return Ok(new ChatResponse
                {
                    Response = "من فضلك اكتب سؤالك أولاً."
                });
            }

            var lastAskedAt = HttpContext.Session.GetString(ChatCooldownKey);
            if (!string.IsNullOrEmpty(lastAskedAt) &&
                DateTime.TryParse(lastAskedAt, out var last) &&
                (DateTime.UtcNow - last).TotalSeconds < 3)
            {
                return Ok(new ChatResponse
                {
                    Response = "لحظة من فضلك... أرسل سؤالك بعد لحظات قليلة."
                });
            }

            HttpContext.Session.SetString(ChatCooldownKey, DateTime.UtcNow.ToString("o"));

            try
            {
                var answer = await _ai.GetResponseFromAiAgent(request.Message, cancellationToken);

                return Ok(new ChatResponse
                {
                    Response = answer
                });
            }
            catch
            {
                return Ok(new ChatResponse
                {
                    Response = "عذراً، حدث خطأ مؤقت في خدمة المساعد. حاول مرة أخرى بعد قليل."
                });
            }
        }
    }
}
