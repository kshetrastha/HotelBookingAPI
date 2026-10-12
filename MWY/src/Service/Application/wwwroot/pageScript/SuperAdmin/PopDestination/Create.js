var CreateDestination = function () {
    me = this;
    var tf1 = null;
    var tf2 = null;
    me.ImageUpload = null;

    bindSubmitToAjax = function () {
        $("#createUpdatePopDestination").on('submit', function (e) {
            e.preventDefault();
            var form = $("#createUpdatePopDestination");
            var token = $('input[name="__RequestVerificationToken"]').val();
            tinymce.triggerSave();
            if (!tf1.isTemplateRowEmptyForInput()) {
                tf1.addTemplateRowToBody();
            }
            if (!tf2.isTemplateRowEmptyForInput()) {
                tf2.addTemplateRowToBody();
            }
            var checkedIds = [];
            $('input[name="DeleteImage"]:checked').each(function () {
                checkedIds.push($(this).val());
            });
            var formData = new FormData(form.get(0));

            //var submitData = $("#createUpdatePopDestination").serializeArray();
            //// Append form data
            //$.each(submitData, function (index, field) {
            //    formData.append(field.name, field.value);
            //});

            var dropZoneContainer = "#destinationImageContainer";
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
                url: '/SuperAdmin/PopDestination/Create',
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
                            location.href = '/SuperAdmin/PopDestination';
                        });
                        return;
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#createUpdatePopDestination');
                        $.validator.unobtrusive.parse();
                        return
                    }
                    showErrorMessage(data.message);
                },
            });

        });
    }

    this.init = function () {
        bindSubmitToAjax();
        initHtmlEditor(".initializeTinyMce");
        $("#CountryId").select2();
        $("#StateId").select2();
        loadDropzoneWithCropper('destinationImageContainer', 'Files', me.ImageUpload)
        //all of the logics related to country city and state is on address.js
        InitializeAddressScript();

        tf1 = new tableForm("#tblLocalWeather", "LocalWeather", "AC");
        tf1.onRowAdded = function (r) {
            r.find("input").attr("required", "required");
        }
        tf1.init();

        tf2 = new tableForm("#tblBestVisitTime", "BestVisitTime", "AC");
        tf2.onRowAdded = function (r) {
            r.find("input").attr("required", "required");
        }
        tf2.init();
    }
}