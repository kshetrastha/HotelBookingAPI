var TransferCancellation = function () {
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
            url: '/SuperAdmin/TransferDetail/GetCancellation',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                var stId = $('#TransferDetailId').val();
                $('#createUpdateCancellationModel').html(data);
                initializedatePicker("#updateCancellationDataForm #ApplyDate");
                $("#updateCancellationDataForm #StaticDetailId").val(stId);
                submithandler();
            }
        });
    };

    fetchListViewAndReset = function () {
        var id = $('#TransferDetailId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/TransferDetail/Cancellation',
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