$(function () {
    $('#example1').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Teacher/LoadAllTeachers", // Controller Action
            "type": "POST",
            "data": function (d) {
                // Optional custom filters
                d.teacherId = $('#TeacherId').val();
                d.studentId = $('#StudentId').val();
            }
        },
        "columns": [
            { "data": "fullName", "title": "Full Name" },
            { "data": "email", "title": "Email" },
            { "data": "phone", "title": "Phone" },
            { "data": "teacherHourAmount", "title": "Hourly Rate" },
            {
                "data": "zoomLink",
                "title": "Zoom Link",
                "render": function (data, type, row) {
                    return data ? `<a href="${data}" target="_blank">Join</a>` : '';
                }
            },
            {
                "data": "isActive",
                "title": "Active",
                "render": function (data, type, row) {
                    return data ? 'Yes' : 'No';
                }
            },
            { "data": "relatedAcademy", "title": "Academy" }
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
});
