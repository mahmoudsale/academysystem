// endsession.js
(function () {
    // store state per file input element
    const fileStateMap = new WeakMap();

    function initFileInputs(container = document) {
        // find file inputs inside container (modal body)
        const fileInputs = container.querySelectorAll('#fileInput');

        fileInputs.forEach(fileInput => {
            // don't initialize twice for same element
            if (fileStateMap.has(fileInput)) return;

            const fileTableBody = container.querySelector('#fileTableBody');
            const fileTableContainer = container.querySelector('#fileTableContainer');

            let selectedFiles = [];
            fileStateMap.set(fileInput, { selectedFiles });

            fileInput.addEventListener('change', function (e) {
                const newFiles = Array.from(e.target.files || []);
                selectedFiles = selectedFiles.concat(newFiles);

                // dedupe by name+size (optional)
                selectedFiles = selectedFiles.filter((file, i, arr) =>
                    arr.findIndex(f => f.name === file.name && f.size === file.size) === i
                );

                // update stored state
                fileStateMap.set(fileInput, { selectedFiles });

                // update input.files to reflect merged list
                const dt = new DataTransfer();
                selectedFiles.forEach(f => dt.items.add(f));
                fileInput.files = dt.files;

                renderFileTable(fileInput, selectedFiles, fileTableBody, fileTableContainer);
            });

            // use delegated delete handler on container so buttons work
            if (fileTableBody) {
                fileTableBody.addEventListener('click', function (ev) {
                    if (ev.target && ev.target.matches('.btn-file-delete')) {
                        const idx = parseInt(ev.target.dataset.index, 10);
                        removeFile(fileInput, idx);
                    }
                });
            }
        });
    }

    function renderFileTable(fileInput, selectedFiles, fileTableBody, fileTableContainer) {
        if (!fileTableBody || !fileTableContainer) return;
        fileTableBody.innerHTML = '';

        if (selectedFiles.length > 0) {
            fileTableContainer.style.display = 'block';
            selectedFiles.forEach((file, index) => {
                const tr = document.createElement('tr');

                const tdName = document.createElement('td');
                tdName.textContent = file.name;
                tr.appendChild(tdName);

                const tdSize = document.createElement('td');
                tdSize.textContent = formatFileSize(file.size);
                tr.appendChild(tdSize);

                const tdAction = document.createElement('td');
                tdAction.innerHTML = `<button type="button" class="btn btn-danger btn-sm btn-file-delete" data-index="${index}">
                <i class="fas fa-trash"></i>
                </button>`;
                tr.appendChild(tdAction);

                fileTableBody.appendChild(tr);
            });
        } else {
            fileTableContainer.style.display = 'none';
        }
    }

    function removeFile(fileInput, index) {
        const state = fileStateMap.get(fileInput) || { selectedFiles: [] };
        const selectedFiles = state.selectedFiles || [];
        if (index < 0 || index >= selectedFiles.length) return;
        selectedFiles.splice(index, 1);

        // update input.files
        const dt = new DataTransfer();
        selectedFiles.forEach(f => dt.items.add(f));
        fileInput.files = dt.files;

        // re-render
        const container = fileInput.closest('.modal') || document;
        const fileTableBody = container.querySelector('#fileTableBody');
        const fileTableContainer = container.querySelector('#fileTableContainer');
        fileStateMap.set(fileInput, { selectedFiles });
        renderFileTable(fileInput, selectedFiles, fileTableBody, fileTableContainer);
    }

    function formatFileSize(bytes) {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB', 'GB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    }

    // public API
    window.EndSessionModal = {
        init: function (container) {
            // container: element where partial was inserted (e.g. modal body)
            initFileInputs(container || document);
        }
    };
})();


