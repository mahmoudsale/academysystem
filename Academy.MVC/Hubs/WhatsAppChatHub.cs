using Academy.Model.Dto.WhatsApp;
using Academy.Repository.Interface;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Academy.MVC.Hubs
{
    public class WhatsAppChatHub : Hub
    {
        private readonly IRepositoryWrapper _repository;

        public WhatsAppChatHub(IRepositoryWrapper repository)
        {
            _repository = repository;
        }

        // Load conversation messages
        public async Task LoadConversation(int conversationId)
        {
            try
            {
                var messages = await _repository.WhatsAppChatMessageRepository.GetMessages(conversationId);
                if (messages == null || messages.Data == null)
                {
                    await Clients.Caller.SendAsync("Error", "Failed to load conversation messages");
                    return;
                }
                await Clients.Caller.SendAsync("LoadConversationMessages", messages.Data);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "An error occurred while loading conversation messages");
            }
        }

        // Send outgoing message
        public async Task SendMessage(int conversationId, string messageText, string phoneNumber)
        {
            try
            {
                // Get current user ID from claims
                var userIdClaim = Context.User.FindFirst(ClaimTypes.NameIdentifier);
                var userPhoneClaim = Context.User.FindFirst("Phone");
                if (userIdClaim == null)
                {
                    await Clients.Caller.SendAsync("Error", "User not authenticated");
                    return;
                }
                int fromUserId = int.Parse(userIdClaim.Value);

                // Create message DTO
                var messageDto = new WhatsAppMessageDto
                {
                    ConversationId = conversationId,
                    FromUserId = fromUserId,
                    ToPhoneNumber = phoneNumber,
                    PhoneNumber = userPhoneClaim.Value,
                    MessageText = messageText,
                    Direction = "OUT",
                    SendDate = DateTime.UtcNow,
                    IsRead = true,
                    MessageStatus = "Pending"
                };

                // Save to database
                var savedMessage = await _repository.WhatsAppChatMessageRepository.Insert(messageDto);

                // Update status to Sent after saving
                savedMessage.MessageStatus = "Sent";

                // Broadcast to all clients in this conversation (including sender)
                await Clients.Group($"conversation_{conversationId}").SendAsync("ReceiveWhatsAppMessage", savedMessage);

                // TODO: Implement WhatsApp API call to actually send the message
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "Failed to send message");
            }
        }

        // Handle incoming message from webhook (called by controller)
        public async Task ReceiveIncomingMessage(WhatsAppMessageDto message)
        {
            try
            {
                if (message == null)
                {
                    return; // Silently ignore null messages
                }
                // Save message (already saved by webhook, but ensure)
                // Broadcast to clients
                await Clients.Group($"conversation_{message.ConversationId}").SendAsync("ReceiveWhatsAppMessage", message);
            }
            catch (Exception ex)
            {
                // Log error but don't send to client since this is server-initiated
            }
        }

        // Join conversation group
        public async Task JoinConversation(int conversationId)
        {
            try
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"conversation_{conversationId}");
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "Failed to join conversation");
            }
        }

        // Leave conversation group
        public async Task LeaveConversation(int conversationId)
        {
            try
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"conversation_{conversationId}");
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "Failed to leave conversation");
            }
        }

        // Get conversations list
        public async Task GetConversations()
        {
            try
            {
                var conversations = await _repository.WhatsAppChatMessageRepository.GetConversations();
                if (conversations == null || conversations.Data == null)
                {
                    await Clients.Caller.SendAsync("Error", "Failed to retrieve conversations");
                    return;
                }
                await Clients.Caller.SendAsync("ConversationsList", conversations.Data);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "An error occurred while retrieving conversations");
            }
        }

        // Mark conversation as read
        public async Task MarkAsRead(int conversationId)
        {
            try
            {
                await _repository.WhatsAppChatMessageRepository.MarkAsRead(conversationId);
                // Notify other clients that conversation was read
                await Clients.OthersInGroup($"conversation_{conversationId}").SendAsync("ConversationRead", conversationId);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", "Failed to mark conversation as read");
            }
        }
    }
}