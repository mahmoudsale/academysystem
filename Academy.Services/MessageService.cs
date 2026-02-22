using Academy.Model.Dto.Message;
using Academy.Model.Dto.SiteSetting;
using Academy.Repository.Interface;
using System.Net;
using System.Net.Mail;
using System.Text.Json;

namespace Academy.Services
{
    public class MessageService : IMessageService
    {
        private readonly IRepositoryWrapper _repositoryWrapper;
        private readonly WhatsAppBusinessApiService _whatsAppApiService;

        public MessageService(
            IRepositoryWrapper repositoryWrapper,
            WhatsAppBusinessApiService whatsAppApiService)
        {
            _repositoryWrapper = repositoryWrapper;
            _whatsAppApiService = whatsAppApiService;
        }
        //public async Task SendEmailAsync(string recipientUserId, string title, string message, SiteSettingDto siteSettingDto)
        //{
        //    try
        //    {
        //        string networkLogin = siteSettingDto.SenderEmailAddress;
        //        string networkPassword = ApiAppSettings.AppSettings.EmailSenderPassword;
        //        string senderName = "The MOD team";

        //        try
        //        {
        //            MailAddress to = new MailAddress(recipientUserId);
        //            var from = new MailAddress(networkLogin, senderName);
        //            var mail = new MailMessage(from, to)
        //            {
        //                Subject = title,
        //                Body = message,
        //                IsBodyHtml = true,
        //                From = from,
        //                BodyEncoding = Encoding.UTF8,
        //                SubjectEncoding = Encoding.UTF8
        //            };
        //            using var client = new SmtpClient
        //            {
        //                Host = siteSettingDto.SenderEmailPassword,
        //                Port = 587,
        //                Credentials = new NetworkCredential(networkLogin, networkPassword),
        //                EnableSsl = true
        //            };
        //            await client.SendMailAsync(mail);
        //        }
        //        catch (Exception e)
        //        {
        //            e.WriteExceptions();
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        e.WriteExceptions();
        //    }
        //}

        public async Task<bool> SendEmailAsync(string To, string Subject, string message, SiteSettingDto siteSettingDto)
        {
            if (string.IsNullOrEmpty(To))
            {
                return await Task.FromResult(true);
            }

            //return Task.Run(() =>
            //{
            try
            {
                using (var msg = new MailMessage())
                {
                    msg.Sender = new MailAddress(siteSettingDto.SenderEmailAddress);
                    msg.From = new MailAddress(siteSettingDto.SenderEmailAddress);
                    msg.Subject = Subject;
                    msg.Body = message;
                    msg.IsBodyHtml = true;
                    msg.To.Add(To);

                    using (var client = new SmtpClient(siteSettingDto.SenderEmailSmtpServer, siteSettingDto.SmtpPortNumber.Value))
                    {
                        client.EnableSsl = true;
                        client.UseDefaultCredentials = false;
                        client.Credentials = new NetworkCredential(
                            siteSettingDto.SenderEmailAddress,
                            siteSettingDto.SenderEmailPassword
                        );
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;

                        if (siteSettingDto.IsEmailMessageEnabled)
                        {
                            await client.SendMailAsync(msg); // ✅ Correct async method
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                // You can log this error using your logging service
                Console.WriteLine($"Email sending failed: {ex.Message}");
                return false;
            }
            //});

        }

        public async Task<bool> SendWhatsAppMessageAsync(string toPhoneNumber, string message, SiteSettingDto siteSettingDto)
        {
            try
            {
                if (string.IsNullOrEmpty(toPhoneNumber) || string.IsNullOrEmpty(message))
                {
                    return false;
                }

                // Only send if WhatsApp is enabled
                if (!siteSettingDto.IsWhatsAppEnabled)
                {
                    return false;
                }

                // Create WhatsApp message DTO
                var whatsappMessage = new WhatsappMessageDto
                {
                    To = toPhoneNumber,
                    From = siteSettingDto.WhatsAppSenderPhoneNumber ?? "",
                    SendDate = DateTime.UtcNow,
                    SentMessage = message,
                    TemplateName = string.Empty,
                    Status = "pending",
                    Type = "automatic",
                    IsRead = false
                };


                try
                {
                    // Send message via WhatsApp Business API
                    var apiResponse = await _whatsAppApiService.SendMessageAsync(toPhoneNumber, message);

                    if (apiResponse.Success)
                    {
                        whatsappMessage.Status = "sent";
                        whatsappMessage.ResultObject = JsonSerializer.Serialize(new
                        {
                            success = true,
                            messageId = apiResponse.Messages[0].Id,
                            apiResponse = apiResponse
                        });
                    }
                    else
                    {
                        whatsappMessage.Status = "failed";
                        whatsappMessage.ResultObject = JsonSerializer.Serialize(new
                        {
                            success = false,
                            error = apiResponse.Error,
                            apiResponse = apiResponse
                        });
                        return false;
                    }

                    await _repositoryWrapper.WhatsappMessageRepository.Insert(whatsappMessage);
                    return apiResponse.Success;
                }
                catch (Exception sendEx)
                {
                    // Update status to failed if sending fails
                    whatsappMessage.Status = "failed";
                    whatsappMessage.ResultObject = JsonSerializer.Serialize(new { success = false, error = sendEx.Message });
                    await _repositoryWrapper.WhatsappMessageRepository.Insert(whatsappMessage);
                    return false;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"WhatsApp message sending failed: {ex.Message}");
                return false;
            }
        }

    }
}
