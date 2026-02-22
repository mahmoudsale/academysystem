$(function () {
    $('#postTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Post/LoadAllPosts",
            "type": "POST",
        },
        "columns": [
            { "data": "id" },
            { "data": "headerAr" },
            { "data": "headerEng" },
            {
                "data": "Status",
                "title": "Status",
                "render": function (data, type, row) {
                    return data === 1 ? 'Draft' : 'Published';
                }
            },
            {
                "data": null, 
                "orderable": false,
                "render": function (data, type, row) { 
                    const menuItems = [];

                    // Edit
                    menuItems.push(`
                        <li>
                            <a class="dropdown-item text-primary"
                               href="/Post/Update?id=${row.id}">
                               <i class="fas fa-edit m-2"></i> Edit
                            </a>
                        </li>
                    `);

                    // Delete
                    menuItems.push(`
                        <li>
                            <a class="dropdown-item text-danger open-modal"
                               href="javascript:void(0)"
                               data-url="/Post/DeletePost?id=${row.id}"
                               data-title="Delete Post"
                               data-size="modal"
                               data-callback='{"fn":"reloadPostTable"}'>
                               <i class="fas fa-trash m-2"></i> Delete
                            </a>
                        </li>
                    `);
                     
                    // Publish / Draft toggle
                    if (row.status === 1) { // Draft
                        menuItems.push(`
                            <li>
                                <a class="dropdown-item text-success open-modal"
                                   href="javascript:void(0)"
                                   data-url="/Post/PublishPost?id=${row.id}"
                                   data-title="Publish Post"
                                   data-size="modal"
                                   data-callback='{"fn":"reloadPostTable"}'>
                                   <i class="fas fa-upload m-2"></i> Publish
                                </a>
                            </li>
                        `);
                    } else if (row.status === 2) { // Published
                        menuItems.push(`
                            <li>
                                <a class="dropdown-item text-info open-modal"
                                   href="javascript:void(0)"
                                   data-url="/Post/PublishPost?id=${row.id}" 
                                   data-title="Set Draft"
                                   data-size="modal"
                                   data-callback='{"fn":"reloadPostTable"}'>
                                   <i class="fas fa-pencil-alt m-2"></i> Draft
                                </a>
                            </li>
                        `);
                    }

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
});
