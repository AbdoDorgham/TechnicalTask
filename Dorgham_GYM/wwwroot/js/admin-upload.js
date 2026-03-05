/**
 * Admin Image Upload
 * Uploads image immediately on selection via AJAX to /Admin/ProductManagement/UploadTemp
 * Stores the returned temp path in a hidden field so validation failures don't lose the image
 */
function handleImageUpload(input) {
    if (!input.files || !input.files[0]) return;

    var file       = input.files[0];
    var preview    = document.getElementById('imagePreview');
    var placeholder = document.getElementById('uploadPlaceholder');
    var status     = document.getElementById('uploadStatus');
    var tempField  = document.getElementById('tempImagePath');

    // Show local preview immediately for responsiveness
    var reader = new FileReader();
    reader.onload = function (e) {
        preview.src = e.target.result;
        preview.style.display = 'block';
        if (placeholder) placeholder.style.display = 'none';
    };
    reader.readAsDataURL(file);

    // Show uploading status
    setStatus(status, 'uploading', '<i class="fas fa-spinner fa-spin me-1"></i> Uploading...');

    // AJAX upload to temp endpoint
    var formData = new FormData();
    formData.append('imageFile', file);

    // Read antiforgery token from the form
    var token = document.querySelector('input[name="__RequestVerificationToken"]');

    fetch('/Admin/ProductManagement/UploadTemp', {
        method: 'POST',
        headers: token ? { 'RequestVerificationToken': token.value } : {},
        body: formData
    })
    .then(function (response) {
        return response.json().then(function (data) {
            return { ok: response.ok, data: data };
        });
    })
    .then(function (result) {
        if (result.ok && result.data.tempPath) {
            tempField.value = result.data.tempPath;
            setStatus(status, 'success', '<i class="fas fa-check-circle me-1"></i> Image ready');
        } else {
            tempField.value = '';
            preview.style.display = 'none';
            if (placeholder) placeholder.style.display = 'flex';
            setStatus(status, 'error', '<i class="fas fa-exclamation-circle me-1"></i> ' + (result.data.error || 'Upload failed.'));
        }
    })
    .catch(function () {
        tempField.value = '';
        setStatus(status, 'error', '<i class="fas fa-exclamation-circle me-1"></i> Upload failed. Please try again.');
    });
}

function setStatus(el, type, html) {
    if (!el) return;
    var colors = { uploading: '#6b7280', success: '#059669', error: '#dc2626' };
    el.style.color = colors[type] || '#6b7280';
    el.innerHTML = html;
}
