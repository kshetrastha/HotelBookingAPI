var HotelPayment = function () {
    paymentConfigurationHandler = function () {
        $("#PaymentConfigurationForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#PaymentConfigurationForm")[0];
            if ($(form).valid()) {
                ajaxCall({
                    type: "POST",
                    url: "/SuperAdmin/HotelConfiguration/Payment",
                    data: $(form).serialize(),
                    dataType: "json",
                    success: function (data) {
                        removeExistingValidationError();
                        if (data.isSucceed != undefined && !data.isSucceed) {
                            showFluentValidationMessage(data.validationErrors, '#PaymentConfigurationForm');
                            return
                        }
                        showTopBarMessage(data.iconType, data.message);
                    }
                });
            }
        });
    }
    this.init = function () {
        paymentConfigurationHandler();
    }
}