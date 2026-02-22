// 🧩 Actions dropdown
function getSalaryActionsDropdown(teacherId, row) {
    const t = translations.salary;
    if (appUser.isTeacher) {
        // 👨‍🏫 Teacher → Only show "View Details" button
        return `
            <a class="btn btn-sm btn-info open-modal"
               href="#"
               data-url="/Salary/ViewSalaryDetails?TeacherId=${teacherId}&YearId=${row.year}&MonthId=${row.month}"
               data-title=${t.slaryDetails}
               data-size="modal-salary-details"
               data-hide-save-button="true"
               data-callback='{"fn":"reloadSalaryTable"}'>
               <i class="fas fa-info-circle me-1"></i> ${t.viewslaryDetails}
            </a>
        `;
    }

    // 👩‍💼 Admin or others → Show dropdown
    let actions = `
        <div class="dropdown text-center">
            <button class="btn btn-link p-0 rounded-circle d-flex align-items-center justify-content-center"
                    type="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false"
                    style="width: 32px; height: 32px; background-color: #444;">
                <i class="fas fa-ellipsis-v text-white"></i>
            </button>
            <ul class="dropdown-menu dropdown-menu-right shadow-sm">
                <li>
                    <a class="dropdown-item text-info open-modal"
                       href="#"
                       data-url="/Salary/ViewSalaryDetails?TeacherId=${teacherId}&YearId=${row.year}&MonthId=${row.month}"
                       data-title=${t.slaryDetails}
                       data-size="modal-salary-details"
                       data-hide-save-button="true"
                       data-callback='{"fn":"reloadSalaryTable"}'>
                       <i class="fas fa-info-circle m-2"></i> ${t.viewslaryDetails}
                    </a>
                </li>
    `;

    if (row.statusId === 1) {
        actions += `
            <li>
                <a class="dropdown-item text-success open-modal"
                   href="#"
                   data-url="/Salary/GenerateSalaryInvoice?TeacherId=${teacherId}&YearId=${row.year}&MonthId=${row.month}"
                   data-title=${t.generateSalary}
                   data-size="modal"
                   data-callback='{"fn":"reloadSalaryTable"}'>
                   <i class="fas fa-file-invoice-dollar m-2"></i>${t.generateSalary}
                </a>
            </li>
        `;
    } else if (row.statusId === 2) {
        actions += `
            <li>
                <a class="dropdown-item text-danger open-modal"
                   href="#"
                   data-url="/Salary/DeleteSalary?Id=${row.id}"
                   data-title=${t.deleteSalary}
                   data-size="modal"
                   data-callback='{"fn":"reloadSalaryTable"}'>
                   <i class="fas fa-trash-alt m-2"></i> ${t.deleteSalary}
                </a>
            </li>
        `;
    }

    actions += `
            </ul>
        </div>
    `;

    return actions;
}

