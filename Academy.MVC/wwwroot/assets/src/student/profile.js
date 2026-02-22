$(document).ready(function () {

    // Initial calendar load
    setTimeout(function () { 
        loadCalender(userContextIt, calenderUrl, fromView);
    }, 100);


    // Trigger AJAX when MonthlyClasses tab becomes active
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        var target = $(e.target).attr("href");
        if (target === "#MonthlyClasses") {
            fillStudentProfileSessionsTable();
        }
    });

    // Trigger AJAX when MonthlyClasses tab becomes active
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        var target = $(e.target).attr("href");
        if (target === "#Invoices") {
            fillstudentProfileinvoiceTable();
        }
    });

});


function fillStudentProfileSessionsTable() {

    // 🔥 Fix: Destroy DataTable if already initialized
    if ($.fn.DataTable.isDataTable('#studentProfileSessionsTable')) {
        $('#studentProfileSessionsTable').DataTable().clear().destroy();
    }

    // Define base columns
    var columns = [
        {
            "data": "dateStudent",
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
            "data": "dateStudent",
            "render": function (data, type, row) {
                const date = new Date(data);
                const dayName = date.toLocaleDateString('en-US', { weekday: 'long' });
                return `<span>${dayName ?? ""}</span>`;
            }
        },
        {
            "data": "teacherName",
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

    const table = $('#studentProfileSessionsTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url":sessionsUrl, // Controller Action returning SessionResponseDto
            "type": "POST",
            "data": function (d) { 
                d.studentId = userContextIt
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
    $('#AttendenceStatusId, #YearId, #MonthId').on('change', function () {
        reloadSessionTable();
    });
}


function fillstudentProfileinvoiceTable() {

    // 🔥 Fix: Destroy DataTable if already initialized
    if ($.fn.DataTable.isDataTable('#studentProfileinvoiceTable')) {
        $('#studentProfileinvoiceTable').DataTable().clear().destroy();
    }

    const columns = [];

    

    columns.push( 
        { data: appUser.isArabic ? "monthAr" : "monthEng" },
        { data: "yearId" },
        { data: "totalSessions" },
        { data: "totalHours" },
        {
            data: "totalAmount",
            render: data => data ? parseFloat(data).toFixed(2) : "0.00"
        },
        {
            data: "netAmount",
            render: data => data ? parseFloat(data).toFixed(2) : "0.00"
        },
        {
            data: "statusCode",
            render: function (code, type, row) {
                let title = appUser.isArabic ? row.invoiceStatusAr ?? "Unknown" : row.invoiceStatusEng ?? "Unknown";

                switch (code) {
                    case "NOTSENT": return `<span class="badge bg-secondary">${title}</span>`;
                    case "SENT": return `<span class="badge bg-info">${title}</span>`;
                    case "PAID": return `<span class="badge bg-success">${title}</span>`;
                    default: return `<span class="badge bg-light">${title}</span>`;
                }
            }
        },

        {
            data: "studentId",
            orderable: false,
            render: function (id, type, row) { 
                return getInvoiceActionsDropdown(row.studentId, row.monthId, row.yearId, row.statusCode, row.id);
            }
        }
    );
     

    const ProfileinvoiceTable = $('#studentProfileinvoiceTable').DataTable({
        processing: true,
        serverSide: true,
        ajax: {
            url: invoiceUrl,
            type: "POST",
            data: function (d) {
                d.studentId = userContextIt;
                d.monthId = $('#MonthId').val();
                d.yearId = $('#YearId').val();
                d.invoiceStatusId = $('#InvoiceStatusId').val();
            }
        },
        columns: columns,
        responsive: true,
        lengthChange: true,
        autoWidth: false,
        pageLength: 10,
         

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

     
    // Reload when filters change
    $('#MonthId, #YearId, #InvoiceStatusId').on('change', function () {
        reloadInvoiceTable();
    });
}

function reloadSessionTable() {
    $('#studentProfileSessionsTable').DataTable().ajax.reload(null, false); // reload without resetting pagination
}

function reloadInvoiceTable() {
    $('#studentProfileinvoiceTable').DataTable().ajax.reload(null, false); // reload without resetting pagination
}

