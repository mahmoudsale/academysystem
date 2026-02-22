using Academy.MVC.Models;
using Academy.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.ViewComponents
{
    public class WhatsAppMessagesDropdownViewComponent : ViewComponent
    {
        private readonly IRepositoryWrapper _repository;

        public WhatsAppMessagesDropdownViewComponent(IRepositoryWrapper repository)
        {
            _repository = repository;
        }

        public async Task<IViewComponentResult> InvokeAsync(bool loadConversations = false)
        {
            var model = new WhatsAppMessagesDropdownViewModel();

            if (loadConversations)
            {
                // Fetch recent conversations
                var conversationsResult = await _repository.WhatsAppChatMessageRepository.GetConversations();
                if (conversationsResult.Data != null)
                {
                    model.Conversations = conversationsResult.Data.Take(10).ToList(); // Show last 10 conversations
                }
            }

            // Always fetch total unread count for the badge
            var allConversations = await _repository.WhatsAppChatMessageRepository.GetConversations();
            model.UnreadMessagesCount = allConversations.Data?.Sum(c => c.UnreadCount) ?? 0;

            return View(model);
        }
    }
}