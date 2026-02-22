$(function () {

    // Define base columns
    var columns = [
        {
            "data": "id"
        },
        {
            "data": "dateStudent", // Always use dateStudent
            "render": function (data) {
                if (!data) return "";
                const date = new Date(data);
                const dateStr = date.toLocaleDateString();
                const timeStr = date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
                return `${dateStr} (${timeStr})`;
            }
        },
        {
            "data": "teacherName", // Always show teacherName
            "render": function (data) {
                return data;
            }
        }, 
        { "data": "sessionDurationForStudent" },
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
        }
    ];

    $('#calenderDetailsSessionsList').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Session/LoadCalenderDetailsSessionsList?CalenderId=" + calenderId +"", // Controller Action returning SessionResponseDto
            "type": "POST",
            "data": function (d) {
                // Optional filters
                d.teacherId = $('#TeacherId').val();
                d.studentId = $('#StudentId').val();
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
});

function reloadSessionTable() {
    $('#calenderDetailsSessionsList').DataTable().ajax.reload(null, false); // reload without resetting pagination
}

function deleteSession(id) {
    if (confirm("Are you sure you want to delete this session?")) {
        $.ajax({
            url: `/Session/Delete/${id}`,
            type: "POST",
            success: function (res) {
                if (res.success) {
                    toastr.success("Session deleted successfully");
                    $('#sessionTable').DataTable().ajax.reload();
                } else {
                    toastr.error(res.message || "Failed to delete session");
                }
            },
            error: function () {
                toastr.error("Error deleting session");
            }
        });
    }
}

 
