var TransferImage = function () {

    bindImageSubmit = function () {
        $("#transferImageUpoadForm").on('submit', function (e) {
            e.preventDefault();
            var form = $("#transferImageUpoadForm");
            var token = $('input[name="__RequestVerificationToken"]').val();
            var checkedIds = [];
            $('#transferImageUpoadForm input[name="DeleteImage"]:checked').each(function () {
                checkedIds.push($(this).val());
            });
            var formData = new FormData(form.get(0));

            var dropZoneContainer = "#transferImageContainer";
            var myDropzone = Dropzone.forElement(dropZoneContainer);
            var queuedFiles = myDropzone.getQueuedFiles();

            if (queuedFiles.length > 0) {
                for (var i = 0; i < queuedFiles.length; i++) {
                    formData.append("Files", queuedFiles[i]);
                }
            }
            if (checkedIds.length > 0) {
                for (var d = 0; d < checkedIds.length; d++) {
                    formData.append("DeletedFile", checkedIds[d]);
                }
            }

            ajaxCall({
                url: '/SuperAdmin/TransferDetail/UploadImages',
                type: 'POST',
                processData: false,
                contentType: false,
                data: formData,
                dataType: 'json',
                beforeSend: function (xhr) {
                    xhr.setRequestHeader('RequestVerificationToken', token);
                },
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message, function () {
                            populateImageListView();
                        });
                        return;
                    }
                    showErrorMessage(data.message);
                },
            });
        });
    }

    populateImageListView = function () {
        var id = $('#TransferDetailId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/TransferDetail/Image',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $('#transferImageSection').html(data);
                loadDropzoneWithCropper('transferImageContainer', 'Files', 'dummyURL')
                bindImageSubmit();
            }
        });
    }

    this.init = function () {
        populateImageListView();
    }
}