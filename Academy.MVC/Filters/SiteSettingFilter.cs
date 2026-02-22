using Academy.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Academy.MVC.Filters
{
    public class SiteSettingFilter : IAsyncActionFilter
    {
        private readonly IServiceWrapper serviceWrapper;

        public SiteSettingFilter(IServiceWrapper serviceWrapper)
        {
            this.serviceWrapper = serviceWrapper;
        }


        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var controller = context.Controller as Controller;
            if (controller != null)
            {
                //var response = await serviceWrapper.SiteSettingService.Get();
                var response = Academy.Model.GlobalSiteSettings.Settings;

                controller.ViewBag.SiteSetting = response;

            }

            await next();
        }
    }

}
