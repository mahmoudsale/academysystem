function getInvoiceActionsDropdown(studentId, monthId, yearId, status, Id,reloadfunction) {
    const t = translations.StudentInvoice;
    const menuItems = [];


    // fallback if reloadfunction is null / undefined / empty
    const callbackFn = reloadfunction 
        ? reloadfunction
        : "reloadInvoiceTable";

    // First option: Send / Resend / Revoke based on status
    if (status === "NOTSENT") { // Not sent
        menuItems.push(`
            <li>
                <a class="dropdown-item text-success open-modal"
                   href="javascript:void(0)"
                   data-url="/Invoice/SendInvoice?studentId=${studentId}&monthId=${monthId}&yearId=${yearId}"
                   data-title="${t.SendConfirmation}"
                   data-size="modal-lg"
                   data-callback='{"fn":"${callbackFn}"}'>
                   <i class="fas fa-paper-plane m-2"></i> ${t.Send}
                </a>
            </li>
        `);
    } else if (status === "SENT") { // Sent
        menuItems.push(`
            <li>
                <a class="dropdown-item text-primary open-modal"
                   href="javascript:void(0)"
                   data-url="/Invoice/ReSend?studentId=${studentId}&monthId=${monthId}&yearId=${yearId}"
                   data-title="${t.ResendConfirmation}"
                   data-size="modal-lg"
                   data-callback='{"fn":"${callbackFn}"}'>
                   <i class="fas fa-redo m-2"></i> ${t.Resend}
                </a>
            </li>
        `);
        menuItems.push(`
            <li>
                <a class="dropdown-item text-warning open-modal"
                   href="javascript:void(0)"
                   data-url="/Invoice/RevokeInvoice?Id=${Id}"
                   data-title="${t.RevokeConfirmation}"
                   data-size="modal"
                   data-callback='{"fn":"${callbackFn}"}'>
                   <i class="fas fa-undo m-2"></i> ${t.Revoke}
                </a>
            </li>
        `);
        menuItems.push(`
            <li>
                <a class="dropdown-item text-warning open-modal"
                   href="javascript:void(0)"
                   data-url="/Invoice/PayInvoice?Id=${Id}"
                   data-title="${t.PayConfirmation}"
                   data-size="modal"
                   data-callback='{"fn":"${callbackFn}"}'>
                   <i class="fas fa-undo m-2"></i> ${t.Pay}
                </a>
            </li>
        `);
    }
    // Status 3: aid / no action, do nothing

    // Second option: View Details (always available)
    menuItems.push(`
        <li>
            <a class="dropdown-item text-info"
               href="/Invoice/InvoiceDetails?studentId=${studentId}&monthId=${monthId}&yearId=${yearId}">
               <i class="fas fa-eye m-2"></i> ${t.View}
            </a>
        </li>
    `);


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

