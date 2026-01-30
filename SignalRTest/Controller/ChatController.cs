using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRTest.Util;

namespace SignalRTest.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatController(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        // Endpoint para enviar mensagem via HTTP (pode ser chamado com axios.get)
        [HttpGet("send")]
        public async Task<IActionResult> SendMessage([FromQuery] string user, [FromQuery] string message)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(message))
            {
                return BadRequest("User e message são obrigatórios");
            }

            // Envia mensagem para todos os clientes conectados via SignalR
            await _hubContext.Clients.All.SendAsync("ReceiveMessage", user, message);

            return Ok(new { success = true, user, message });
        }

        // Endpoint para broadcast de notificação
        [HttpGet("notify")]
        public async Task<IActionResult> Notify([FromQuery] string notification)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", notification);
            return Ok(new { success = true, notification });
        }

        [HttpGet("status")]
        public IActionResult Status()
        {
            return Ok(new { status = "SignalR is running!", timestamp = DateTime.Now });
        }
    }
}
