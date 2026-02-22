$(function () {
    let columns = [
        { "data": "id" },
        {
        "data": "fullName",
            "render": function (data, type, row) {

                // If admin → clickable link
                if (appUser.isAdmin === true) {
                    return `<a href="/Student/Profile/${row.id}" class="text-primary text-decoration-underline">${data}</a>`;
                }

                // If not admin → plain text
                return `<span>${data}</span>`;
            }
        },
        { "data": "email" },
        { "data": "phone" },
        {
            "data": "isActive",
            "render": function (data, type, row) {
                const isArabic = appUser.isArabic === true; // assuming your row contains this flag

                if (data) {
                    return isArabic
                        ? '<span class="badge bg-success">نشط</span>'
                        : '<span class="badge bg-success">Active</span>';
                } else {
                    return isArabic
                        ? '<span class="badge bg-danger">غير نشط</span>'
                        : '<span class="badge bg-danger">Inactive</span>';
                }
            }
        },

        { "data": "language" },
        
    ];
    if (appUser.isAdmin) {
         columns.push(
            { data: "currentBalance" },
            {
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    return getStudentActionsDropdown(row.id, row.isActive);
                }
            }
    );
        }
    $('#studentTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Student/LoadAllStudents", // Controller Action
            "type": "POST",
            "data": function (d) {
                // Optional filters if needed
                d.academyId = $('#AcademyId').val();
            }
        },
        "columns": columns,
        "responsive": true,
        "lengthChange": true,
        "autoWidth": false,
        "pageLength": 10,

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
    window.reloadStudentTable = function () {
        $('#studentTable').DataTable().ajax.reload(null, false); // reload without resetting pagination
    }

    function getStudentActionsDropdown(studentId, isActive) {
        const t = translations.Student;
        return `
        <div class="dropdown text-center">
            <button class="btn btn-link p-0 rounded-circle d-flex align-items-center justify-content-center"
                    type="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false"
                    style="width: 32px; height: 32px; background-color: #444;">
                <i class="fas fa-ellipsis-v text-white"></i>
            </button>
            <ul class="dropdown-menu dropdown-menu-right shadow-sm">
                <li>
                    <a class="dropdown-item text-primary"
                       href="/Student/Update/${studentId}">
                       <i class="fas fa-edit m-2"></i> ${t.Edit}
                    </a>
                </li> 
                <li>
                    <a class="dropdown-item ${isActive ? 'text-warning' : 'text-success'} open-modal"
                       href="javascript:void(0)"
                       data-url="/Student/ActivateDeActivateStudent/${studentId}"
                       data-title="${isActive ? t.DeActivate : t.Activate}"
                       data-size="modal"
                       data-callback='{"fn":"reloadStudentTable"}'>
                       <i class="fas ${isActive ? 'fa-user-slash' : 'fa-user-check'} m-2"></i> ${isActive ? t.DeActivate : t.Activate}
                    </a>
                </li>
                 <!-- Add Account -->
                    <li>
                        <a class="dropdown-item text-info open-modal"
                           href="javascript:void(0)"
                           data-url="/Account/AddAccount?Id=${studentId}&Type=2"
                           data-title="${t.AddAccount}"
                           data-size="modal"
                           data-callback='{"fn":"reloadStudentTable"}'>
                           <i class="fas fa-user-plus m-2"></i> ${t.AddAccount}
                        </a>
                    </li>

                     <!-- Modify Balance -->
                    <li>
                        <a class="dropdown-item text-secondary open-modal"
                           href="javascript:void(0)"
                           data-url="/Student/ModifyBalance/${studentId}"
                           data-title="${t.EditBalance}"
                           data-size="modal"
                           data-callback='{"fn":"reloadStudentTable"}'>
                           <i class="fas fa-wallet m-2"></i> ${t.EditBalance}
                        </a>
                    </li>
            </ul>
        </div>
    `;
    }







    //$(document).on("click", "#btnExportExcel", function (e) {
    //    e.preventDefault();

    //    const url = $(this).data("url");

    //    // Option 1: simplest → just open the download
    //    window.location.href = url;

    //    // Option 2: optional → show loading message before download
    //    /*
    //    showLoading("Preparing Excel file...");
    //    setTimeout(() => { window.location.href = url; hideLoading(); }, 800);
    //    */
    //});

    $(document).on("click", "#btnExportExcel", function (e) {
        e.preventDefault();

        const url = $(this).data("url");

        // ✅ Show loading spinner or message
        showLoading("جاري تجهيز ملف Excel...");

        // Wait a moment before download starts (to display loader)
        setTimeout(() => {
            window.location.href = url;

            // ✅ Hide loading after short delay (file will download automatically)
            setTimeout(hideLoading, 2000);
        }, 500);
    });


    $(document).on("click", "#btnExportPdf", function (e) {
        e.preventDefault();

        const url = $(this).data("url");

        // Option 1: simplest → just open the download
        window.location.href = url;

        // Option 2: optional → show loading message before download
        /*
        showLoading("Preparing Excel file...");
        setTimeout(() => { window.location.href = url; hideLoading(); }, 800);
        */
    });
});
