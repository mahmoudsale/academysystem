 
$(function () {
    $('.select2').select2();
    $('.select2bs4').select2({ theme: 'bootstrap4' });

    var timezone = moment.tz.names();
    for (var i = 0; i < timezone.length; i++) {
        $('.TimeZoneselect').append('<option value="' + timezone[i] + '">' + timezone[i] + '</option>');
    }
});
$(function () { 
    setTimeout(function () { 
        $(".confirmation-alert").each(function () {
            $(this).fadeTo(500, 0).slideUp(500, function () {
                $(this).remove();
            });
        });
    }, 3000);
});

document.addEventListener("DOMContentLoaded", function () {
    const alertBox = document.getElementById("validationSummary");

    // Make sure alert exists and has content
    if (alertBox && alertBox.textContent.trim().length > 0) {
        setTimeout(() => {
            alertBox.style.transition = "opacity 0.5s ease";
            alertBox.style.opacity = "0";

            setTimeout(() => {
                alertBox.remove();
            }, 500);
        }, 15000);
    }
});
