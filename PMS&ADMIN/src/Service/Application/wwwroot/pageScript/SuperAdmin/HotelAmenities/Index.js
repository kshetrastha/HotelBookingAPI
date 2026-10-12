var HotelAmenities = function () {
    var po = null;

    hotelAmenitiesSubmitHandler = function () {
        $("#hotelAmenitiesForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#hotelAmenitiesForm")[0];
            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/HotelAmenities/SaveAmenities",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {

                    removeExistingValidationError();
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelAmenitiesForm');
                        window.scrollTo(0, 300);
                        return
                    }

                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }


    this.init = function () {
        var hotelId = $("#HotelId").val();
        hotelAmenitiesSubmitHandler();
    }
}

var IsProvidedChange = function (id) {
    var isSelected = $(".IsProvided_" + id).is(":checked");
    if (isSelected)
        $(".IsPaid_" + id).prop('disabled', false);
    else {
        $(".IsPaid_" + id).prop('disabled', true);
        $(".IsPaid_" + id).prop('checked', false);
        IsPaidChange(id);
    }
};

var IsPaidChange = function (id) {
    var isSelected = $(".IsPaid_" + id).is(":checked");
    if (isSelected)
        $(".Price_" + id).prop('disabled', false);
    else {
        $(".Price_" + id).prop('disabled', true);
        $(".Price_" + id).val('');
    }
};