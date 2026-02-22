using Microsoft.AspNetCore.Authorization;

namespace Academy.MVC.Controllers
{
    [Authorize]
    public class WhatsAppController : BaseController
    {
        //private readonly IMessageService _messageService;
        //private readonly IServiceWrapper _serviceWrapper;

        //public WhatsAppController(IMessageService messageService, IServiceWrapper serviceWrapper)
        //{
        //    _messageService = messageService;
        //    _serviceWrapper = serviceWrapper;
        //}

        //// GET: WhatsApp
        //public async Task<IActionResult> Index()
        //{
        //    var searchDto = new WhatsappMessageSearchDto();
        //    var result = await _serviceWrapper.WhatsappMessageRepository.GetAll(searchDto);

        //    if (result.TotalCount > 0)
        //    {
        //        return View(result.Data);
        //    }

        //    TempData["Error"] = "Failed to load WhatsApp messages";
        //    return View(new List<WhatsappMessageResponseDto>());
        //}

        //// GET: WhatsApp/Details/5
        //public async Task<IActionResult> Details(int id)
        //{
        //    var message = await _serviceWrapper.WhatsappMessageRepository.GetById(id);
        //    if (message == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(message);
        //}

        //// POST: WhatsApp/Test
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> TestMessage(string phoneNumber, string message)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(message))
        //        {
        //            TempData["Error"] = "Phone number and message are required";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var siteSettings = await _serviceWrapper.SiteSettingService.Get();
        //        var result = await _messageService.SendWhatsAppMessageAsync(phoneNumber, message, "TestMessage", siteSettings.Data);

        //        if (result)
        //        {
        //            TempData["Success"] = "Test message sent successfully";
        //        }
        //        else
        //        {
        //            TempData["Error"] = "Failed to send test message";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = $"Error sending test message: {ex.Message}";
        //    }

        //    return RedirectToAction(nameof(Index));
        //}

        //// POST: WhatsApp/Resend/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Resend(int id)
        //{
        //    try
        //    {
        //        var message = await _serviceWrapper.WhatsappMessageRepository.GetById(id);
        //        if (message == null)
        //        {
        //            TempData["Error"] = "Message not found";
        //            return RedirectToAction(nameof(Index));
        //        }

        //        var siteSettings = await _serviceWrapper.SiteSettingService.Get();
        //        var result = await _messageService.SendWhatsAppMessageAsync(
        //            message.To,
        //            message.SentMessage,
        //            message.TemplateName ?? "Resend",
        //            siteSettings.Data);

        //        if (result)
        //        {
        //            TempData["Success"] = "Message resent successfully";
        //        }
        //        else
        //        {
        //            TempData["Error"] = "Failed to resend message";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = $"Error resending message: {ex.Message}";
        //    }

        //    return RedirectToAction(nameof(Index));
        //}

        //// GET: WhatsApp/Stats
        //public async Task<IActionResult> Stats()
        //{
        //    var searchDto = new WhatsappMessageSearchDto();
        //    var result = await _serviceWrapper.WhatsappMessageRepository.GetAll(searchDto);

        //    if (result.TotalCount > 0)
        //    {
        //        var stats = new WhatsAppStatsViewModel
        //        {
        //            TotalMessages = result.Data.Count(),
        //            SentMessages = result.Data.Count(m => m.Status == "sent"),
        //            FailedMessages = result.Data.Count(m => m.Status == "failed"),
        //            PendingMessages = result.Data.Count(m => m.Status == "pending"),
        //            TodayMessages = result.Data.Count(m => m.SendDate.Date == DateTime.Today)
        //        };

        //        return View(stats);
        //    }

        //    return View(new WhatsAppStatsViewModel());
        //}
    }

    public class WhatsAppStatsViewModel
    {
        public int TotalMessages { get; set; }
        public int SentMessages { get; set; }
        public int FailedMessages { get; set; }
        public int PendingMessages { get; set; }
        public int TodayMessages { get; set; }
    }
}