var PackageCancellation = function () {
    submithandler = function () {
        $('#updateCancellationDataForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#updateCancellationDataForm")[0];
            ajaxCall({
                type: form.method,
                url: form.action,
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message, function () {
                            fetchListViewAndReset();
                        });
                        return;
                    }
                    //removeExistingValidationError();
                    ////validation Error from fluent Validation 
                    //if (data.isSucceed != undefined && !data.isSucceed) {
                    //    showFluentValidationMessage(data.validationErrors);
                    //    $.validator.unobtrusive.parse('#createDataForm');
                    //    return
                    //}
                    showErrorMessage(data.message);
                }
            });
        });
    };

    resetCancellationForm = function () {
        $('#resetCancellationForm').on('click', function () {
            fetchFormView();
        });
    };

    editCancellationSingle = function (id) {
        fetchFormView(id);
    };

    fetchFormView = function (id) {
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/GetCancellation',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                var stId = $('#StaticPackageId').val();
                $('#createUpdateCancellationModel').html(data);
                initializedatePicker("#updateCancellationDataForm #ApplyDate");
                $("#updateCancellationDataForm #StaticDetailId").val(stId);
                submithandler();
            }
        });
    };

    fetchListViewAndReset = function () {
        var id = $('#StaticPackageId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/Cancellation',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $('#cancellationSection').html(data);
                initializedatePicker("#updateCancellationDataForm #ApplyDate");
                submithandler();
            }
        });
    }

    this.init = function () {
        fetchListViewAndReset();
        resetCancellationForm();
    }
}