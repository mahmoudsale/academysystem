using Academy.Model.Dto.Notification;
using Academy.Model.Dto.NotificationsModel;
using Academy.Model.Dto.Session;
using Academy.Model.Dto.User;
using Academy.MVC.NotificationManager;
using Academy.Services;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace Academy.MVC.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IServiceWrapper service;
        private readonly IMessageService messageService;

        public AccountController(IServiceWrapper service, IMessageService messageService)
        {
            this.service = service;
            this.messageService = messageService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(UserLoginDto dto, string? returnUrl = null)
        {

            if (!ModelState.IsValid)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View(dto);
            }
            var result = await service.UserService.Login(dto);
            if (result == null || !result.Success || result.Data == null)
            {
                ModelState.AddModelError("", localizer.GetLocalizedString("InCorrectUserName"));
                ViewData["ReturnUrl"] = returnUrl;
                return View(dto);
            }
            if (!result.Data.IsActive)
            {
                ModelState.AddModelError("", localizer.GetLocalizedString("UserIsInActive"));
                ViewData["ReturnUrl"] = returnUrl;
                return View(dto);
            }
            var user = result.Data;
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.GivenName, user.FullName),
                new Claim("UserContextId", user.UserContextId.ToString()),
                new Claim("UserType", user.UserType.ToString()),
                new Claim("Phone", user.PhoneNumber.ToString()),

            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            int expiresInMinutes = 60;
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(expiresInMinutes) // Set expiration as needed
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        public async Task<IActionResult> AddAccount(int Id, int Type)
        {
            if (Type == (int)UserTypeEnum.Teacher)
            {
                if (CanAddAccount(Id))
                {
                    var obj = await service.TeacherService.FindById(Id);
                    var user = await service.UserService.FindByUserName(obj.Data.Email);
                    if (user.HasData())
                    {
                        return Json(new { success = false, message = localizer.GetLocalizedString("ALreadyHasuser") });
                    }
                    else
                    {
                        return PartialView("_AddAccount", new AddAccountDto { Id = obj.Data.Id, Type = (int)UserTypeEnum.Teacher });
                    }
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotAddAccount") });
                }
            }
            if (Type == (int)UserTypeEnum.Student)
            {
                var obj = await service.StudentService.FindById(Id);
                var user = await service.UserService.FindByUserName(obj.Data.Email);
                if (user.HasData())
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("ALreadyHasuser") });
                }
                else
                {
                    return PartialView("_AddAccount", new AddAccountDto { Id = obj.Data.Id, Type = (int)UserTypeEnum.Student });
                }
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("Undefinedtype") });
            }

        }
        private bool CanAddAccount(int teacherId)
        {
            return true;
        }

        [HttpPost]
        public async Task<IActionResult> AddAccount(AddAccountDto addAccountDto)
        {
            dynamic dto = null;

            // 1️⃣ Load Teacher OR Student
            if (addAccountDto.Type == (int)UserTypeEnum.Teacher)
            {
                var teacher = await service.TeacherService.FindById(addAccountDto.Id);
                if (!teacher.HasData())
                    return Json(new { success = false, message = localizer.GetLocalizedString("Failed To Create Account") });

                dto = teacher.Data;
            }
            else
            {
                var student = await service.StudentService.FindById(addAccountDto.Id);
                if (!student.HasData())
                    return Json(new { success = false, message = localizer.GetLocalizedString("Failed To Find Student") });

                dto = student.Data;
            }

            // 2️⃣ Create the user
            var user = new UserDto
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = "123",
                PasswordText = "123",
                UserName = dto.Email,
                UserType = addAccountDto.Type,
                UserContextId = dto.Id,
                IsActive = true
            };

            var saveUserResult = await service.UserService.Insert(user);

            if (!saveUserResult.Success)
                return Json(new { success = false, message = localizer.GetLocalizedString("Failed To Create Account") });
            string loginLink = Url.Action("Login", "Account", null, Request.Scheme);
            // 3️⃣ Run notification in background
            _ = SendNewUserCreatedInBackground(dto.Id, addAccountDto.Type, loginLink);

            return Json(new { success = true, message = localizer.GetLocalizedString("Account Created Successfully") });
        }

        protected Task SendNewUserCreatedInBackground(int userContextId, int type, string loginLink)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var scopedService = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var notificationManager = scope.ServiceProvider.GetRequiredService<INotificationManager>();

                    dynamic dto = null;

                    if (type == (int)UserTypeEnum.Teacher)
                    {
                        var teacher = await scopedService.TeacherService.FindById(userContextId);
                        if (!teacher.HasData()) return;

                        dto = teacher.Data;
                    }
                    else
                    {
                        var student = await scopedService.StudentService.FindById(userContextId);
                        if (!student.HasData()) return;

                        dto = student.Data;
                    }



                    await notificationManager.SendAsync(
                        new NotificationDto
                        {
                            Title = EmailMessageTitle.NewUserCreated,
                            RecipientUserId = $"{dto.Email},{dto.Email}",
                            RecipientUserPhone = dto.Phone,
                            TemplateName = EmailMessageTemplate.NewUserCreated
                        },
                        new NewUserCreated
                        {
                            Fullname = dto.FullName,
                            UserEmail = dto.Email,
                            UserName = dto.Email,
                            Password = DefaultUserData.Password,
                            LoginLink = loginLink
                        },
                        new NewUserCreatedWhatsApp
                        {
                            Fullname = dto.FullName,
                            UserEmail = dto.Email,
                            UserName = dto.Email,
                            Password = DefaultUserData.Password,
                            LoginLink = loginLink
                        },
                        dto.Language == Languages.Arabic
                            ? Shared.Constant.Languages.Arabic
                            : Shared.Constant.Languages.English
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending user created notification: {ex.Message}");
                }
            });
        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ForgotPassword()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var user = await service.UserService.FindByUserName(dto.Email);
            if (!user.HasData())
            {
                // Don't reveal if email exists or not for security
                ModelState.AddModelError("", localizer.GetLocalizedString("IfEmailExists"));
                return View(dto);
            }

            // Generate reset token
            var resetToken = Guid.NewGuid().ToString();
            var resetLink = Url.Action("ResetPassword", "Account", new { token = resetToken, email = dto.Email }, Request.Scheme);

            // Save reset token to database with expiry (24 hours)
            var tokenDto = new PasswordResetTokenDto
            {
                Token = resetToken,
                UserId = user.Data.Id,
                ExpiryDate = DateTime.UtcNow.AddHours(24),
                IsUsed = false,
                CreatedDate = DateTime.UtcNow
            };
            await service.UserService.SavePasswordResetToken(tokenDto);

            // Send email in background
            _ = SendPasswordResetEmailInBackground(user.Data, resetLink);

            return RedirectToAction("ForgotPasswordConfirmation");
        }

        protected Task SendPasswordResetEmailInBackground(UserResponseDto user, string resetLink)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var scopedService = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var notificationManager = scope.ServiceProvider.GetRequiredService<INotificationManager>();

                    await notificationManager.SendAsync<PasswordResetEmail, PasswordResetEmail>(
                        new NotificationDto
                        {
                            Title = "PasswordReset",
                            RecipientUserId = $"{user.Email},{user.Email}",
                            RecipientUserPhone = "", // No phone for password reset
                            TemplateName = "PasswordReset"
                        },
                        new PasswordResetEmail
                        {
                            Fullname = user.FullName,
                            ResetLink = resetLink
                        },
                        new PasswordResetEmail(), // Dummy WhatsApp model
                        Shared.Constant.Languages.English
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending password reset email: {ex.Message}");
                }
            });
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", localizer.GetLocalizedString("InvalidResetLink"));
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordDto
            {
                Token = token,
                Email = email
            };

            return View(model);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Validate token from database
            var tokenResult = await service.UserService.GetValidPasswordResetToken(dto.Token, dto.Email);
            if (!tokenResult.HasData() || tokenResult.Data.IsUsed || tokenResult.Data.ExpiryDate < DateTime.UtcNow)
            {
                ModelState.AddModelError("", localizer.GetLocalizedString("InvalidOrExpiredToken"));
                return View(dto);
            }

            var user = await service.UserService.FindByUserName(dto.Email);
            if (!user.HasData())
            {
                ModelState.AddModelError("", localizer.GetLocalizedString("UserNotFound"));
                return View(dto);
            }

            // Update password
            var userDto = new UserDto
            {
                Id = user.Data.Id,
                Password = dto.NewPassword,// BCrypt.Net.BCrypt.HashPassword(dto.NewPassword),
                PasswordText = dto.NewPassword
            };

            var updateResult = await service.UserService.Update(userDto);
            if (!updateResult.Success)
            {
                ModelState.AddModelError("", localizer.GetLocalizedString("PasswordUpdateFailed"));
                return View(dto);
            }

            // Mark token as used
            tokenResult.Data.IsUsed = true;
            await service.UserService.SavePasswordResetToken(tokenResult.Data);

            ModelState.AddModelError("", localizer.GetLocalizedString("PasswordResetSuccess"));
            return View(dto);
        }
    }
}
