$(document).ready(function () {
    // Cache navbar and logo elements
    var $navbar = $('#navbarNav');
    var $logo = $('.navbar-brand');

    $('.navbar-toggler').on('click', function () {
        // Toggle the 'show' class on navbar
        $navbar.toggleClass('show');

        // Show/hide logo based on navbar state
        if ($navbar.hasClass('show')) {
            // Menu is open → hide logo
            $logo.hide();
            // For testing only
            // alert("Logo hidden");
        } else {
            // Menu is closed → show logo
            $logo.show();
            // For testing only
            // alert("Logo shown");
        }
    });

    $('.language-select').on('click', function (e) {
        e.preventDefault();
        var culture = $(this).data('culture');
        var returnUrl = window.location.pathname + window.location.search;

        $.ajax({
            url: SetLanguageUrl, // Razor evaluated URL
            type: 'POST',
            data: { culture: culture, returnUrl: returnUrl },
            success: function () {
                location.reload(); // reload page after language change
            },
            error: function (xhr, status, error) {
                console.error("Language switch failed:", error);
            }
        });
    });
});
