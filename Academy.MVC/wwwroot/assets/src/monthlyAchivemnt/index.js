$(function () {
    $('#monthlyAchievementTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/MonthlyAchivement/LoadAllMonthlyIAchivement", // Controller action to load data
            "type": "POST", 
             "data": function (d) {
                d.teacherId = $('#TeacherId').val();
                d.studentId = $('#StudentId').val();
                d.reportStatusId = $('#ReportStatusId').val();
                d.yearId = $('#YearId').val();
                d.monthId = $('#MonthId').val();
            }
        },
        "columns": [
            { "data": "id" },
            { data: appUser.isArabic ? "monthNameAr" : "monthNameEng" },
            { "data": "year" },
            { "data": "studentName" },
            { "data": "teacherName" } ,
            {
                data: "status", // actual value (0, 1, 2)
                render: function (data, type, row) {
                    let badgeClass = "badge bg-secondary";
                    let statusTitle = appUser.isArabic ? row.statusTitleArabic : row.statusTitleEnglish;

                    switch (data) {
                        case 0:
                            badgeClass = "badge bg-secondary"; // "New" / "جديد"
                            break;
                        case 1:
                            badgeClass = "badge bg-success"; // "Approved" / "موافقة"
                            break;
                        case 2:
                            badgeClass = "badge bg-danger"; // "Closed" / "مغلق"
                            break;
                    }

                    return `<span class="${badgeClass}">${statusTitle}</span>`;
                }
            },

            {
                "data": "id", 
                "orderable": false,
                "searchable": false,
                "render": function (data, type, row) {
                    return getMonthlyAchievementActions(row);
                }
            }
        ],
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
    // Reload DataTable when any filter changes
    $('#TeacherId, #StudentId, #ReportStatusId, #YearId, #MonthId').on('change', function () {
        reloadmonthlyAchievementTable();
    });
    function reloadmonthlyAchievementTable() {
        $('#monthlyAchievementTable').DataTable().ajax.reload();
    }
}); 
function getMonthlyAchievementActions(row) {
 
    const id = row.id;
    const t = translations.MonthlyReport;
    const menuItems = [];

    // ✅ Edit (normal link, no modal)
    menuItems.push(`
        <li>
            <a class="dropdown-item text-primary"
               href="/MonthlyAchivement/Update/${id}">
               <i class="fas fa-edit m-2"></i> ${t.Edit}
            </a>
        </li>
    `);

    // ✅ View (modal)
    menuItems.push(`
        <li>
            <a class="dropdown-item text-info open-modal"
               href="javascript:void(0)"
               data-url="/MonthlyAchivement/View/${id}"
               data-title="${t.View}"
               data-size="modal-lg"
               data-callback='{"fn":"reloadMonthlyTable"}'>
               <i class="fas fa-eye m-2"></i> ${t.View}
            </a>
        </li>
    `);
    // ✅ Approve (modal) — only for new reports and admin
    if (row.status === 0 && appUser.isAdmin) {
        menuItems.push(`
        <li>
            <a class="dropdown-item text-success open-modal"
               href="javascript:void(0)"
               data-url="/MonthlyAchivement/Approve/${id}"
               data-title="${t.Appprove}"
               data-size="modal-sm"
               data-callback='{"fn":"reloadMonthlyTable"}'>
               <i class="fas fa-check m-2"></i> ${t.Appprove}
            </a>
        </li>
    `);
    }


    // ✅ Delete (modal) — only for new reports and admin/teacher
    if (row.status === 0 && (appUser.isAdmin || appUser.isTeacher)) {
        menuItems.push(`
        <li>
            <a class="dropdown-item text-danger open-modal"
               href="javascript:void(0)"
               data-url="/MonthlyAchivement/Delete/${id}"
               data-title="${t.Delete}"
               data-size="modal-sm"
               data-callback='{"fn":"reloadMonthlyTable"}'>
               <i class="fas fa-trash-alt m-2"></i> ${t.Delete}
            </a>
        </li>
    `);
    }


    // ✅ Dropdown Wrapper
    return `
        <div class="dropdown text-center">
            <button class="btn btn-link p-0 rounded-circle d-flex align-items-center justify-content-center"
                    type="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false"
                    style="width: 32px; height: 32px; background-color: #444;">
                <i class="fas fa-ellipsis-v text-white"></i>
            </button>
            <ul class="dropdown-menu dropdown-menu-right shadow-sm">
                ${menuItems.join('')}
            </ul>
        </div>
    `;
}


 