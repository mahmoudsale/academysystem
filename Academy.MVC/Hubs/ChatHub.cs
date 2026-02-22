using Academy.Model.Dto.Message;
using Academy.Repository.Interface;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Academy.MVC.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IRepositoryWrapper _repository;

        public ChatHub(IRepositoryWrapper repository)
        {
            _repository = repository;
        }

        public async Task SendMessage(string toUserId, string message)
        {
            var fromUserId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(fromUserId))
            {
                return; // User not authenticated
            }

            // Save message to database
            var chatMessage = new ChatMessageDto
            {
                FromUser = int.Parse(fromUserId),
                ToUser = int.Parse(toUserId),
                MessageText = message,
                SendDate = DateTime.UtcNow,
                IsRead = false
            };

            await _repository.ChatMessageRepository.Insert(chatMessage);

            // Send to receiver only (sender displays locally)
            await Clients.User(fromUserId).SendAsync("ReceiveInternalChatMessage", fromUserId, message, chatMessage.SendDate);
            await Clients.User(toUserId).SendAsync("ReceiveInternalChatMessage", fromUserId, message, chatMessage.SendDate);
        }

        public async Task LoadMessages(string withUserId)
        {
            try
            {
                var currentUserId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                {
                    try
                    {
                        await Clients.Caller.SendAsync("Error", "User not authenticated");
                    }
                    catch
                    {
                        // Ignore
                    }
                    return;
                }

                if (!int.TryParse(currentUserId, out var currentUserInt) || !int.TryParse(withUserId, out var withUserInt))
                {
                    try
                    {
                        await Clients.Caller.SendAsync("Error", "Invalid user ID");
                    }
                    catch
                    {
                        // Ignore
                    }
                    return;
                }

                var searchDto = new ChatMessageSearchDto
                {
                    FromUser = currentUserInt,
                    ToUser = withUserInt,
                    PageNumber = 1,
                    PageSize = 10000
                };

                var conversation1 = await _repository.ChatMessageRepository.GetAll(searchDto);

                searchDto = new ChatMessageSearchDto
                {
                    FromUser = withUserInt,
                    ToUser = currentUserInt,
                    PageNumber = 1,
                    PageSize = 10000
                };

                var conversation2 = await _repository.ChatMessageRepository.GetAll(searchDto);

                var allMessages = conversation1.Data.Concat(conversation2.Data).OrderBy(m => m.SendDate);

                try
                {
                    await Clients.Caller.SendAsync("LoadMessageHistory", allMessages);
                }
                catch
                {
                    // Ignore if sending fails
                }
            }
            catch (Exception ex)
            {
                // Log the exception here if logging is available
                try
                {
                    await Clients.Caller.SendAsync("Error", "Failed to load messages: " + ex.Message);
                }
                catch
                {
                    // Ignore if sending error fails
                }
            }
        }
    }
}