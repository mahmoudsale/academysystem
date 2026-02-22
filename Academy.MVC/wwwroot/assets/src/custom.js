
let calendar = null; // ✅ global variable
let isInitialLoad = true; // Flag to skip AJAX on initial load


function showSuccessSave(okCallback, closeCallback) {
    // Hide any open Bootstrap modal first
    $('.modal').modal('hide');

    Swal.fire({
        width: 520,
        showConfirmButton: false, // We use our own buttons
        allowOutsideClick: false,
        background: '#f9fafb',
        customClass: {
            popup: 'shadow-lg rounded-3 p-0',
        },
        html: `
            <div class="text-center p-4">
                <div class="mb-3">
                    <img src="/assets/dist/img/feedback-success.svg" 
                         alt="Success" 
                         style="width: 100px; height: 100px; border-radius: 50%; background-color: #e9f8ee; padding: 10px;">
                </div>
                <h3 class="mb-2 text-success" style="font-weight:600;">تم الحفظ بنجاح</h3>
                <p class="text-muted mb-4" style="font-size: 15px;">تم حفظ البيانات بنجاح.</p>
                <div class="d-flex justify-content-center gap-2">
                    <button id="btnOk" 
                            class="btn btn-success px-4" 
                            style="border-radius: 30px; min-width: 100px;">
                        موافق
                    </button>
                    <button id="btnClose" 
                            class="btn btn-outline-secondary px-4" 
                            style="border-radius: 30px; min-width: 100px;">
                        إغلاق
                    </button>
                </div>
            </div>
        `
    });

    // Attach event handlers after Swal renders
    const popup = Swal.getPopup();
    popup.querySelector("#btnOk").addEventListener("click", () => {
        if (typeof okCallback === "function") okCallback();
        Swal.close();
    });

    popup.querySelector("#btnClose").addEventListener("click", () => {
        if (typeof closeCallback === "function") closeCallback();
        Swal.close();
    });
}



function showFailedSave(message, okCallback, closeCallback) {
    // Hide any open Bootstrap modal first
    $('.modal').modal('hide');

    Swal.fire({
        width: 520,
        showConfirmButton: false, // We use our own custom buttons
        allowOutsideClick: false,
        background: '#fff8f8',
        customClass: {
            popup: 'shadow-lg rounded-3 p-0',
        },
        html: `
            <div class="text-center p-4">
                <div class="mb-3">
                    <img src="/assets/dist/img/feedback-failure.svg"
                         alt="Error" 
                         style="width: 100px; height: 100px; border-radius: 50%; background-color: #fde9e9; padding: 10px;">
                </div>
                <h3 class="mb-2 text-danger" style="font-weight:600;">خطأ</h3>
                <p class="text-muted mb-4" style="font-size: 15px;">
                    ${message || 'فشلت عملية الحفظ'}
                </p>
                <div class="d-flex justify-content-center gap-2">
                    <button id="btnOk" 
                            class="btn btn-danger px-4" 
                            style="border-radius: 30px; min-width: 100px;">
                        موافق
                    </button>
                    <button id="btnClose" 
                            class="btn btn-outline-secondary px-4" 
                            style="border-radius: 30px; min-width: 100px;">
                        إغلاق
                    </button>
                </div>
            </div>
        `
    });

    // Attach event handlers after Swal renders
    const popup = Swal.getPopup();
    popup.querySelector("#btnOk").addEventListener("click", () => {
        if (typeof okCallback === "function") okCallback();
        Swal.close();
    });

    popup.querySelector("#btnClose").addEventListener("click", () => {
        if (typeof closeCallback === "function") closeCallback();
        Swal.close();
    });
}


$(document).on('click', '.language-select', function (e) {
    e.preventDefault();

    const culture = $(this).data('culture');
    const returnUrl = window.location.href; // redirect back to current page after language change

    $.ajax({
        url: '/Home/SetLanguage',
        type: 'POST',
        data: {
            culture: culture,
            returnUrl: returnUrl
        },
        success: function () {
            // Reload the page to apply new culture
            location.reload();
        },
        error: function () {
            toastr.error('Failed to change language. Please try again.');
        }
    });
});


