$(document).ready(function () {
     

    // Trigger AJAX when MonthlyClasses tab becomes active
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
    
        var target = $(e.target).attr("href");
        if (target === "#Invoices") {
            fillfamilyProfileinvoiceTable();
        }
    });

});


 
function fillfamilyProfileinvoiceTable() {
  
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
                return getInvoiceActionsDropdown(row.studentId, row.monthId, row.yearId, row.statusCode, row.id, reloadfamilyInvoiceTable);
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
                d.familyId = userContextIt;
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
        reloadfamilyInvoiceTable();
    });
}

 
function reloadfamilyInvoiceTable() {
    $('#studentProfileinvoiceTable').DataTable().ajax.reload(null, false); // reload without resetting pagination
}

