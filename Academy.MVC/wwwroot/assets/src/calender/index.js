$(function () {
    $('#calenderTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Calender/LoadAllCalenders",
            "type": "POST",
            "data": function (d) {
                d.teacherId = $('#TeacherId').val();
                d.studentId = $('#StudentId').val();
            }
        },
        "columns": [
            { "data": "id" },

            {
                "data": "studentName",
                "render": function (data, type, row) {
                    if (!data) return "";
                    return `<a href="/Student/Profile/${row.studentId}"   class="text-primary fw-bold">${data}</a>`;
                }
            },
            {
                "data": "teacherName",
                "render": function (data, type, row) {
                    if (!data) return "";
                    return `<a href="/Teacher/Profile/${row.teacherId}"  class="text-success fw-bold">${data}</a>`;
                }
            },
            { "data": "courseName" },
            {
                "data": "date",
                "render": function (data) {
                    return data ? new Date(data).toLocaleDateString() : "";
                }
            },
            {
                "data": "creationNote",
                "render": function (data) {
                    return data
                        ? `<span title="${data}">${data.substring(0, 30)}${data.length > 30 ? "..." : ""}</span>`
                        : "";
                }
            },
            { "data": "calenderTotalHours", },
            {
                "data": "calenderTotalAmount",
                "render": function (data) {
                    return data ? `${parseFloat(data).toFixed(2)}` : "0.00";
                }
            },
           
            {
                "data": "calenderStatus",
                "render": function (data, type, row) {
                    const isArabic = appUser.isArabic === true; 
                    if (data === "False") { // 0 means active
                        return isArabic
                            ? '<span class="badge bg-success">نشط</span>'
                            : '<span class="badge bg-success">Active</span>';
                    } else { // 1 (or true) means not active
                        return isArabic
                            ? '<span class="badge bg-danger">غير نشط</span>'
                            : '<span class="badge bg-danger">Inactive</span>';
                    }
                }

            },
            {
                "data": "id",
                "orderable": false,
                "render": function (id, type, row) {
                    return renderActionsDropdown(id, row.calenderStatus);
                }
            }
        ],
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
    $('#TeacherId, #StudentId').on('change', function () { 
        reloadcalenderTable();
    });
});


function reloadcalenderTable() {
    $('#calenderTable').DataTable().ajax.reload(null, false); // reload without resetting pagination
}


function renderActionsDropdown(id, calenderStatus) {
    const t = translations.Calender;
    let actions = `
    <div class="dropdown text-center">
        <button class="btn btn-link p-0 rounded-circle d-flex align-items-center justify-content-center"
                type="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false"
                style="width: 32px; height: 32px; background-color: #444;">
            <i class="fas fa-ellipsis-v text-white"></i>
        </button>
        <ul class="dropdown-menu dropdown-menu-right shadow-sm">
            <li>
                <a class="dropdown-item text-info" href="/Calender/CalenderDetails/${id}" title="View">
                    <i class="fas fa-eye m-2"></i>  ${t.View}
                </a>
            </li>`;

    // Add "Activate" only if calenderStatus is false (0 / active)
    if (calenderStatus === "False") {
        actions += `
            <li>
                <a class="dropdown-item text-danger open-modal"
                   href="javascript:void(0)"
                   data-url="/Calender/Delete/${id}"
                   data-title="${t.DeleteConfirmation}"
                   data-size="modal"
                   data-callback='{"fn":"reloadcalenderTable"}'>
                   <i class="fas fa-trash-alt m-2"></i> ${t.Delete}
                </a>
            </li>`;
    }

    // Add "Delete" only if calenderStatus is true (1 / not active)
    if (calenderStatus === "True") {
        
        actions += `
            <li>
                <a class="dropdown-item text-success open-modal"
                   href="javascript:void(0)"
                   data-url="/Calender/Activate/${id}"
                   data-title="${t.ActivateConfirmation}"
                   data-size="modal"
                   data-callback='{"fn":"reloadcalenderTable"}'>
                   <i class="fas fa-check m-2"></i> ${t.Activate}
                </a>
            </li>`;
    }

    actions += `</ul></div>`;
    return actions;
}



