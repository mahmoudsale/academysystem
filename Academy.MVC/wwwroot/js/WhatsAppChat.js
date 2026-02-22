let whatsappConnection;
let currentConversationId = null;
let currentPhone = null;
let conversations = [];

// Initialize SignalR connection
async function initializeWhatsAppChat() {
    whatsappConnection = new signalR.HubConnectionBuilder()
        .withUrl("/whatsappChatHub")
        .build();

    // Handle conversations list
    whatsappConnection.on("ConversationsList", (conversations) => {
        displayConversations(conversations);
    });

    // Handle conversation messages
    whatsappConnection.on("LoadConversationMessages", (messages) => {
        displayMessages(messages);
    });

    // Handle new messages
    whatsappConnection.on("ReceiveMessage", (message) => {
        if (message.conversationId === currentConversationId) {
            appendMessage(message);
        }
        // Update conversation in list
        updateConversationInList(message);
    });

    // Handle errors
    whatsappConnection.on("Error", (message) => {
        console.error("WhatsApp error:", message);
        alert("Error: " + message);
    });

    try {
        await whatsappConnection.start();
        console.log("Connected to WhatsApp chat hub");

        // Load conversations
        loadConversations();
    } catch (err) {
        console.error("Error connecting to WhatsApp chat hub:", err);
    }

}

// Load conversations
function loadConversations() {
    if (whatsappConnection && whatsappConnection.state === signalR.HubConnectionState.Connected) {
        whatsappConnection.invoke("GetConversations").catch(err => console.error(err));
    }
}

// Display conversations
function displayConversations(convs) {
    conversations = convs; // Store globally
    const container = document.getElementById('conversationsList');
    container.innerHTML = '';

    if (convs.length === 0) {
        container.innerHTML = '<div class="text-center text-muted p-3">No conversations</div>';
        return;
    }

    convs.forEach(conv => {
        const convElement = document.createElement('div');
        convElement.className = 'conversation-item';
        convElement.onclick = () => selectConversation(conv.conversationId);
        convElement.innerHTML = `
            <div class="conversation-content">
                <div class="contact-name">${conv.contactName}</div>
                <div class="last-message">${conv.lastMessage || 'No messages'}</div>
                <div class="conversation-time">${new Date(conv.lastMessageDate).toLocaleTimeString()}</div>
                ${conv.unreadCount > 0 ? `<span class="unread-badge">${conv.unreadCount}</span>` : ''}
            </div>
        `;

        container.appendChild(convElement);
    });

    // Check for conversationId in URL and select it
    const urlParams = new URLSearchParams(window.location.search);
    const conversationId = urlParams.get('conversationId');
    const phonenumber = urlParams.get('phonenumber');
    if (conversationId) {
        selectConversation(conversationId);
        const conv = conversations.find(c => c.conversationId == conversationId);
        if (conv) {
            document.getElementById('contactName').textContent = conv.contactName;
            document.getElementById('contactPhone').textContent = conv.phoneNumber || phonenumber || '';
        }
    }
}

// Select conversation
function selectConversation(conversationId) {
    // Leave previous conversation group if any
    if (currentConversationId && whatsappConnection) {
        whatsappConnection.invoke("LeaveConversation", currentConversationId).catch(err => console.error(err));
    }

    currentConversationId = conversationId;

    // Join new conversation group
    if (whatsappConnection) {
        whatsappConnection.invoke("JoinConversation", conversationId).catch(err => console.error(err));
    }

    // Load messages
    if (whatsappConnection) {
        whatsappConnection.invoke("LoadConversation", conversationId).catch(err => console.error(err));
    }

    // Update UI
    document.getElementById('chatHeader').style.display = 'block';
    document.getElementById('messageInputArea').style.display = 'flex';
    document.getElementById('chatMessages').innerHTML = '<div class="text-center p-3">Loading messages...</div>';

    // Set contact info
    const conv = conversations.find(c => c.conversationId == conversationId);
    if (conv) { 
        currentPhone = conv.phoneNumber;
        document.getElementById('contactName').textContent = conv.contactName;
        document.getElementById('contactPhone').textContent = conv.phoneNumber || '';
    }
}

// Display messages
function displayMessages(messages) {
    const container = document.getElementById('chatMessages');
    container.innerHTML = '';

    if (messages.length === 0) {
        container.innerHTML = '<div class="text-center text-muted p-3">No messages in this conversation</div>';
        return;
    }

    messages.forEach(msg => {
        appendMessage(msg);
    });

    // Scroll to bottom
    container.scrollTop = container.scrollHeight;
}

// Append message to chat
function appendMessage(message) {
    const container = document.getElementById('chatMessages');
    const messageElement = document.createElement('div');

    const isOutgoing = message.direction === 'OUT';
    console.log(message.directio);
    messageElement.className = `message ${isOutgoing ? 'incoming' : 'outgoing'}`;

    const time = new Date(message.sendDate).toLocaleTimeString();
    const status = message.messageStatus ? ` (${message.messageStatus})` : '';

    messageElement.innerHTML = `
        <div class="message-bubble">
            <div class="message-text">${message.messageText}</div>
            <div class="message-time">${time}${status}</div>
        </div>
    `;

    container.appendChild(messageElement);
    container.scrollTop = container.scrollHeight;
}

// Update conversation in list (for new messages)
function updateConversationInList(message) {
    // This would update the last message in the conversations list
    // Implementation depends on UI requirements
}

// Send message
function sendMessage() {
    const input = document.getElementById('messageInput');
    const message = input.value.trim();

    if (message && currentConversationId && whatsappConnection && whatsappConnection.state === signalR.HubConnectionState.Connected) {
        whatsappConnection.invoke("SendMessage", currentConversationId, message, currentPhone)
            .then(() => {
                input.value = '';
            })
            .catch(err => console.error("Error sending message:", err));
    } else { 
        console.error("Cannot send message: connection not ready or missing parameters");
    }
}

// Event listeners
document.addEventListener('DOMContentLoaded', function () {
    initializeWhatsAppChat();

    // Send message events
    document.getElementById('sendMessageBtn').addEventListener('click', sendMessage);
    document.getElementById('messageInput').addEventListener('keypress', (e) => {
        if (e.key === 'Enter') {
            sendMessage();
        }
    });

    // Refresh conversations
    document.getElementById('refreshConversations').addEventListener('click', loadConversations);
});