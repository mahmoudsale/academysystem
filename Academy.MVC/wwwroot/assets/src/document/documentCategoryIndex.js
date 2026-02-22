$(document).ready(function () {
    $('#documentCategoryTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Document/LoadAllDocumentCategories",
            "type": "POST"
        },
        "columns": [
            { "data": "titleAr" },
            { "data": "titleEng" },
            {
                "data": null,
                "render": function (data, type, row) {
                    return '<a href="/Document/DocumentCategoryUpdate/' + row.id + '" class="btn btn-sm btn-warning"><i class="fas fa-edit"></i> Edit</a> ' +
                        '<button class="btn btn-sm btn-danger delete-btn" data-id="' + row.id + '"><i class="fas fa-trash"></i> Delete</button>';
                },
                "orderable": false
            }
        ]
    });

    // Handle delete
    $('#documentCategoryTable').on('click', '.delete-btn', function () {
        var id = $(this).data('id');
        $('#confirmActionModal').modal('show');
        $('#confirmActionBtn').off('click').on('click', function () {
            $.ajax({
                url: '/Document/DocumentCategoryDelete',
                type: 'POST',
                data: { Id: id },
                success: function (response) {
                    if (response.success) {
                        $('#documentCategoryTable').DataTable().ajax.reload();
                    } else {
                        alert(response.message);
                    }
                    $('#confirmActionModal').modal('hide');
                }
            });
        });
    });
});