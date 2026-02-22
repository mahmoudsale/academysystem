//$(function () {
//    $('#priceTable').DataTable({
//        "processing": true,
//        "serverSide": true,
//        "ajax": {
//            "url": "/Price/LoadAllPrices",
//            "type": "POST",
//        },
//        "columns": [
//            { "data": "id" },
//            { "data": "titleAr" },
//            { "data": "titleEng" },
//            { "data": "priceNote" },
//            { "data": "minutesCategory" },
//            { "data": "numberOfClassPerMonth" }

//        ],
//        "responsive": true,
//        "lengthChange": true,
//        "autoWidth": false,
//        "pageLength": 10,
//        "language": {
//            "search": translations.dataTable.search,
//            "lengthMenu": translations.dataTable.lengthMenu,
//            "info": translations.dataTable.info,
//            "infoEmpty": translations.dataTable.infoEmpty,
//            "infoFiltered": translations.dataTable.infoFiltered,
//            "zeroRecords": translations.dataTable.zeroRecords,
//            "emptyTable": translations.dataTable.emptyTable,
//            "paginate": {
//                "first": translations.dataTable.paginate.first,
//                "last": translations.dataTable.paginate.last,
//                "next": translations.dataTable.paginate.next,
//                "previous": translations.dataTable.paginate.previous
//            },
//            "processing": translations.dataTable.processing
//        }
//    });
//});



$(function () {
    $('#priceTable').DataTable({
        "processing": true,
        "serverSide": true,
        "ajax": {
            "url": "/Price/LoadAllPrices",
            "type": "POST",
        },
        "columns": [
            { "data": "id" },
            { "data": "titleAr" },
            { "data": "titleEng" },
            { "data": "priceNote" },
            { "data": "minutesCategory" },
            { "data": "numberOfClassPerMonth" },
            {
                "data": null,
                "orderable": false,
                "render": function (data, type, row) {
                    return getPriceActionsDropdown(row.id);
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

function getPriceActionsDropdown(id) {
    const t = translations.General; // Make sure you define translations for Price if needed
    const menuItems = [];

    // Edit option
    menuItems.push(`
        <li>
            <a class="dropdown-item text-success"
               href="/Price/Update/${id}">
               <i class="fas fa-edit m-2"></i> ${t.Update}
            </a>
        </li>
    `);

    // Delete option (modal)
    menuItems.push(`
        <li>
            <a class="dropdown-item text-danger open-modal"
               href="javascript:void(0)"
               data-url="/Price/DeletePrice/${id}"
               data-title="${t.DeleteConfirmation}"
               data-size="modal"
               data-callback='{"fn":"reloadPriceTable"}'>
               <i class="fas fa-trash m-2"></i> ${t.Delete}
            </a>
        </li>
    `);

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

// Callback function to reload DataTable after delete
function reloadPriceTable() {
    $('#priceTable').DataTable().ajax.reload(null, false);
}
