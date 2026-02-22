using Academy.Model.Dto.Notification;
using Academy.Model.Dto.NotificationsModel;
using Academy.Model.Dto.StudentInvoice;
using Academy.Model.Dto.Teacher;
using Academy.MVC.NotificationManager;
using Academy.Services;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class InvoiceController : BaseController
    {
        private readonly IServiceWrapper service;
        private readonly PayPalService payPalService;

        public InvoiceController(IServiceWrapper service, PayPalService payPalService)
        {
            this.service = service;
            this.payPalService = payPalService;
        }
        public async Task<IActionResult> StudentInvoice()
        {
            ViewBag.CurrentUser = CurrentUser;

            if (CurrentUser.IsAdmin)
            {
                ViewBag.Students = await service.LookupService.GetStudentList();
                ViewBag.InvoiceStatus = await service.LookupService.GetInvoiceStatusList();
            }

            ViewBag.Months = await service.LookupService.GetMonthsList();
            ViewBag.Years = await service.LookupService.GetYearList();

            return View();
        }
        public async Task<IActionResult> LoadStudentsInvoices()
        {
            // Read DataTable request parameters
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();


            // Custom filters 
            var studentId = Request.Form["studentId"].FirstOrDefault();
            var familyId = Request.Form["familyId"].FirstOrDefault();
            var invoiceStatusId = Request.Form["invoiceStatusId"].FirstOrDefault();
            var yearId = Request.Form["yearId"].FirstOrDefault();
            var monthId = Request.Form["monthId"].FirstOrDefault();


            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Calculate 1-based page number
            int pageNumber = (skip / pageSize) + 1;


            var result = await service.StudentInvoiceService.GetAll(new StudentInvoiceSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                StudentId = CurrentUser.IsStudent ? CurrentUser.UserContextId : !string.IsNullOrEmpty(studentId) ? int.Parse(studentId.ToString()) : null,
                YearId = !string.IsNullOrEmpty(yearId) ? int.Parse(yearId.ToString()) : null,
                MonthId = !string.IsNullOrEmpty(monthId) ? int.Parse(monthId.ToString()) : null,
                StatusId = !string.IsNullOrEmpty(invoiceStatusId) ? int.Parse(invoiceStatusId.ToString()) : null,
                FamilyId = CurrentUser.IsFamily ? CurrentUser.UserContextId : !string.IsNullOrEmpty(familyId) ? int.Parse(familyId.ToString()) : null,
            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }



        public async Task<IActionResult> SendInvoice(int studentId, int monthId, int yearId)
        {
            var result = await service.StudentInvoiceService.GetAll(new StudentInvoiceSearchDto
            {
                PageSize = -1,
                StudentId = studentId,
                YearId = yearId,
                MonthId = monthId,
            });
            if (result.Success && result.Data.Any())
            {
                return PartialView("_SendInvoice", result.Data.FirstOrDefault());
            }
            else
            {
                return PartialView("_SendInvoice", null);
            }
        }
        [HttpPost]
        public async Task<IActionResult> SendInvoice(int StudentId, int MonthId, int YearId, decimal RequiredAmount)
        {
            var sendInvoiceResult = await service.StudentInvoiceService.SendInvoice(StudentId, MonthId, YearId);
            if (sendInvoiceResult.Success)
            {
                var fileUrl = await GenerateStudentInvoiceFileUrlAsync(StudentId, MonthId, YearId);
                SendStudentInvoiceInBackground(StudentId, MonthId, YearId, fileUrl);
                return Json(new { success = true, message = localizer.GetLocalizedString("InvoiceSentSuccessfully") });
            }
            else
            {
                return Json(new { success = sendInvoiceResult.Success, message = sendInvoiceResult.Message });
            }
        }


        private async Task<string?> GenerateStudentInvoiceFileUrlAsync(int studentId, int monthId, int yearId)
        {
            // Get student and invoice details
            var studentResult = await service.StudentService.FindById(studentId);
            if (studentResult?.Data == null) return null;

            var invoiceDetails = await GetInvoiceDetails(studentId, monthId, yearId);
            if (invoiceDetails == null) return null;

            // Generate PDF bytes
            var pdfBytes = await ExportViewToPdfBytesAsync(invoiceDetails, studentResult?.Data.Language == Languages.English ? ExportToPdfTemplates.InvoiceDetailsPdf : ExportToPdfTemplates.InvoiceDetailsPdfArabic);

            // Upload to S3
            using var stream = new MemoryStream(pdfBytes);
            string s3Key = $"Reports/Invoice-{Guid.NewGuid()}.pdf";
            var fileUrl = await S3Service.UploadFileAsync(stream, s3Key, "application/pdf");

            return fileUrl;
        }


        protected void SendStudentInvoiceInBackground(int studentId, int monthId, int yearId, string fileUrl)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var notificationManager = scope.ServiceProvider.GetRequiredService<INotificationManager>();
                    var s3Service = scope.ServiceProvider.GetRequiredService<S3Service>();

                    // 1️⃣ Get student and invoice details
                    var student = await service.StudentService.FindById(studentId);
                    if (student?.Data == null) return;

                    var invoiceDetails = await GetInvoiceDetails(studentId, monthId, yearId);
                    if (invoiceDetails == null) return;


                    // 4️⃣ Send email notification to student
                    await notificationManager.SendAsync(new NotificationDto
                    {
                        Title = EmailMessageTitle.StudentInvoiceDetails,
                        RecipientUserId = $"{student.Data.Email},{student.Data.SecondEmail}",
                        RecipientUserPhone = $"{student.Data.Phone},{student.Data.Phone}",
                        TemplateName = EmailMessageTemplate.StudentInvoiceDetails
                    }
                    , new StudentInvoiceDetailsTemplate
                    {
                        InvoiceDetails = invoiceDetails.InvoiceDetails,
                        PdfUrl = fileUrl
                    }
                    , new StudentInvoiceDetailsTemplateWhatsApp
                    {
                        PdfUrl = fileUrl,
                        StudentName = student.Data.FullName,
                        Month = student.Data.Language == Languages.Arabic ? invoiceDetails.InvoiceDetails.MonthAr : invoiceDetails.InvoiceDetails.MonthEng,
                        Year = invoiceDetails.InvoiceDetails.YearId.ToString(),
                        NetAmount = invoiceDetails.InvoiceDetails.NetAmount.ToString(),
                        TotalAmount = invoiceDetails.InvoiceDetails.TotalAmount.ToString(),
                        TotalHours = invoiceDetails.InvoiceDetails.TotalHours.ToString(),
                        TotalSessions = invoiceDetails.InvoiceDetails.TotalSessions.ToString(),


                    }, student.Data.Language);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending student invoice: {ex.Message}");
                }
            });
        }


        private async Task<StudentInvoiceDetails> GetInvoiceDetails(int StudentId, int MonthId, int YearId)
        {
            var invoices = await service.StudentInvoiceService.GetAll(new StudentInvoiceSearchDto
            {
                PageSize = -1,
                StudentId = StudentId,
                YearId = YearId,
                MonthId = MonthId,
            });
            var invoice = invoices.HasData() ? invoices.Data.FirstOrDefault() : new StudentInvoiceResponseDto();
            var sessionFilter = new Model.Dto.Session.SessionSearchDto
            {
                PageSize = -1,
                StudentId = StudentId
            };
            if (invoice.StatusId == StudentInvoiceStatus.NotSent)
            {
                sessionFilter.MonthId = MonthId;
                sessionFilter.YearId = YearId;
            }
            else
            {
                sessionFilter.InvoiceMonth = MonthId;
                sessionFilter.InvoiceYear = YearId;
            }
            //var sessions = await service.SessionService.GetAll(sessionFilter);
            var sessions = await service.StudentInvoiceService.GetInvoiceDetails(new StudentInvoiceSearchDto
            {
                MonthId = MonthId,
                YearId = YearId,
                StudentId = StudentId,
                PrevYearId = invoice.PrevYearId,
                PrevMonthId = invoice.PrevMonthId

            });


            var sessionsList = sessions.Data.Any() ? sessions.Data : new List<StudentInvoiceSessions>();
            var invoiceDetails = new StudentInvoiceDetails
            {
                InvoiceDetails = invoice,
                Sessions = sessionsList
            };
            return invoiceDetails;
        }

        public async Task<IActionResult> ReSendInvoice(int studentId, int monthId, int yearId)
        {
            var result = await service.StudentInvoiceService.GetAll(new StudentInvoiceSearchDto
            {
                PageSize = -1,
                StudentId = studentId,
                YearId = yearId,
                MonthId = monthId,
            });
            if (result.Success && result.Data.Any())
            {
                return PartialView("_ReSendInvoice", result.Data.FirstOrDefault());
            }
            else
            {
                return PartialView("_ReSendInvoice", null);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ReSendInvoice(StudentInvoiceResponseDto dto)
        {
            return Json(new { success = true, message = localizer.GetLocalizedString("InvoiceSentSuccessfully") });
        }

        public async Task<IActionResult> RevokeInvoice(int Id)
        {
            var invoice = await service.StudentInvoiceService.FindById(Id);
            if (invoice.Success)
                return PartialView("_RevokeInvoice", invoice.Data);
            else
                return PartialView("_RevokeInvoice", invoice.Data);
        }
        [HttpPost]
        public async Task<IActionResult> DoRevokeInvoice(int Id)
        {
            var sendInvoiceResult = await service.StudentInvoiceService.RevokeInvoice(Id);
            if (sendInvoiceResult.Success)
            {
                return Json(new { success = true, message = localizer.GetLocalizedString("InvoiceSentSuccessfully") });
            }
            else
            {
                return Json(new { success = sendInvoiceResult.Success, message = sendInvoiceResult.Message });
            }
        }


        public async Task<IActionResult> PayInvoice(int Id)
        {
            var invoice = await service.StudentInvoiceService.FindById(Id);
            if (invoice.Success)
                return PartialView("_PayInvoice", invoice.Data);
            else
                return PartialView("_PayInvoice", invoice.Data);
        }

        [HttpPost]
        public async Task<IActionResult> DoPayInvoice(int Id)
        {
            var sendInvoiceResult = await service.StudentInvoiceService.PayInvoice(Id);
            if (sendInvoiceResult.Success)
            {
                return Json(new { success = true, message = localizer.GetLocalizedString("InvoiceSentSuccessfully") });
            }
            else
            {
                return Json(new { success = sendInvoiceResult.Success, message = sendInvoiceResult.Message });
            }
        }
        //[HttpGet]
        //public async Task<IActionResult> CheckOut(int Id)
        //{

        //    var invoice = await service.StudentInvoiceService.FindById(Id);
        //    if (!invoice.Success || invoice.Data == null || !invoice.Data.TotalAmount.HasValue)
        //        return NotFound();

        //    var order = await payPalService.CreateOrder(invoice.Data.TotalAmount.Value, "USD", invoice.Data.Id.ToString());
        //    var approvalLink = order.Links.FirstOrDefault(l => l.Rel == "approve")?.Href;
        //    if (!string.IsNullOrEmpty(approvalLink))
        //    {
        //        return Redirect(approvalLink); // Redirect to PayPal
        //    }

        //    TempData["Error"] = "Unable to get PayPal approval link.";
        //    return RedirectToAction("StudentInvoice");

        //}




        //public IActionResult CheckOut()
        //{
        //    ViewBag.clientId = "Ad46ysqXSmAZ7IihdnpuFaX6YBZd370YoFjSdAf-8xlS7gOjBwlZN9Zc0RI5H8MDZ6gWWCrjCJcrTlv3";
        //    return View();
        //}


        //[HttpPost]
        //public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        //{
        //    try
        //    {
        //        var paypalService = HttpContext.RequestServices.GetService<PayPalService>();
        //        var resultJson = await paypalService.CreateOrderAsync(request);
        //        return Content(resultJson, "application/json");
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { error = ex.Message });
        //    }
        //}
        //[HttpPost]
        //public async Task<IActionResult> CompleteOrder([FromBody] CompleteOrderRequest request)
        //{
        //    if (request == null || string.IsNullOrEmpty(request.OrderID))
        //        return Json(new { success = false, message = "Invalid order ID" });

        //    try
        //    {
        //        var paypalService = HttpContext.RequestServices.GetService<PayPalService>();
        //        var captureResult = await paypalService.CaptureOrderAsync(request.OrderID);

        //        // Here you can store payment result in DB if needed

        //        return Content(captureResult, "application/json");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}



        public async Task<IActionResult> InvoiceDetails(int studentId, int monthId, int yearId)
        {
            var invoices = await service.StudentInvoiceService.GetAll(new StudentInvoiceSearchDto
            {
                PageSize = -1,
                StudentId = studentId,
                YearId = yearId,
                MonthId = monthId,
            });
            var invoice = invoices.HasData() ? invoices.Data.FirstOrDefault() : new StudentInvoiceResponseDto();

            //var sessions = await service.SessionService.GetAll(sessionFilter);
            var sessions = await service.StudentInvoiceService.GetInvoiceDetails(new StudentInvoiceSearchDto
            {
                PageSize = -1,
                MonthId = monthId,
                YearId = yearId,
                StudentId = studentId,
                PrevYearId = invoice.PrevYearId,
                PrevMonthId = invoice.PrevMonthId

            });


            var sessionsList = sessions.Data.Any() ? sessions.Data : new List<StudentInvoiceSessions>();
            var invoiceDetails = new StudentInvoiceDetails
            {
                InvoiceDetails = invoice,
                Sessions = sessionsList
            };
            return View(invoiceDetails);

        }
        [HttpGet]
        public async Task<IActionResult> DownloadInvoice(int studentId, int monthId, int yearId)
        {
            var invoiceDetails = await GetInvoiceDetails(studentId, monthId, yearId);
            if (invoiceDetails == null) return null;

            // 2️⃣ Generate PDF bytes
            var result = await this.DownloadAsPdfAsync(invoiceDetails, ExportToPdfTemplates.InvoiceDetailsPdf, "asdasd");
            return result;
        }


        #region export functions
        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            var reportDetails = await service.TeacherService.GetAll(new TeacherSearchDto
            {
                PageSize = -1
            });
            return await ExportViewToPdfAsync(reportDetails.Data.ToList(), "TeacherReportTemplate.cshtml", $"teacherReport{DateTime.Now.ToString("yyy-MM-dd")}");

        }


        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            var reportDetails = await service.TeacherService.GetAll(new TeacherSearchDto
            {
                PageSize = -1
            });
            return ExportToExcel(reportDetails.Data, "StudentReportTemplate",
               (ws, row, s) =>
               {
                   ws.Cell(row, 1).Value = s.Code;
                   ws.Cell(row, 2).Value = s.FullName;
                   ws.Cell(row, 3).Value = s.Email;
                   ws.Cell(row, 4).Value = s.Phone;
                   ws.Cell(row, 5).Value = s.TeacherHourAmount;
                   ws.Cell(row, 6).Value = s.CityName;
                   ws.Cell(row, 7).Value = s.Timezone;
                   ws.Cell(row, 8).Value = s.CurrencyName;
                   ws.Cell(row, 9).Value = s.Language;
                   ws.Cell(row, 10).Value = s.IsActive == true ? "Active" : "Inactive";
                   ws.Cell(row, 11).Value = s.ReciveWhatsAppMessages == true ? "Yes" : "No";
               });
        }

        #endregion

    }

    public class CreateOrderRequest
    {
        public decimal Amount { get; set; }
    }
    public class CompleteOrderRequest
    {
        public string OrderID { get; set; }
    }
}
