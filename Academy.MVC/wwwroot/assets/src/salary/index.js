$(function () {


    // 🟢 Columns definition
    let columns = [];
     
    if (!appUser.isTeacher) {
        columns.push({
            "data": null,
            "orderable": false,
            "render": function (data, type, row) {
                const disabled = row.statusId === 2 ? "disabled" : "";
                return `<input type="checkbox" class="rowCheckbox" 
                        data-teacherid="${row.teacherId}" 
                        data-year="${row.year}" 
                        data-month="${row.month}" 
                        ${disabled} />`;
            }
        });
    }


    // Teacher Name
    columns.push({
        "data": "teacherName",
        "render": function (data, type, row) {
            // Check if user is teacher
            if (appUser.isTeacher) {
                // Render plain text without link
                return `<span>${data}</span>`;
            } else {
                // Render link for admin or other roles
                return `<a href="/Teacher/Profile/${row.teacherId}" 
                     class="text-primary text-decoration-underline">${data}</a>`;
            }
        }
    });

    // Fixed Salary
    columns.push({
        "data": "fixedSalary",
        "render": function (data) {
            return data ? `${data.toFixed(2)}` : "0.00 ";
        }
    });

    // Year and Month
    columns.push({ "data": "year" });
    columns.push({ "data": "month" });

    // Total Sessions
    columns.push({
        "data": "totalSessions",
        "render": function (data) {
            return data || 0;
        }
    });

    // Total Hours
    columns.push({
        "data": "totalHours",
        "render": function (data) {
            return data ? `${data.toFixed(2)}` : "0.00";
        }
    });

    // Total Salary
    columns.push({
        "data": "totalSalary",
        "render": function (data) {
            return data ? `${data.toFixed(2)}` : "0.00";
        }
    });

    // Status
    columns.push({
        "data": appUser.isArabic ? "statusAr" : "statusEng",
        "render": function (data, type, row) {
            // Use StatusId to determine badge color
            const color = row.statusId === 2 ? "success" : "warning"; // 2 = Paid, 1 = Not Paid
            return `<span class="badge bg-${color}">${data ?? ""}</span>`;
        }
    });

    // Actions
    columns.push({
        "data": "teacherId",
        "orderable": false,
        "render": function (teacherId, type, row) {
            return getSalaryActionsDropdown(teacherId, row);
        }
    });


    const table = $('#salaryTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Salary/LoadTeachersSalaries",
            "type": "POST",
            "data": function (d) {
                d.teacherId = $('#TeacherId').val();
                d.yearId = $('#YearId').val();
                d.monthId = $('#MonthId').val();
                d.salaryStatusId = $('#SalaryStatusId').val();
            }
        },
        "columns": columns,
       
        "responsive": true,
        "lengthChange": true,
        "autoWidth": false,
        "pageLength": 10,
        "order": [[3, "desc"], [4, "desc"]],
        "language": {
            "search": translations.dataTable.search,
            "lengthMenu": translations.dataTable.lengthMenu,
            "info": translations.dataTable.info,
            "infoEmpty": translations.dataTable.infoEmpty,
            "infoFiltered": translations.dataTable.infoFiltered,
            "zeroRecords": translations.dataTable.zeroRecords,
            "emptyTable": translations.dataTable.emptyTable,
            "paginate": {
                "first": translations.dataTable.paginate.first,
                "last": translations.dataTable.paginate.last,
                "next": translations.dataTable.paginate.next,
                "previous": translations.dataTable.paginate.previous
            },
            "processing": translations.dataTable.processing
        }
    });

    // 🔄 Reload when filters change
    $('#TeacherId, #YearId, #MonthId, #SalaryStatusId').on('change', function () {
        table.ajax.reload();
    });

    // ✅ Handle select all
    $('#selectAll').on('click', function () {
        const checked = $(this).is(':checked');
        $('.rowCheckbox:not(:disabled)').prop('checked', checked);
    });


    // ✅ Uncheck header if any checkbox unselected
    $('#salaryTable').on('change', '.rowCheckbox', function () {
        if (!$(this).is(':checked')) {
            $('#selectAll').prop('checked', false);
        }
    });

    // ✅ Generate invoices for selected
    $('#btnGenerateSelectedInvoices').on('click', function () {
        const selected = [];
        $('.rowCheckbox:checked').each(function () {
            selected.push({
                teacherId: $(this).data('teacherid'),
                year: $(this).data('year'),
                month: $(this).data('month')
            });
        });

        if (selected.length === 0) {
            toastr.warning(appUser.isArabic ? "الرجاء تحديد مدرس واحد على الأقل" : "Please select at least one teacher.");
            return;
        }

        if (!confirm(appUser.isArabic ? "هل أنت متأكد من إنشاء فواتير للمدرسين المحددين؟" : "Are you sure to generate invoices for selected teachers?"))
            return;

        $.ajax({
            url: "/Invoice/GenerateMultipleInvoices",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(selected),
            success: function (res) {
                if (res.success) {
                    toastr.success(appUser.isArabic ? "تم إنشاء الفواتير بنجاح" : "Invoices generated successfully.");
                    table.ajax.reload();
                } else {
                    toastr.error(res.message || (appUser.isArabic ? "فشل في إنشاء الفواتير" : "Failed to generate invoices."));
                }
            },
            error: function () {
                toastr.error(appUser.isArabic ? "حدث خطأ أثناء العملية" : "An error occurred while processing.");
            }
        });
    });
});



function reloadSalaryTable() {
    $('#salaryTable').DataTable().ajax.reload(null, false);
}
