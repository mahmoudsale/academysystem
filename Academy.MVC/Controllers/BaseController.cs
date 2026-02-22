using Academy.Model.Dto.Export;
using Academy.Model.Dto.User;
using Academy.MVC.Extensions;
using Academy.MVC.NotificationManager;
using Academy.Repository.Interface;
using Academy.Services;
using Academy.Shared;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace Academy.MVC.Controllers
{
    public class BaseController : Controller
    {


        //protected IServiceScopeFactory _scopeFactory => HttpContext.RequestServices.GetRequiredService<IServiceScopeFactory>();
        protected IServiceScopeFactory _scopeFactory => AppServices.RootProvider.GetRequiredService<IServiceScopeFactory>();

        // Use application root service provider 
        protected IWebHostEnvironment _env => HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
        protected string ExcelTemplateFolder =>
            Path.Combine(_env.ContentRootPath, "SystemTemplates", "ExcelTemplate");
        protected string PdfTemplateFolder =>
            Path.Combine(_env.ContentRootPath, "SystemTemplates", "PdfTemplate");
        protected string SessionAttachment =>
            Path.Combine(_env.ContentRootPath, "wwwroot", "Documents", "SessionAttachment");

        protected INotificationManager NotificationManager => HttpContext.RequestServices.GetRequiredService<INotificationManager>();
        protected IBackgroundTaskQueue _taskQueue => HttpContext.RequestServices.GetRequiredService<IBackgroundTaskQueue>();

        protected S3Service S3Service => HttpContext.RequestServices.GetRequiredService<S3Service>();


        private CommonLocalizationService _localizer;
        public CommonLocalizationService localizer
        {
            get
            {
                if (_localizer == null)
                {
                    _localizer = (CommonLocalizationService)HttpContext.RequestServices.GetService(typeof(CommonLocalizationService));
                }
                return _localizer;
            }
        }



        private CurrentUser? _CurrentUser;

        public CurrentUser CurrentUser
        {
            get
            {
                if (_CurrentUser != null)
                    return _CurrentUser;

                var user = HttpContext?.User;
                if (user?.Identity != null && user.Identity.IsAuthenticated)
                {
                    _CurrentUser = new CurrentUser
                    {
                        Id = Convert.ToInt32(user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"),
                        FullName = user.FindFirst(ClaimTypes.GivenName)?.Value,
                        UserName = user.FindFirst(ClaimTypes.Email)?.Value,
                        Email = user.FindFirst(ClaimTypes.Email)?.Value,
                        IsActive = Convert.ToBoolean(user.FindFirst("IsActive")?.Value ?? "false"),
                        UserType = Convert.ToInt32(user.FindFirst("UserType")?.Value ?? "0"),
                        UserContextId = Convert.ToInt32(user.FindFirst("UserContextId")?.Value ?? "0"),
                        CompanyId = Convert.ToInt32(user.FindFirst("CompanyId")?.Value ?? "0"),
                        PasswordText = user.FindFirst("PasswordText")?.Value,
                        Phone = user.FindFirst("Phone")?.Value,

                    };
                }
                else
                {
                    _CurrentUser = new CurrentUser();
                }

                return _CurrentUser;
            }
        }


        public override async void OnActionExecuting(ActionExecutingContext context)
        {
            // Make available to all views
            ViewBag.CurrentUser = CurrentUser;

            // Load users for chat functionality
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                var usersResult = await service.UserService.GetAll(new UserSearchDto());
                if (usersResult.Success)
                {
                    ViewBag.Users = usersResult.Data.Where(u => u.Id != CurrentUser.Id).ToList();
                }
                else
                {
                    ViewBag.Users = new List<Academy.Model.Dto.User.UserResponseDto>();
                }
            }
            catch
            {
                ViewBag.Users = new List<Academy.Model.Dto.User.UserResponseDto>();
            }

            // Fetch WhatsApp unread messages count
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IRepositoryWrapper>();
                var allConversations = await repository.WhatsAppChatMessageRepository.GetConversations();
                ViewBag.UnreadWhatsAppCount = allConversations.Data?.Sum(c => c.UnreadCount) ?? 0;
            }
            catch
            {
                ViewBag.UnreadWhatsAppCount = 0;
            }

            base.OnActionExecuting(context);
        }



        protected async Task<FileResult> ExportViewToPdfAsync<T>(List<T> model, string viewName, string fileName)
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
            var settings = Academy.Model.GlobalSiteSettings.Settings;
            // Prepare export model
            var exportModel = new ExportDto<T>
            {
                AcademyName = settings.AcademyName,
                AcademyPhone = settings.AcademyPhoneNumber,
                AcademyEmail = settings.AcademyEmail,
                AcademyLogo = settings.AcademyLogo,
                CurrentYear = DateTime.UtcNow.Year.ToString(),
                ReportDetails = model
            };
            exportModel.ReportDetails = model;

            string templatePath = Path.Combine("~/SystemTemplates/PdfTemplate/", $"{viewName}.cshtml");
            //var htmlString = await this.RenderViewToStringAsync("StudentReportTemplate.cshtml.cshtml", exportModel);
            var htmlString = await this.RenderViewToStringAsync(templatePath, exportModel, scope);

            var htmlToPdf = new SelectPdf.HtmlToPdf
            {
                Options =
                {
                    PdfPageSize = SelectPdf.PdfPageSize.A4,
                    AutoFitWidth = SelectPdf.HtmlToPdfPageFitMode.AutoFit,
                    MarginTop = 15,
                    MarginBottom = 15
                }
            };

            var pdf = htmlToPdf.ConvertHtmlString(htmlString);
            var pdfBytes = pdf.Save();
            pdf.Close();

            return File(pdfBytes, "application/pdf", $"{fileName}.pdf");
        }

        protected async Task<byte[]> ExportViewToPdfBytesAsync<T>(T model, string viewName)
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
            var settings = Academy.Model.GlobalSiteSettings.Settings;

            // Prepare export model
            var exportModel = new InvoicePdf<T>
            {
                AcademyName = settings.AcademyName,
                AcademyPhone = settings.AcademyPhoneNumber,
                AcademyEmail = settings.AcademyEmail,
                AcademyLogo = settings.AcademyLogo,
                CurrentYear = DateTime.UtcNow.Year.ToString(),
                ReportDetails = model
            };

            string templatePath = Path.Combine("~/SystemTemplates/PdfTemplate/", $"{viewName}.cshtml");
            var htmlString = await this.RenderViewToStringAsync(templatePath, exportModel, scope);

            var htmlToPdf = new SelectPdf.HtmlToPdf
            {
                Options =
                {
                    PdfPageSize = SelectPdf.PdfPageSize.A4,
                    AutoFitWidth = SelectPdf.HtmlToPdfPageFitMode.AutoFit,
                    MarginTop = 15,
                    MarginBottom = 15
                }
            };

            var pdf = htmlToPdf.ConvertHtmlString(htmlString);
            var pdfBytes = pdf.Save();
            pdf.Close();

            return pdfBytes; // Return PDF as byte array
        }

        protected async Task<FileResult> DownloadAsPdfAsync<T>(T model, string viewName, string fileName)
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
            var settings = Academy.Model.GlobalSiteSettings.Settings;

            // Prepare export model
            var exportModel = new InvoicePdf<T>
            {
                AcademyName = settings.AcademyName,
                AcademyPhone = settings.AcademyPhoneNumber,
                AcademyEmail = settings.AcademyEmail,
                AcademyLogo = settings.AcademyLogo,
                CurrentYear = DateTime.UtcNow.Year.ToString(),
                ReportDetails = model
            };

            string templatePath = Path.Combine("~/SystemTemplates/PdfTemplate/", $"{viewName}.cshtml");
            var htmlString = await this.RenderViewToStringAsync(templatePath, exportModel, scope);

            var htmlToPdf = new SelectPdf.HtmlToPdf
            {
                Options =
                {
                    PdfPageSize = SelectPdf.PdfPageSize.A4,
                    AutoFitWidth = SelectPdf.HtmlToPdfPageFitMode.AutoFit,
                    MarginTop = 15,
                    MarginBottom = 15
                }
            };

            var pdf = htmlToPdf.ConvertHtmlString(htmlString);
            var pdfBytes = pdf.Save();
            pdf.Close();

            return File(pdfBytes, "application/pdf", $"{fileName}.pdf");
        }


        protected FileResult ExportToExcel<T>(
            IEnumerable<T> data,
            string templateName,
            Action<IXLWorksheet, int, T> fillRowAction)
        {
            // ===== Get template path ===== 
            string templatePath = Path.Combine(ExcelTemplateFolder, $"{templateName}.xlsx");

            if (!System.IO.File.Exists(templatePath))
                throw new FileNotFoundException($"Template file '{templatePath}' not found.");

            using var templateStream = System.IO.File.OpenRead(templatePath);
            using var workbook = new XLWorkbook(templateStream);
            var worksheet = workbook.Worksheet(1);

            // ===== Fill Data =====
            int row = 3; // starting row
            foreach (var item in data)
            {
                fillRowAction(worksheet, row, item);
                row++;
            }

            // ===== Auto-fit columns & align =====
            worksheet.Columns().AdjustToContents();
            var usedRange = worksheet.RangeUsed();
            if (usedRange != null)
            {
                usedRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                usedRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(
                content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{templateName}.xlsx"
            );
        }
    }
}
