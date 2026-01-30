using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRTest.Hubs;

namespace SignalRTest.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressController : ControllerBase
    {
        private readonly IHubContext<ProgressHub> _hubContext;
        private readonly ILogger<ProgressController> _logger;

        public ProgressController(IHubContext<ProgressHub> hubContext, ILogger<ProgressController> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessTask([FromBody] ProcessRequest request)
        {
            _ = Task.Run(async () =>
            {
                for (int i = 0; i <= 100; i += 10)
                {

                    await Task.Delay(TimeSpan.FromSeconds(1)); // Intervalo de 1 segundo
                    // Envia progresso para o cliente específico
                    if (!string.IsNullOrEmpty(request.ConnectionId))
                    {
                        _logger.LogInformation("Enviando progresso {Progress}% para ConnectionId: {ConnectionId}", i, request.ConnectionId);
                        await _hubContext.Clients.Client(request.ConnectionId).SendAsync("ReceiveProgress", i);
                    }
                    else
                    {
                        _logger.LogInformation("Enviando progresso {Progress}% para todos os clientes", i);
                        await _hubContext.Clients.All.SendAsync("ReceiveProgress", i);
                    }
                }

                // Notifica conclusão
                if (!string.IsNullOrEmpty(request.ConnectionId))
                {
                    _logger.LogInformation("Notificando conclusão para ConnectionId: {ConnectionId}", request.ConnectionId);
                    await _hubContext.Clients.Client(request.ConnectionId)
                        .SendAsync("TaskCompleted", "Tarefa concluída com sucesso!");
                }
                else
                {
                    _logger.LogInformation("Notificando conclusão para todos os clientes");
                    await _hubContext.Clients.All
                        .SendAsync("TaskCompleted", "Tarefa concluída com sucesso!");
                }
            });

            return Ok(new { message = "Processamento iniciado" });
        }
    }

    public class ProcessRequest
    {
        public string? ConnectionId { get; set; }
        public string? Data { get; set; }
    }
}
