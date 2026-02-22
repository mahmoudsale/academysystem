 
$(document).ready(function () { 
    $("#dashboard-summary-container").load("/Home/DashboardSummary", function () {
        //hideLoading("#dashboard-summary-container");
    });
     
    $("#today-session-container").load("/Home/LoadSessionList", function () { 
        initializeSessionTable(); // Initialize DataTable after loading

        // Initialize Select2 for all selects inside this container
        $('#today-session-container').find('.select2').select2({  
            width: '100%'
        });
         
        $('#TeacherId, #StudentId, #AttendenceStatusId, #MonthId, #YearId').on('change', function () {
            reloadSessionTable();
        });
    });
});

 

 

// ✅ Initialize DataTable
function initializeSessionTable() {


    // Define base columns
    var columns = [
        {
            "data": "id"
        },
        {
            "data": (window.appUser.isTeacher) ? "date" :
                (window.appUser.isStudent) ? "dateStudent" : "adminDate",

            "render": function (data) {
                if (!data) return "";
                const date = new Date(data);
                const dateStr = date.toLocaleDateString();
                const timeStr = date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
                return `${dateStr} (${timeStr})`;
            }
        }
    ];

    // Add columns conditionally based on user role
    if (window.appUser.isAdmin) {

        columns.push(
            {
                "data": "teacherName",
                "render": function (data, type, row) {
                    return `<a href="/Teacher/Profile/${row.teacherId}" class="text-primary text-decoration-underline">${data}</a>`;
                }
            },
            {
                "data": "studentName",
                "render": function (data, type, row) {
                    return `<a href="/Student/Profile/${row.studentId}" class="text-primary text-decoration-underline">${data}</a>`;
                }
            }
        );

    } else if (window.appUser.isTeacher) {

        columns.push({
            "data": "studentName",
            "render": function (data) {
                return data;
            }
        });

    } else if (window.appUser.isStudent) {

        columns.push({
            "data": "teacherName",
            "render": function (data) {
                return data;
            }
        });
    }

    // Add remaining shared columns
    columns.push(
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
    );
    var table = $('#sessionTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Home/LoadSessionListData",
            "type": "POST",
            "data": function (d) {
                d.teacherId = $('#TeacherId').val();
                d.studentId = $('#StudentId').val();
                d.attendenceStatusId = $('#AttendenceStatusId').val();
                d.monthId = $('#MonthId').val();
                d.yearId= $('#YearId').val();
            },
            beforeSend: function () {
                //showLoading("#today-session-container");
            },
            complete: function () { 
                //hideLoading("#today-session-container");
            }
        },
        "columns": columns,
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
}
 
function reloadSessionTable() {
    $('#sessionTable').DataTable().ajax.reload(null, false);
}

