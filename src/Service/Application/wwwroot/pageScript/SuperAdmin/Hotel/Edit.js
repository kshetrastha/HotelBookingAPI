var EditHotel = function () {
    var po = null;
    editHotelFormSubmitHandler = function () {
        $("#PropertyId").select2();
        $("#editHotelForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#editHotelForm")[0];
            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/Hotel/Edit",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#editHotelForm');
                        return
                    }

                    showTopBarMessage(data.iconType, data.message);
                }
            });
        })
    }

    this.init = function () {
        initHtmlEditor('#Description');
        initHtmlEditor('#ImportantNotes');
        initHtmlEditor('#HotelStrength');
        editHotelFormSubmitHandler();
        //hotelRoomConfigurationInit();
    }
}