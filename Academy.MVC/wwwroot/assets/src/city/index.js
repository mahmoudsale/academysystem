$(function () {
    $('#cityTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/City/LoadAllCities", // Controller Action
            "type": "POST"
        },
        "columns": [
            { data: "id" },
            { data: "cityName" },
            { data: "timeZoneName" },
            {
                "data": null, 
                "orderable": false,
                "render": function (data, type, row) {
                    return `
                        <div class="btn-group" role="group">
                            <button class="btn btn-sm btn-primary edit-city me-2" data-id="${row.id}" title="Edit">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button class="btn btn-sm btn-danger delete-city" data-id="${row.id}" title="Delete">
                                <i class="fas fa-trash-alt"></i>
                            </button>
                        </div>
                    `;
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

    // 🟢 Optional event handlers for edit/delete
    $(document).on('click', '.edit-city', function () {
        const id = $(this).data('id');
        window.location.href = `/City/Update/${id}`;
    });

    $(document).on('click', '.delete-city', function () {
        const id = $(this).data('id');
        if (confirm('Are you sure you want to delete this city?')) {
            $.post('/City/Delete', { id: id }, function (response) {
                if (response.success) {
                    $('#cityTable').DataTable().ajax.reload();
                } else {
                    alert(response.message || 'Error deleting city.');
                }
            });
        }
    });
});
