// Global Chat JavaScript - Single SignalR Connection
let globalChatConnection = null;
let globalSelectedUserId = null;
const globalCurrentUserId = "@ViewBag.CurrentUser?.Id";

// Global function to open chat UI (modal or panel)
window.openChatUI = function () {
    // Check for Bootstrap modal first
    const chatModal = document.getElementById('chatModal');
    if (chatModal) {
        // Use Bootstrap 5 modal API
        const modal = new bootstrap.Modal(chatModal);
        modal.show();
        return;
    }

    // Fallback to chat panel/window
    const chatWindow = document.getElementById('chatWindow');
    if (chatWindow) {
        chatWindow.style.display = 'block'; // or 'flex' depending on CSS
    }
};

// Global function to close chat UI (modal or panel)
window.closeChatUI = function () {
    // Check for Bootstrap modal first
    const chatModal = document.getElementById('chatModal');
    if (chatModal) {
        // Use Bootstrap 5 modal API
        const modal = bootstrap.Modal.getInstance(chatModal);
        if (modal) {
            modal.hide();
        }
        return;
    }

    // Fallback to chat panel/window
    const chatWindow = document.getElementById('chatWindow');
    if (chatWindow) {
        chatWindow.style.display = 'none';
    }
};

// Legacy function for backward compatibility
window.showChatModal = window.openChatUI;

// Global function to open WhatsApp conversation
window.openWhatsAppConversation = function (conversationId, phone) {
    // Navigate to WhatsApp chat page with conversation ID and phone
    let url = `/Home/WhatsAppChat?conversationId=${conversationId}`;
    if (phone) url += `&phonenumber=${phone}`;
    window.location.href = url;
};

// Global function to initialize chat connection (call once per page load)
window.initializeGlobalChat = function () {
    if (globalChatConnection) return; // Prevent multiple initializations

    globalChatConnection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .build();

    // Handle incoming messages
    globalChatConnection.on("ReceiveInternalChatMessage", (fromUserId, message, sendDate) => {
        alert(message);
/*        if (globalSelectedUserId && (fromUserId == globalSelectedUserId || fromUserId == globalCurrentUserId)) {*/
            displayChatMessage(fromUserId, message, new Date(sendDate));
        //}
    });

    // Handle message history loading
    globalChatConnection.on("LoadMessageHistory", (messages) => {
        console.log(messages);
        const chatMessages = document.getElementById("chatMessages");
        if (chatMessages) {
            chatMessages.innerHTML = "";
            messages.forEach(msg => {
                displayChatMessage(msg.fromUser, msg.messageText, new Date(msg.sendDate));
            });
        }
    });

    // Handle errors from server
    globalChatConnection.on("Error", (message) => {
        console.error("Chat error:", message);
        // Show error in UI if possible
        const errorElement = document.getElementById("chatError");
        if (errorElement) {
            errorElement.textContent = message;
            errorElement.style.display = "block";
        } else {
            alert("Chat error: " + message);
        }

        // WhatsApp messages dropdown click handler for lazy loading
        const whatsappMessagesDropdown = document.getElementById('whatsappMessagesDropdown');
        if (whatsappMessagesDropdown) {
            whatsappMessagesDropdown.addEventListener('click', function () {
                const menu = document.getElementById('whatsappMessagesDropdownMenu');
                if (menu && menu.innerHTML.trim() === '') { // Only load if empty
                    fetch('/Home/LoadWhatsAppMessagesDropdown')
                        .then(response => response.text())
                        .then(html => {
                            // Parse the HTML and extract the menu content
                            const parser = new DOMParser();
                            const doc = parser.parseFromString(html, 'text/html');
                            const newMenu = doc.getElementById('whatsappMessagesDropdownMenu');
                            if (newMenu) {
                                menu.innerHTML = newMenu.innerHTML;
                                // Add click handlers for WhatsApp conversation items
                                menu.querySelectorAll('.whatsapp-conversation-item').forEach(item => {
                                    item.addEventListener('click', function (e) {
                                        e.preventDefault();
                                        const conversationId = this.getAttribute('data-conversation-id');
                                        const phone = this.getAttribute('data-phone');
                                        window.openWhatsAppConversation(conversationId, phone);
                                    });
                                });
                            }
                        })
                        .catch(err => console.error('Error loading WhatsApp messages:', err));
                }
            });
        }
    });

    // Start the connection
    globalChatConnection.start()
        .then(() => {
            console.log("Connected to chat hub");
        })
        .catch(err => {
            console.error("Error connecting to chat hub:", err);
        });
};

