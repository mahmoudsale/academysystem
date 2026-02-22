 
 


$(function () {
    const columns = [];

    if (appUser.isAdmin) {
        // Checkbox column
        columns.push({
            data: "studentId",
            orderable: false,
            render: function (data) {
                return `<input type="checkbox" class="row-checkbox" value="${data}" />`;
            }
        });
    }

    columns.push(
        {
            data: "studentName",
            render: function (data, type, row) {
                if (appUser.isAdmin) {
                    return `<a href="/Student/Profile/${row.studentId}" class="text-primary text-decoration-underline">${data}</a>`;
                } else {
                    return data; // just plain text for non-admins
                }
            }
        },
        { data: appUser.isArabic ? "monthAr" : "monthEng" },
        { data: "yearId"  },
        { data: "totalSessions"  },
        { data: "totalHours"  },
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
                if (!appUser.isAdmin) {
                    // Student can only view
                    return `<a href="/Invoice/InvoiceDetails?studentId=${row.studentId}&monthId=${row.monthId}&yearId=${row.yearId}"
                                class="btn btn-sm btn-info"><i class="fas fa-eye"></i> </a>`;
                }
                 
                // Pass the required parameters: studentId, monthId, yearId, status
                return getInvoiceActionsDropdown(row.studentId, row.monthId, row.yearId, row.statusCode, row.id);
            }
        }
    );

    const table = $('#invoiceTable').DataTable({
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Invoice/LoadStudentsInvoices",
            type: "POST",
            data: function (d) {
                d.studentId = $('#StudentId').val();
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
        order: [[appUser.isAdmin ? 9 : 8, "desc"]],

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

    // Select all checkbox
    if (appUser.isAdmin) {
        $('#selectAll').on('change', function () {
            const isChecked = $(this).is(':checked');
            $('.row-checkbox').prop('checked', isChecked);
        });
    }

    // Reload when filters change
    $('#StudentId, #MonthId, #YearId, #InvoiceStatusId').on('change', function () {
        table.ajax.reload();
    });


    // Navigate to previous student
    $('#btnPrevStudent').click(function () {
        let currentCode = $('#txtStudentCode').val();
        // Logic to get previous student code
        loadStudentByCode(currentCode, 'prev');
    });

    // Navigate to next student
    $('#btnNextStudent').click(function () {
        let currentCode = $('#txtStudentCode').val();
        // Logic to get next student code
        loadStudentByCode(currentCode, 'next');
    });

    // Handle Enter key in textbox
    $('#txtStudentCode').keypress(function (e) {
        if (e.which === 13) { // Enter key
            let code = $(this).val();
            loadStudentByCode(code, 'current');
        }
    });

});



function reloadInvoiceTable() {
    $('#invoiceTable').DataTable().ajax.reload(null, false); // reload without resetting pagination
}



