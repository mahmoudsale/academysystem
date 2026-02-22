$(document).ready(function () {
    $('#documentTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Document/LoadAllDocuments",
            "type": "POST"
        },
        "columns": [
            { "data": "titleAr" },
            { "data": "titleEng" },
            { "data": "descriptionAr" },
            { "data": "descriptionEng" },
            { "data": "documentCategoryTitleAr" },
            {
                "data": null,
                "render": function (data, type, row) {
                    return '<a href="/Document/Update/' + row.id + '" class="btn btn-sm btn-warning"><i class="fas fa-edit"></i> Edit</a> ' +
                        '<button class="btn btn-sm btn-danger delete-btn" data-id="' + row.id + '"><i class="fas fa-trash"></i> Delete</button>';
                },
                "orderable": false
            }
        ]
    });

    // Handle delete
    $('#documentTable').on('click', '.delete-btn', function () {
        var id = $(this).data('id');
        $('#confirmActionModal').modal('show');
        $('#confirmActionBtn').off('click').on('click', function () {
            $.ajax({
                url: '/Document/Delete',
                type: 'POST',
                data: { Id: id },
                success: function (response) {
                    if (response.success) {
                        $('#documentTable').DataTable().ajax.reload();
                    } else {
                        alert(response.message);
                    }
                    $('#confirmActionModal').modal('hide');
                }
            });
        });
    });
});