// Global function to select chat user (works for modal and page)
window.selectChatUser = function (userId, userName) {
    // Parse userId as integer
    const parsedUserId = parseInt(userId, 10);
    if (isNaN(parsedUserId)) {
        console.error("Invalid userId:", userId);
        return;
    }

    globalSelectedUserId = parsedUserId.toString(); // Keep as string for JS consistency

    // Open the chat UI first (modal or panel)
    window.openChatUI();

    // Update modal title if exists
    const modalTitle = document.getElementById("chatUserTitle");
    if (modalTitle) {
        modalTitle.textContent = `Chat with ${userName}`;
    }

    // Update page title if exists
    const pageTitle = document.getElementById("chatTitle");
    if (pageTitle) {
        pageTitle.textContent = `Chat with ${userName}`;
    }

    // Show input group if exists
    const inputGroup = document.getElementById("chatInputGroup");
    if (inputGroup) {
        inputGroup.style.display = "flex";
    }

    // Load message history only if connection is started
    if (globalChatConnection && globalChatConnection.state === signalR.HubConnectionState.Connected) {
        globalChatConnection.invoke("LoadMessages", globalSelectedUserId)
            .catch(err => console.error("Error invoking LoadMessages:", err));
    } else {
        console.warn("Chat connection not ready, cannot load messages");
    }
};

// Global function to display chat message
window.displayChatMessage = function (fromUserId, message, sendDate) {
    const chatMessages = document.getElementById("chatMessages");
    if (!chatMessages) return;

    const messageElement = document.createElement("div");
    const isCurrentUser = fromUserId == globalCurrentUserId;

    messageElement.className = `message mb-2 ${isCurrentUser ? 'text-end' : 'text-start'}`;
    messageElement.innerHTML = `
        <div class="d-inline-block p-2 rounded ${isCurrentUser ? 'bg-primary text-white' : 'bg-light'}">
            <div>${message}</div>
            <small class="${isCurrentUser ? 'text-light' : 'text-muted'}">${sendDate.toLocaleTimeString()}</small>
        </div>
    `;

    chatMessages.appendChild(messageElement);
    chatMessages.scrollTop = chatMessages.scrollHeight;
};

// Global function to send message
window.sendChatMessage = function () {
    const messageInput = document.getElementById("chatMessageInput");
    if (!messageInput) return;

    const message = messageInput.value.trim();
    if (message && globalSelectedUserId && globalChatConnection && globalChatConnection.state === signalR.HubConnectionState.Connected) {
        globalChatConnection.invoke("SendMessage", globalSelectedUserId, message)
            .catch(err => console.error("Error sending message:", err));
        messageInput.value = "";
    }
};

// Initialize on DOM ready
document.addEventListener('DOMContentLoaded', function () {
    // Initialize global chat connection
    window.initializeGlobalChat();

    // User selection for modal
    document.querySelectorAll('.chat-user-item').forEach(item => {
        item.addEventListener('click', function (e) {
            e.preventDefault();
            const userId = this.getAttribute('data-user-id');
            const userName = this.getAttribute('data-user-name');
            window.selectChatUser(userId, userName);
        });
    });

    // Close chat UI
    const closeButton = document.querySelector('.close-chat');
    if (closeButton) {
        closeButton.addEventListener('click', window.closeChatUI);
    }

    // Send message button
    const sendButton = document.getElementById("chatSendButton");
    if (sendButton) {
        sendButton.addEventListener("click", window.sendChatMessage);
    }

    // Enter key for message input
    const messageInput = document.getElementById("chatMessageInput");
    if (messageInput) {
        messageInput.addEventListener("keypress", (e) => {
            if (e.key === "Enter") {
                window.sendChatMessage();
            }
        });
    }

    // Messages dropdown click handler for lazy loading
    const messagesDropdown = document.getElementById('messagesDropdown');
    if (messagesDropdown) {
        messagesDropdown.addEventListener('click', function () {
            const menu = document.getElementById('messagesDropdownMenu');
            /*if (menu && menu.innerHTML.trim() === '') { // Only load if empty*/
            fetch('/Home/LoadMessagesDropdown')
                .then(response => response.text())
                .then(html => {
                    // Parse the HTML and extract the menu content
                    const parser = new DOMParser();
                    const doc = parser.parseFromString(html, 'text/html');
                    const newMenu = doc.getElementById('messagesDropdownMenu');
                    if (newMenu) {
                        menu.innerHTML = newMenu.innerHTML;
                    }
                })
                .catch(err => console.error('Error loading messages:', err));
            //}
        });
    }
});