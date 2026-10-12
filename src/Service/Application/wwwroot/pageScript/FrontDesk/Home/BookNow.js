var BookNow = function () {
    var tf1 = null;

    initListning = function () {
        $('#completeBookingForm').on('submit', function (e) {
            e.preventDefault();
            if (!tf1.isTemplateRowEmptyForInput()) {
                tf1.addTemplateRowToBody();
            }
            var formData = new FormData(this);
            $.ajax({
                url: '/FrontDesk/Home/CompleteBooking',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (data) {
                    if (data.succeeded) {
                        $("#BookNowModal").modal('toggle');
                        $('#btn-search').trigger('click');
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#completeBookingForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        })
    }

    this.init = function () {
        removeExistingValidationError();
        tf1 = new tableForm("#tblFileList", "ContactPerson.DocumentList", "AC");
        tf1.init();
        initListning();
    }
}