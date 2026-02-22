using Academy.Model.Dto.WhatsApp;
using Academy.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Academy.MVC.Controllers
{
    [ApiController]
    [Route("api/whatsapp")]
    public class WhatsAppWebhookController : ControllerBase
    {
        private readonly IWhatsAppService _whatsAppService;
        private readonly string _webhookVerifyToken; // From config

        public WhatsAppWebhookController(IWhatsAppService whatsAppService)
        {
            _whatsAppService = whatsAppService;
            _webhookVerifyToken = "your_webhook_verify_token"; // TODO: From config
        }

        // Webhook verification (GET)
        [HttpGet("webhook")]
        public IActionResult VerifyWebhook([FromQuery] string hub_mode, [FromQuery] string hub_challenge, [FromQuery] string hub_verify_token)
        {
            if (hub_mode == "subscribe" && hub_verify_token == _webhookVerifyToken)
            {
                return Ok(hub_challenge);
            }
            return BadRequest();
        }

        // Webhook for incoming messages (POST)
        [HttpPost("webhook")]
        public async Task<IActionResult> ReceiveMessage()
        {
            try
            {
                // Verify signature (optional but recommended)
                var signature = Request.Headers["X-Hub-Signature-256"].ToString();
                var body = await new StreamReader(Request.Body).ReadToEndAsync();

                // TODO: Verify signature with your app secret

                var webhookData = JsonSerializer.Deserialize<WhatsAppWebhookPayload>(body);

                if (webhookData?.entry != null)
                {
                    foreach (var entry in webhookData.entry)
                    {
                        if (entry.messaging != null)
                        {
                            foreach (var message in entry.messaging)
                            {
                                if (message.message != null && !string.IsNullOrEmpty(message.message.text?.body))
                                {
                                    // Process incoming message
                                    await _whatsAppService.ReceiveIncomingMessage(
                                        message.from,
                                        message.message.text.body,
                                        message.message.id
                                    );
                                }

                                // Handle status updates
                                if (message.status != null)
                                {
                                    await _whatsAppService.UpdateMessageStatus(message.message_id, message.status);
                                }
                            }
                        }
                    }
                }

                return Ok();
            }
            catch (Exception ex)
            {
                // Log error
                return StatusCode(500);
            }
        }

        // Webhook payload models
        public class WhatsAppWebhookPayload
        {
            public string @object { get; set; }
            public List<Entry> entry { get; set; }
        }

        public class Entry
        {
            public string id { get; set; }
            public List<Messaging> messaging { get; set; }
        }

        public class Messaging
        {
            public string from { get; set; }
            public Message message { get; set; }
            public string message_id { get; set; }
            public string status { get; set; }
        }

        public class Message
        {
            public string id { get; set; }
            public Text text { get; set; }
        }

        public class Text
        {
            public string body { get; set; }
        }
    }
}