var PackageImage = function () {

    bindImageSubmit = function () {
        $("#packageImageUpoadForm").on('submit', function (e) {
            e.preventDefault();
            var form = $("#packageImageUpoadForm");
            var token = $('input[name="__RequestVerificationToken"]').val();
            var checkedIds = [];
            $('#packageImageUpoadForm input[name="DeleteImage"]:checked').each(function () {
                checkedIds.push($(this).val());
            });
            var formData = new FormData(form.get(0));

            var dropZoneContainer = "#packageImageContainer";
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
                url: '/SuperAdmin/StaticPackage/UploadImages',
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
                            //fetch image list
                        });
                        return;
                    }
                    showErrorMessage(data.message);
                },
            });
        });
    }

    populateImageListView = function () {
        var id = $('#StaticPackageId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/PackageImage',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $('#packageImageSection').html(data);
                loadDropzoneWithCropper('packageImageContainer', 'Files', 'dummyURL')
                bindImageSubmit();
            }
        });
    }

    this.init = function () {
        populateImageListView();
    }
}