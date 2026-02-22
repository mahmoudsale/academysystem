// wwwroot/js/student-calendar.js

//let calendar = null; // ✅ global variable
//let calenderUrl = url; // make sure this is set from your Razor view

document.addEventListener("DOMContentLoaded", function () {
    // Hide calendar and timeline initially
    $('#calendarContainer').hide();
    $('#calendarMessage').show();
    $('.timelineView').hide();
    $('#timelineMessage').show();
    let today = new Date().toISOString().split('T')[0];
    // Student selection triggers rendering
    $('#studentSelect').on('change', function () {
        let subledgerId = $(this).val();
        if (!subledgerId) return;



        // Show calendar and timeline
        $('#calendarContainer').show();
        $('#calendarMessage').hide();
        $('.timelineView').show();
        $('#timelineMessage').hide();

        // Check if Calendar tab is active
        if ($('#calendar-tab').hasClass('active')) {
            loadCalender(subledgerId, calenderUrl, fromView); // Call only if active
        }

        loadTimeline(subledgerId, today, fromView);
    });

    if (!appUser.isAdmin) {
        loadTimeline(currentUserContextId, today, fromView);
        // Check if Calendar tab is active
        if ($('#calendar-tab').hasClass('active')) {
            loadCalender(currentUserContextId, calenderUrl, fromView); // Call only if active
        }

        // Show calendar and timeline
        $('#calendarContainer').show();
        $('#calendarMessage').hide();
        $('.timelineView').show();
        $('#timelineMessage').hide();

    }
    // Listen for the Calendar tab to be shown
    $('#calendar-tab').on('shown.bs.tab', function (e) {
        // Example: get selected student ID and calendar URL
        // You can replace these with your actual values
        const selectedStudentId = !appUser.isAdmin ? currentUserContextId : $('#studentSelect').val(); // or however you get the student

        if (!selectedStudentId) {
            $('#calendarMessage').show();
            $('#calendarContainer').hide();
            return;
        }

        $('#calendarMessage').hide();
        $('#calendarContainer').show();

        // Call the loadCalender function 
        loadCalender(selectedStudentId, calenderUrl, fromView);
    });
    function getCurrentDate() {
        let val = $('#current-date').val();
        if (!val) {
            val = new Date().toISOString().split('T')[0];
            $('#current-date').val(val);
        }

        return new Date(val);
    }

    // Timeline navigation buttons
    $('#prev-btn').on('click', function () {
        let subledgerId = !appUser.isAdmin ? currentUserContextId : $('#studentSelect').val();
        if (!subledgerId) return;

        let current = getCurrentDate();
        current.setDate(current.getDate() /*- 1*/);
        loadTimeline(subledgerId, current.toISOString().split('T')[0], fromView,"previous");
    });

    $('#next-btn').on('click', function () {
        let subledgerId = !appUser.isAdmin ? currentUserContextId : $('#studentSelect').val();
        if (!subledgerId) return;

        let current = getCurrentDate();
        current.setDate(current.getDate() /*+ 1*/);
        loadTimeline(subledgerId, current.toISOString().split('T')[0], fromView,"next");
    });

    $('#today-btn').on('click', function () {
        let subledgerId = !appUser.isAdmin ? currentUserContextId : $('#studentSelect').val();
        if (!subledgerId) return;

        let today = new Date();
        let formatted = today.toISOString().split('T')[0];
        $('#current-date').val(formatted);
        loadTimeline(subledgerId, formatted, fromView,"today");
    });
});

function loadTimeline(subledgerId, date, fromView,dir) {
    if (!date) {
        let today = new Date();
        date = today.toISOString().split('T')[0];
    }
    $.ajax({
        url: url,
        type: 'GET',
        data: { subledgerId: subledgerId, date: date, fromView: fromView, dir: dir },
        success: function (result) {
            $('.timelineView').html(result);
            //$('#current-date').val(date);
        },
        error: function () {
            alert('Failed to load sessions.');
        }
    });
}
