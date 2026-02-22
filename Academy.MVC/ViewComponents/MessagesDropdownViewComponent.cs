using Academy.MVC.Models;
using Academy.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Academy.MVC.ViewComponents
{
    public class MessagesDropdownViewComponent : ViewComponent
    {
        private readonly IRepositoryWrapper _repository;

        public MessagesDropdownViewComponent(IRepositoryWrapper repository)
        {
            _repository = repository;
        }

        public async Task<IViewComponentResult> InvokeAsync(bool loadConversations = false)
        {
            var model = new MessagesDropdownViewModel();

            // Get current user ID
            var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out var currentUserId))
            {
                if (loadConversations)
                {
                    // Fetch conversations
                    var conversationsResult = await _repository.ChatMessageRepository.GetConversations(currentUserId);
                    if (conversationsResult.Data != null)
                    {
                        // Map to ChatConversationViewModel
                        model.Conversations = conversationsResult.Data.Select(c => new ChatConversationViewModel
                        {
                            ConversationUserId = c.ConversationUserId,
                            ContactName = c.ContactName,
                            LastMessageText = c.LastMessageText,
                            LastMessageDate = c.LastMessageDate,
                            UnreadCount = c.UnreadCount,
                            TimeAgo = GetTimeAgo(c.LastMessageDate)
                        }).ToList();
                    }
                }

                // Always fetch total unread count for the badge
                var unreadConversationsResult = await _repository.ChatMessageRepository.GetConversations(currentUserId);
                model.UnreadMessagesCount = unreadConversationsResult.Data?.Sum(c => c.UnreadCount) ?? 0;
            }

            return View(model);
        }

        private string GetTimeAgo(DateTime sendDate)
        {
            var timeSpan = DateTime.UtcNow - sendDate;
            if (timeSpan.TotalMinutes < 1) return "Just now";
            if (timeSpan.TotalMinutes < 60) return $"{(int)timeSpan.TotalMinutes} min ago";
            if (timeSpan.TotalHours < 24) return $"{(int)timeSpan.TotalHours} hours ago";
            return $"{(int)timeSpan.TotalDays} days ago";
        }
    }
}