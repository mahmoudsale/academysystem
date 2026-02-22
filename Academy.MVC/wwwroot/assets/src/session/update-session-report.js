  

(function () {

    const t = translations.General;

    // store file state globally so form submission can access it
    const selectedFilesMap = new WeakMap();

    function initFileInputs(container = document) {
        const fileInput = container.querySelector('#fileInput');
        if (!fileInput || selectedFilesMap.has(fileInput)) return;

        const tableContainer = container.querySelector('#attachmentsTableContainer');
        const tableBody = container.querySelector('#attachmentsTableBody');
        const noAttachmentsMessage = container.querySelector('#noAttachmentsMessage');

        let selectedFiles = [];
        selectedFilesMap.set(fileInput, { selectedFiles });

        // Handle file selection
        fileInput.addEventListener('change', function (e) {
            const newFiles = Array.from(e.target.files || []);
            selectedFiles = selectedFiles.concat(newFiles);

            // Remove duplicates
            selectedFiles = selectedFiles.filter((file, i, arr) =>
                arr.findIndex(f => f.name === file.name && f.size === file.size) === i
            );

            selectedFilesMap.set(fileInput, { selectedFiles });

            // Update input.files
            const dt = new DataTransfer();
            selectedFiles.forEach(f => dt.items.add(f));
            fileInput.files = dt.files;

            renderAllAttachments(tableBody, selectedFiles);
            updateVisibility(tableContainer, noAttachmentsMessage, tableBody);
        });
         
        // Attachment deletion handler
        tableBody.addEventListener('click', function (e) {
            const btn = e.target.closest('.btn-remove-attachment');
            if (!btn) return;

            e.preventDefault();
            e.stopPropagation();

            const type = btn.dataset.type;
            const row = btn.closest('tr');

            if (type === 'existing') {
                // Show confirmation only for existing attachments
                confirmActionCustom(
                    t.ConfrimrDelete,
                    t.PermanentlyDeleted,
                    function ok() {
                        // Yes clicked
                        const id = btn.dataset.id;
                        $.post('/Session/DeleteAttachment', { id: id }, function (res) {
                            if (res.success) {
                                row.remove();
                                updateVisibility(tableContainer, noAttachmentsMessage, tableBody);
                                Swal.fire(t.Deleted, t.DeletedSuccesfuly, 'success');
                            } else {
                                Swal.fire(t.Deleted, t.DeletedFaild, 'error');
                            }
                        });
                    },
                    function cancel() {
                        // Cancel clicked
                        console.log('Deletion canceled by user');
                    }
                );
            } else if (type === 'new') {
                // Directly remove new files without confirmation
                const index = parseInt(btn.dataset.index, 10);
                removeNewFile(fileInput, index, tableBody);
                updateVisibility(tableContainer, noAttachmentsMessage, tableBody);
                Swal.fire('Deleted!', 'Attachment removed successfully.', 'success');
            }
        });

    }

    function renderAllAttachments(tableBody, selectedFiles) {
        tableBody.querySelectorAll('tr[data-type="new"]').forEach(tr => tr.remove());

        selectedFiles.forEach((file, index) => {
            const tr = document.createElement('tr');
            tr.dataset.type = "new";

            tr.innerHTML = `
                <td>${file.name}</td>
                <td>${formatFileSize(file.size)}</td>
                <td>New</td>
                <td>
                    <button type="button" class="btn btn-danger btn-sm btn-remove-attachment"
                            data-type="new" data-index="${index}">
                         <i class="fas fa-trash"></i>
                    </button>
                </td>
            `;
            tableBody.appendChild(tr);
        });
    }

    function removeNewFile(fileInput, index, tableBody) {
        const state = selectedFilesMap.get(fileInput);
        if (!state) return;

        const selectedFiles = state.selectedFiles;
        selectedFiles.splice(index, 1);

        const dt = new DataTransfer();
        selectedFiles.forEach(f => dt.items.add(f));
        fileInput.files = dt.files;

        selectedFilesMap.set(fileInput, { selectedFiles });
        renderAllAttachments(tableBody, selectedFiles);
    }

    function formatFileSize(bytes) {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB', 'GB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    }

    function updateVisibility(tableContainer, noAttachmentsMessage, tableBody) {
        const hasRows = tableBody.querySelectorAll('tr').length > 0;
        if (hasRows) {
            tableContainer.classList.remove('d-none');
            if (noAttachmentsMessage) noAttachmentsMessage.style.display = 'none';
        } else {
            tableContainer.classList.add('d-none');
            if (noAttachmentsMessage) noAttachmentsMessage.style.display = 'block';
        }
    }

    // Public API
    window.UpdateSessionHomeWork = {
        selectedFilesMap, // expose global state
        initJavaScriptForUpdateSessionHomeWork: function (container) {
            initFileInputs(container || document);
        }
    };
})();
