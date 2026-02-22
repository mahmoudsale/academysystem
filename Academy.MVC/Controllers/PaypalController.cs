using Academy.Model.Dto.Paypal;
using Academy.Services;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class PaypalController : BaseController
    {
        private readonly IServiceWrapper service;
        private readonly PayPalService payPalService;

        public PaypalController(IServiceWrapper service, PayPalService payPalService)
        {
            this.service = service;
            this.payPalService = payPalService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CheckOut(int InvoiceId)
        {

            // Get invoice
            var invoiceResult = await service.StudentInvoiceService.FindById(InvoiceId);
            if (!invoiceResult.Success || invoiceResult.Data == null || !invoiceResult.Data.TotalAmount.HasValue)
                return NotFound("Invoice not found or invalid.");

            var invoice = invoiceResult.Data;

            // Create PayPal order
            var returnUrl = Url.Action("PayPalSuccess", "Paypal", new { id = invoice.Id, amount = invoice.TotalAmount.Value, Currency = "USD" }, Request.Scheme);
            var cancelUrl = Url.Action("StudentInvoice", "Invoice", null, Request.Scheme);
            InvoiceId = InvoiceId + 1;
            var order = await payPalService.CreateOrder(invoice.TotalAmount.Value, "USD", InvoiceId.ToString(), returnUrl, cancelUrl);

            // Find approval link
            var approvalLink = order.Links.FirstOrDefault(l => l.Rel == "approve")?.Href;

            if (!string.IsNullOrEmpty(approvalLink))
                return Redirect(approvalLink); // Redirect user to PayPal

            TempData["Error"] = "Unable to get PayPal approval link.";
            return RedirectToAction("StudentInvoice");
        }

        [HttpGet]
        public async Task<IActionResult> PayPalSuccess(int id, string token, decimal amount, string Currency)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Payment was not completed or canceled.";
                return RedirectToAction("StudentInvoice");
            }

            try
            {
                // Capture the payment
                var captureResult = await payPalService.CaptureOrder(token);
                if (captureResult != null)
                {
                    if (captureResult.Status == "COMPLETED")
                    {
                        // Update invoice as paid
                        var sendInvoiceResult = await service.StudentInvoiceService.PayInvoice(id);

                        TempData["Success"] = "Payment completed successfully!";
                        // Pass invoice and capture info to the view
                        var model = new PayPalSummaryViewModel
                        {
                            InvoiceNumber = id.ToString(),
                            Amount = amount,
                            Currency = Currency,
                            Status = captureResult.Status,
                            CaptureId = captureResult.Id
                        };

                        return View("PayPalSuccess", model); // Render summary view
                    }
                    else
                    {
                        TempData["Error"] = $"Payment not completed. Status: {captureResult.Status}";
                        return RedirectToAction("StudentInvoice", "Invoice");
                    }
                }
                else
                {
                    TempData["Error"] = $"Payment not completed";
                    return RedirectToAction("StudentInvoice", "Invoice");
                }

            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error completing payment: {ex.Message}";
                return RedirectToAction("StudentInvoice", "Invoice");
            }
        }

        [HttpGet]
        public async Task<IActionResult> PayPalCancel(string token)
        {
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("StudentInvoice", "Invoice");

            var order = await payPalService.CaptureOrder(token);

            if (order.Status == "COMPLETED")
            {
                // Save payment
                await service.StudentInvoiceService.PayInvoice(int.Parse(order.PurchaseUnits[0].InvoiceId));

                // Redirect to summary page
                return RedirectToAction("Summary", "Invoice", new { id = order.PurchaseUnits[0].InvoiceId });
            }

            TempData["Error"] = "Payment was not completed.";
            return RedirectToAction("StudentInvoice", "Invoice");
        }



        //[HttpGet]
        //public async Task<IActionResult> CompletePayment(int id, string token)
        //{
        //    if (string.IsNullOrEmpty(token))
        //    {
        //        TempData["Error"] = "Payment was not completed.";
        //        return RedirectToAction("StudentInvoice");
        //    }

        //    try
        //    {
        //        // Capture payment using token (orderId)
        //        var captureResult = await payPalService.CaptureOrder(token);

        //        if (captureResult.Status == "COMPLETED")
        //        {
        //            TempData["Success"] = "Payment completed successfully!";
        //            // TODO: Update your invoice status in database
        //            //await service.StudentInvoiceService.MarkAsPaid(id);
        //            return RedirectToAction("StudentInvoice");
        //        }
        //        else
        //        {
        //            TempData["Error"] = $"Payment not completed. Status: {captureResult.Status}";
        //            return RedirectToAction("StudentInvoice");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = $"Error completing payment: {ex.Message}";
        //        return RedirectToAction("StudentInvoice");
        //    }
        //}
        public async Task<IActionResult> AllInvoices()
        {
            //var invoices = await payPalService.GetAllInvoices(status: "PAID", page: 1, pageSize: 50);
            return View(); // Pass to Razor view
        }
    }
}
