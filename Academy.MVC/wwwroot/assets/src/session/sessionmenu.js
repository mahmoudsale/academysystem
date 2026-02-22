
$(document).on("click", ".open-modal", function (e) {
    e.preventDefault();
     
    const title = $(this).data("title");
    const modalSize = $(this).data("size") || "modal-lg"; // default if not provided
    const callbackDataStr = $(this).data("callback"); // JSON string
    const url = $(this).data("url");
    // ✅ Extract "Type" parameter from the URL
    const typeMatch = /[?&]Type=([^&#]*)/i.exec(url);
    const typeParam = typeMatch ? decodeURIComponent(typeMatch[1]) : null;

    const hideSaveButtonAttr = $(this).attr("data-hide-save-button");
    const hideSaveButton = hideSaveButtonAttr === "true";
    

    // Read callback JSON or static parameters
    let callbackData = null;
    try {
        const callbackStr = $(this).attr("data-callback");
        callbackData = callbackStr ? JSON.parse(callbackStr) : null;
    } catch (err) {
        console.warn("Invalid callback JSON", err);
    } 

    const modal = $("#dynamicModal");

    // Store callback data directly on the modal DOM element
    modal.data("callbackData", callbackData);


    $("#dynamicModalTitle").text(title);
    $("#dynamicModalBody").html('<div class="text-center p-3"><div class="spinner-border text-primary" role="status"></div></div>');
    $("#dynamicModal").modal("show");
    const dialog = $("#dynamicModal .modal-dialog");
    dialog.attr("class", "modal-dialog modal-dialog-centered");
    dialog.addClass(modalSize);

    $.ajax({
        url: url,
        type: "GET",
        success: function (response) {

            // Check if response is JSON (failure)
            if (response && response.success === false) {
                $("#dynamicModalBody").html(
                    `<div class="alert alert-danger text-center">${response.message}</div>`
                );

                // Hide submit button if exists
                $("#btnSessionSave").hide();

            } else {
                // Render the partial view HTML
                $("#dynamicModalBody").html(response);

                // Show submit button (in case it was hidden before)
                if (hideSaveButton) {
                    $("#btnSessionSave").hide();
                }
                else {
                    $("#btnSessionSave").show();
                }

                if (typeParam == "EndSession") {
                    EndSessionModal.init(document.querySelector('#dynamicModalBody'));
                }
                if (typeParam == "UpdateSessionReport") {
                    UpdateSessionHomeWork.initJavaScriptForUpdateSessionHomeWork(document.querySelector('#dynamicModalBody'));
                }


            }

        },
        error: function (response) {
            console.log(response)
            $("#dynamicModalBody").html('<div class="alert alert-danger">Error loading content.</div>');

        }
    });
});



$(document).on('click', '#btnSessionSave', function () {
    var modal = $("#dynamicModal");
    var form = modal.find('form');

    if (form.length === 0) return;
    if (!$(form).valid()) return;

    var submitBtn = $(this);
    var originalText = submitBtn.html();
    submitBtn.prop('disabled', true).html('جاري الحفظ...');

    const formElement = form[0];
    const formData = new FormData(formElement);




    var form = modal.find("form");
    var formId = form.attr("id");
    if (formId == "endSessionForm") {
        const fileInput = formElement.querySelector('#fileInput');
        if (fileInput && window.EndSessionModal.selectedFilesMap) {
            const state = window.EndSessionModal.selectedFilesMap.get(fileInput);
            const files = state?.selectedFiles || [];
            files.forEach(f => formData.append('Attachments', f));
        }
    }
    if (formId == "updateSessionReportForm") {
        const fileInput = formElement.querySelector('#fileInput');
        if (fileInput && window.UpdateSessionHomeWork.selectedFilesMap) {
            const state = window.UpdateSessionHomeWork.selectedFilesMap.get(fileInput);
            const files = state?.selectedFiles || [];
            files.forEach(f => formData.append('Attachments', f));
        }
    } 
    $.ajax({
        url: form.attr('action'),
        type: 'POST',
        data: formData,         // ✅ use FormData here
        processData: false,     // ✅ required for FormData
        contentType: false,     // ✅ required for FormData
        success: function (response) {
            const callbackData = modal.data("callbackData");

            if (response.success) {
                showSuccessSave(() => {  
                    if (callbackData && typeof window[callbackData.fn] === "function") {
                       
                        window[callbackData.fn]?.(...(callbackData.args || []));
                    }
                    modal.modal("hide");
                });
            } else {
                showFailedSave(response.message || "فشلت العملية", () => {
                    if (callbackData && typeof window[callbackData.fn] === "function") {
                        window[callbackData.fn]?.(...(callbackData.args || []));
                    }
                    modal.modal("hide");
                });
            }
        },
        error: function () {
            Swal.fire("خطأ", "حدث خطأ أثناء تنفيذ العملية", "error");
        },
        complete: function () {
            submitBtn.prop('disabled', false).html(originalText);
        }
    });
});


 

$(document).on("shown.bs.modal", "#dynamicModal", function () {
    // ✅ Find the form inside the modal
    var form = $(this).find("form");

    // ✅ If form exists, get its ID and re-parse validation
    if (form.length > 0) {
        var formId = form.attr("id");

        if (formId) {
            $.validator.unobtrusive.parse("#" + formId);
        }
    }
});





function getSessionActionsDropdown(row) {
    const sessionId = row.id;
    const status = row.statusCode;
    const t = translations.sessionMenu;
    const menuItems = [];

    // ✅ Status: NOTSTARTED
    if (status === "NOTSTARTED") {

        if (appUser.isAdmin || appUser.isTeacher) {
            menuItems.push(`
                <li>
                    <a class="dropdown-item text-success open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=StartSession"
                       data-title="${t.startSession}"
                       data-size="modal"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-play m-2"></i> ${t.startSession}
                    </a>
                </li>
            `);
            menuItems.push(`
                <li>
                    <a class="dropdown-item text-primary open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=EndSession"
                       data-title="${t.endSession}"
                       data-size="modal-lg"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-stopwatch m-2"></i> ${t.endSession}
                    </a>
                </li>
            `);

            menuItems.push(`
                <li>
                    <a class="dropdown-item text-primary open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=CloseSession"
                       data-title="${t.closeSession}"
                       data-size="modal"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-door-closed m-2"></i> ${t.closeSession}
                    </a>
                </li>
            `);

            menuItems.push(`
                <li>
                    <a class="dropdown-item text-info open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=SendNotification"
                       data-title="${t.sendNotification}"
                       data-size="modal"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-bell m-2"></i> ${t.sendNotification}
                    </a>
                </li>
            `);

        }
        if (appUser.isAdmin) {
            menuItems.push(`
                <li>
                    <a class="dropdown-item text-warning open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=RescheduleSession"
                       data-title="${t.reschedule}"
                       data-size="modal"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-calendar-alt m-2"></i> ${t.reschedule}
                    </a>
                </li>
            `);

            menuItems.push(`
                <li>
                    <a class="dropdown-item text-danger open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=DeleteSession"
                       data-title="${t.deleteSession}"
                       data-size="modal"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-trash-alt m-2"></i> ${t.deleteSession}
                    </a>
                </li>
            `);

        }
    }

    // ✅ Status: RUNNING
    if (status === "RUNNING") {
        if (appUser.isAdmin || appUser.isTeacher) {
            // ✅ New Option: Rejoin Session
            menuItems.push(`
               <li>
                    <a class="dropdown-item text-success"
                       href="${row.sessionLink}"
                       target="_blank">
                        <i class="fas fa-redo m-2"></i> ${t.rejoinSession}
                    </a>
                </li>
            `);
            menuItems.push(`
                <li>
                    <a class="dropdown-item text-primary open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=EndSession"
                       data-title="${t.endSession}"
                       data-size="modal-lg"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-stopwatch m-2"></i> ${t.endSession}
                    </a>
                </li>
            `);
            menuItems.push(`
                <li>
                    <a class="dropdown-item text-primary open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=CloseSession"
                       data-title="${t.closeSession}"
                       data-size="modal"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-door-closed m-2"></i> ${t.closeSession}
                    </a>
                </li>
            `);
            menuItems.push(`
                <li>
                    <a class="dropdown-item text-info open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=SendNotification"
                       data-title="${t.sendNotification}"
                       data-size="modal"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-bell m-2"></i> ${t.sendNotification}
                    </a>
                </li>
            `);

        }
    }

    // ✅ Status: FINISHED
    if (status === "FINISHED") {
        if (appUser.isAdmin) {
            // Update Homework
            menuItems.push(`
                <li>
                    <a class="dropdown-item text-success open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=UpdateSessionReport"
                       data-title="${t.UpdateSessionReport}"
                       data-size="modal-lg"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-book m-2"></i> ${t.UpdateSessionReport}
                    </a>
                </li>
            `);
            // Update Duration (short name: Update Time)
            menuItems.push(`
                <li>
                    <a class="dropdown-item text-primary open-modal"
                       href="javascript:void(0)"
                       data-url="/Session/ManageSessions?id=${sessionId}&Type=ResendSessionReport"
                       data-title="${t.ResendSessionReport}"
                       data-size="modal"
                       data-callback='{"fn":"reloadSessionTable"}'>
                       <i class="fas fa-clock m-2"></i> ${t.ResendSessionReport}
                    </a>
                </li>
            `);
        }
    }

    // ✅ All Users: View Details
    if (appUser.isTeacher || appUser.isStudent || appUser.isAdmin) {
        menuItems.push(`
            <li>
                <a class="dropdown-item text-secondary open-modal"
                   href="javascript:void(0)"
                   data-url="/Session/ManageSessions?id=${sessionId}&Type=ViewDetails"
                   data-title="${t.viewDetails}"
                   data-size="modal-lg"
                   data-hide-save-button="true"
                   data-callback='{"fn":"reloadSessionTable"}'>
                   <i class="fas fa-info-circle m-2"></i> ${t.viewDetails}
                </a>
            </li>
        `);
    }

    // ✅ Dropdown Wrapper
    return `
        <div class="dropdown text-center">
            <button class="btn btn-link p-0 rounded-circle d-flex align-items-center justify-content-center"
                    type="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false"
                    style="width: 32px; height: 32px; background-color: #444;">
                <i class="fas fa-ellipsis-v text-white"></i>
            </button>
            <ul class="dropdown-menu dropdown-menu-right shadow-sm">
                ${menuItems.join('')}
            </ul>
        </div>
    `;
}
