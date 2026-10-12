var HotelAddress = function () {
    var po = null;
    hotelAddressSubmitHandler = function () {
        $("#hotelAddressForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#hotelAddressForm")[0];
            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/HotelAddress/SaveAddress",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {

                    removeExistingValidationError();
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelAddressForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    this.init = function () {

        //all of the logics related to country city and state is on address.js
        InitializeAddressScript();

        // hotel Address submit handler
        hotelAddressSubmitHandler();

    }
}