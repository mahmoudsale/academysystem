$(document).ready(function () {

    // Initial calendar load
    setTimeout(function () { 
        loadCalender(userContextIt, calenderUrl, fromView);
    }, 100);


    // Trigger AJAX when MonthlyClasses tab becomes active
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        var target = $(e.target).attr("href");
        if (target === "#MonthlyClasses") {
            fillTeacherProfileSessionsTable();
        }
    });
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        var target = $(e.target).attr("href");
        if (target === "#Salary") {
            fillTeacherProfileSalaryTable();
        }
    });

});


function fillTeacherProfileSessionsTable() {

    // 🔥 Fix: Destroy DataTable if already initialized
    if ($.fn.DataTable.isDataTable('#teacherProfileSessionsTable')) {
        $('#teacherProfileSessionsTable').DataTable().clear().destroy();
    }

    // Define base columns
    var columns = [ 
        {
            "data": "date",
            "render": function (data, type, row) {
                if (!data) return "";

                const date = new Date(data);

                const dayName = date.toLocaleDateString('en-US', { weekday: 'long' });
                const dateStr = date.toLocaleDateString();
                const timeStr = date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });

                const duration = row.sessionDurationForStudent
                    ? `${row.sessionDurationForStudent}`
                    : "";

                return `
                    <div>
                        ${dateStr} (${timeStr})<br/>
                         
                    </div>
                `;
            }
        },

        {
            "data": "date",
            "render": function (data, type, row) {
                const date = new Date(data);
                const dayName = date.toLocaleDateString('en-US', { weekday: 'long' }); 
                return `<span>${dayName ?? ""}</span>`;
            }
        },

        {
            "data": "studentName",
            "render": function (data, type, row) {
                return `<a href="/Student/Profile/${row.studentId}" class="text-primary text-decoration-underline">${data}</a>`;
            }
        },
        {
            "data": "homeWork",
            "render": function (data) {
                if (!data) return "";
                return `<span title="${data}">${data.length > 30 ? data.substring(0, 30) + "..." : data}</span>`;
            }
        },
        {
            "data": "attendenceStatusAr", // fallback
            "render": function (data, type, row) {
                let value = "";

                if (row.status === 0 || row.status === 1) {
                    // Use status fields based on language
                    value = window.appUser.isArabic ? row.statusAr : row.statusEng;
                } else if (row.status === 2) {
                    // Use attendance fields based on language
                    value = window.appUser.isArabic ? row.attendenceStatusAr : row.attendenceStatusEng;
                }

                return `<span class="badge bg-secondary">${value ?? ""}</span>`;
            }
        },
        {
            "data": "id",
            "orderable": false,
            "render": function (id, type, row) {
                return getSessionActionsDropdown(row);
            }
        },
    ];

    const table = $('#teacherProfileSessionsTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Teacher/LoadProfileSessions", // Controller Action returning SessionResponseDto
            "type": "POST",
            "data": function (d) {
                d.teacherId = userContextIt;
                d.studentId = $('#StudentId').val();
                d.attendenceStatusId = $('#AttendenceStatusId').val();
                d.yearId = $('#YearId').val();
                d.monthId = $('#MonthId').val();
            }
        },
        "columns": columns,

        "responsive": true,
        "lengthChange": true,
        "autoWidth": false,
        "pageLength": 10,
        "order": [[0, "desc"]],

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

    // Reload DataTable when any filter changes
    $('#StudentId, #AttendenceStatusId, #YearId, #MonthId').on('change', function () {
        reloadSessionTable();
    });
}

function fillTeacherProfileSalaryTable() { 
    // 🔥 Fix: Destroy DataTable if already initialized
    if ($.fn.DataTable.isDataTable('#salaryTable')) {
        $('#salaryTable').DataTable().clear().destroy();
    }

    // 🟢 Columns definition
    let columns = [];
     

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
                d.teacherId = userContextIt;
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
    $('#YearId, #MonthId, #SalaryStatusId').on('change', function () {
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
}

function reloadSessionTable() {
    $('#teacherProfileSessionsTable').DataTable().ajax.reload(null, false); // reload without resetting pagination
}

