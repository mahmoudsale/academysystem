// Messages Dropdown JavaScript
document.addEventListener('DOMContentLoaded', function () {
    let usersLoaded = false;

    $('#messagesDropdown').on('show.bs.dropdown', function () {
        if (!usersLoaded) {
            loadUsers();
            usersLoaded = true;
        }
    });

    // Handle user selection for chat
    $(document).on('click', '.chat-user-select', function (e) {
        e.preventDefault();
        const userId = $(this).data('user-id');
        const userName = $(this).data('user-name');
        window.selectChatUser(userId, userName);
    });

    // Handle message click to open chat
    $(document).on('click', '.message-chat-link', function (e) {
        e.preventDefault();
        const userId = $(this).data('user-id');
        const userName = $(this).data('user-name');
        window.showChatModal();
        window.selectChatUser(userId, userName);
    });

    function loadUsers() {
        $.ajax({
            url: '/Home/GetUsers',
            type: 'GET',
            success: function (data) {
                const menu = $('#messagesDropdownMenu');
                // Clear all existing items
                menu.empty();

                if (data.length > 0) {
                    data.forEach(function (user) {
                        const li = $('<li></li>');
                        const a = $('<a class="dropdown-item chat-user-select" href="#"></a>');
                        a.attr('data-user-id', user.id);
                        a.attr('data-user-name', user.fullName);
                        const div = $('<div class="d-flex align-items-center"></div>');
                        const avatarDiv = $('<div class="rounded-circle bg-primary text-white d-flex align-items-center justify-content-center me-2"></div>');
                        avatarDiv.css({ width: '40px', height: '40px', 'font-size': '18px' });
                        avatarDiv.text(user.fullName.substring(0, 1).toUpperCase());
                        const textDiv = $('<div></div>');
                        const strong = $('<strong></strong>').text(user.fullName);
                        textDiv.append(strong);
                        div.append(avatarDiv);
                        div.append(textDiv);
                        a.append(div);
                        li.append(a);
                        menu.append(li);
                    });
                } else {
                    const li = $('<li><a class="dropdown-item" href="#">No users available</a></li>');
                    menu.append(li);
                }

                // Add divider and view all
                const dividerLi = $('<li><hr class="dropdown-divider"></li>');
                const viewAllLi = $('<li><a class="dropdown-item" href="/Home/Chat">View all messages</a></li>');
                menu.append(dividerLi);
                menu.append(viewAllLi);
            },
            error: function () {
                console.error('Failed to load users');
            }
        });
    }
});