using Academy.Model.Dto.Session;
using Academy.Model.Dto.User;
using Academy.Services;
using Academy.Shared.Constant;
using Academy.Shared.Extension;

namespace Academy.MVC.DataSeeder
{
    public static class DatabaseSeeder
    {
        public static async Task SeedDefaultUserAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();

            // Check if user exists
            var existingUser = await service.UserService.FindByUserName(DefaultUserData.UserName);
            if (existingUser.HasData())
                return;

            var user = new UserDto
            {
                FullName = DefaultUserData.FullName,
                Email = DefaultUserData.Email,
                Password = DefaultUserData.Password,
                PasswordText = DefaultUserData.PasswordText,
                UserName = DefaultUserData.UserName,
                UserType = (int)UserTypeEnum.Admin,
                UserContextId = 0,
                IsActive = true
            };
            var saveUserResult = await service.UserService.Insert(user);

        }
    }

}
