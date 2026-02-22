$(function () {
    $('#currencyTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Currency/LoadAllCurrencies", // Controller Action
            "type": "POST"
        },
        "columns": [
            { data: "id"},
            { data: "name" },
            { data: "rate" },
            {
                "data": null, 
                "orderable": false,
                "render": function (data, type, row) {
                    return `
                        <div class="btn-group" role="group">
                            <button class="btn btn-sm btn-primary edit-currency me-2" data-id="${row.id}" title="Edit">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button class="btn btn-sm btn-danger delete-currency" data-id="${row.id}" title="Delete">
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

    // Handle Edit
    $(document).on('click', '.edit-currency', function () {
        const id = $(this).data('id');
        window.location.href = `/Currency/Edit/${id}`;
    });

    // Handle Delete
    $(document).on('click', '.delete-currency', function () {
        const id = $(this).data('id');
        if (confirm('Are you sure you want to delete this currency?')) {
            $.post('/Currency/Delete', { id: id }, function (response) {
                if (response.success) {
                    $('#currencyTable').DataTable().ajax.reload();
                } else {
                    alert(response.message || 'Error deleting currency.');
                }
            });
        }
    });
});