function loadCalender(subledgerId, calenderUrl, fromView) {
    const t = translations.CalenderView;
    const calendarEl = document.getElementById('calendar');
    if (!calendarEl) return;

    // Destroy previous calendar instance if exists
    if (calendar) {
        calendar.destroy();
    }

    // Initialize calendar
    calendar = new FullCalendar.Calendar(calendarEl, {
        plugins: ['dayGrid', 'timeGrid', 'interaction', 'bootstrap'],
        themeSystem: 'bootstrap4',
        initialView: 'timeGridWeek',
        locale: window.appUser.isArabic ? 'ar' : 'en',

        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridMonth,timeGridWeek,timeGridDay'
        },
        editable: true,
        droppable: true,
        selectable: true,
        events: function (fetchInfo, successCallback, failureCallback) {
            // AJAX to get calendar events for the selected student
            $.ajax({
                url: calenderUrl,
                type: 'GET',
                data: {
                    subledgerId: subledgerId,
                    fromView: fromView,
                    start: fetchInfo.startStr,
                    end: fetchInfo.endStr
                },
                success: function (data) {
                    successCallback(data);
                },
                error: function () {
                    failureCallback();
                    alert(t.FailedToLoad);
                }
            });
        },

        selectAllow: function (selectInfo) {
            const events = calendar.getEvents();
            for (let event of events) {
                if (event.start < selectInfo.end && event.end > selectInfo.start) {
                    return false;
                }
            }
            return true;
        },

        select: function (info) {
            if (appUser.isAdmin) {
                $("#dynamicModal").modal("show");
                const dialog = $("#dynamicModal .modal-dialog");
                dialog.attr("class", "modal-dialog modal-dialog-centered");
                /*$("#btnSessionSave").hide();*/
                $("#dynamicModalTitle").text("Selected Time Slots");
                $.ajax({
                    url: `/Teacher/GetSelectedSlotsPartial?subledgerId=${subledgerId}&start=${info.start.toISOString()}&end=${info.end.toISOString()}`,
                    type: "GET",
                    success: function (response) {
                        $("#dynamicModalBody").html(response);
                    },
                    error: function (response) {
                        $("#dynamicModalBody").html('<div class="alert alert-danger">Error loading content</div>');
                    }
                });
                calendar.unselect();
            }
        },

        eventClick: function (info) {
            const sessionId = info.event.id || info.event.extendedProps.sessionId;
            $("#dynamicModal").modal("show");
            const dialog = $("#dynamicModal .modal-dialog");
            dialog.attr("class", "modal-dialog modal-dialog-centered");
            dialog.attr("class", "modal-dialog modal-dialog-centered");
            dialog.addClass("modal-lg");
            $("#btnSessionSave").hide();
            $("#dynamicModalTitle").text(t.ViewDetails);
            $.ajax({
                url: `Session/ManageSessions?id=${sessionId}&Type=ViewDetails`,
                type: "GET",
                success: function (response) {
                    $("#dynamicModalBody").html(response);

                },
                error: function (response) {
                    console.log(response)
                    $("#dynamicModalBody").html('<div class="alert alert-danger">' + t.ErrorLoadingContent + '</div>');

                }
            });
        }

    });

    setTimeout(function () {
        calendar.render();
    }, 100);

    // Fix for tab re-render (Bootstrap 4)
    const tabEl = document.querySelector('#calendar-tab');
    if (tabEl) {
        $(tabEl).on('shown.bs.tab', function () {
            setTimeout(function () {
                calendar.render();
            }, 100);
        });
    }





}

// Reusable confirm function with custom buttons (like showSuccessSave)
function confirmActionCustom(title = 'Are you sure?', text = 'This action cannot be undone!', okCallback, cancelCallback) {
    // Hide any open Bootstrap modal first (optional)
    //$('.modal').modal('hide');

    Swal.fire({
        width: 520,
        showConfirmButton: false, // We use our own buttons
        allowOutsideClick: false,
        background: '#f9fafb',
        customClass: {
            popup: 'shadow-lg rounded-3 p-0',
        },
        html: `
            <div class="text-center p-4">
                <div class="mb-3">
                    <i class="fas fa-exclamation-triangle fa-4x text-warning"></i>
                </div>
                <h3 class="mb-2 text-dark" style="font-weight:600;">${title}</h3>
                <p class="text-muted mb-4" style="font-size: 15px;">${text}</p>
                <div class="d-flex justify-content-center gap-2">
                    <button id="btnOk" 
                            class="btn btn-danger px-4" 
                            style="border-radius: 30px; min-width: 100px;">
                        نعم
                    </button>
                    <button id="btnCancel" 
                            class="btn btn-outline-secondary px-4" 
                            style="border-radius: 30px; min-width: 100px;">
                        إلغاء
                    </button>
                </div>
            </div>
        `
    });

    const popup = Swal.getPopup();
    popup.querySelector("#btnOk").addEventListener("click", () => {
        if (typeof okCallback === "function") okCallback();
        Swal.close();
    });

    popup.querySelector("#btnCancel").addEventListener("click", () => {
        if (typeof cancelCallback === "function") cancelCallback();
        Swal.close();
    });
}