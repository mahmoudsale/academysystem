$(function () {
    $('#example1').DataTable({
        processing: true,
        serverSide: true,
        ajax: {
            url: "/Teacher/LoadAllTeachers",
            type: "POST",
            data: function (d) {
                d.teacherId = $('#TeacherId').val();
                d.studentId = $('#StudentId').val();
            }
        },
        columns: [
            {
                data: "fullName", 
                render: function (data, type, row) {
                    if (type === 'display') {
                        return `<a href="/Teacher/Profile/${row.id}" class="text-primary fw-bold teacher-link">${data}</a>`;
                    }
                    return data;
                }
            },

            { data: "email"  },
            { data: "phone" },
            {
                data: "teacherHourAmount", 
                render: function (data) {
                    return data ? `${data.toFixed(2)} SAR` : '-';
                }
            }, 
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
            {
                data: null, 
                orderable: false,
                render: function (data, type, row) {
                    const t = translations.Student;
                    const isActive = row.isActive;
                    const activeText = isActive ? t.DeActivate : t.Activate;
                    const activeClass = isActive ? "text-danger" : "text-success";
                    const activeIcon = isActive ? "fas fa-user-slash" : "fas fa-user-check";

                    return getTeacherActionsDropdown(row.id, row.isActive);
                }
            }
        ],
        responsive: true,
        lengthChange: true,
        autoWidth: false,
        pageLength: 10,
        language: {
            search: "Search:",
            lengthMenu: "Show _MENU_ entries",
            info: "Showing _START_ to _END_ of _TOTAL_ entries",
            paginate: {
                previous: "Prev",
                next: "Next"
            }
        }
    });


    window.reloadTeacherTable = function () {
        $('#example1').DataTable().ajax.reload(null, false);
    }
    function getTeacherActionsDropdown(teacherId, isActive) {
        const t = translations.Teacher;
        return `
            <div class="dropdown text-center">
                <button class="btn btn-link p-0 rounded-circle d-flex align-items-center justify-content-center"
                        type="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false"
                        style="width: 32px; height: 32px; background-color: #444;">
                    <i class="fas fa-ellipsis-v text-white"></i>
                </button>
                <ul class="dropdown-menu dropdown-menu-right shadow-sm">

                    <!-- Edit -->
                    <li>
                        <a class="dropdown-item text-primary"
                           href="/Teacher/Update/${teacherId}">
                           <i class="fas fa-edit m-2"></i> ${t.Edit}
                        </a>
                    </li>
             

                    <!-- Activate / Deactivate -->
                    <li>
                        <a class="dropdown-item ${isActive ? 'text-warning' : 'text-success'} open-modal"
                           href="javascript:void(0)"
                           data-url="/Teacher/ActivateDeActivateTeacher/${teacherId}"
                           data-title="${isActive ? t.DeActivate  : t.DeActivate}"
                           data-size="modal"
                           data-callback='{"fn":"reloadTeacherTable"}'>
                           <i class="fas ${isActive ? 'fa-user-slash' : 'fa-user-check'} m-2"></i> ${isActive ? t.DeActivate : t.Activate}
                        </a>
                    </li>


                     <!-- Add Account -->
                    <li>
                        <a class="dropdown-item text-info open-modal"
                           href="javascript:void(0)"
                           data-url="/Account/AddAccount?Id=${teacherId}&Type=1"
                           data-title="${t.AddAccount}"
                           data-size="modal"
                           data-callback='{"fn":"reloadTeacherTable"}'>
                           <i class="fas fa-user-plus m-2"></i> ${t.AddAccount}
                        </a>
                    </li>

                </ul>
            </div>
            `;
    }

      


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
