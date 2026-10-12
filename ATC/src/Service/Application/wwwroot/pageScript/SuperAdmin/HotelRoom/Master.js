var MasterRoomType = function () {

    hotelRoomConfigurationForm = function () {
        $("#hotelRoomConfigurationForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#hotelRoomConfigurationForm")[0];
            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/HotelRoom/SaveConfiguration",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    //removeExistingValidationError();
                    //$("#roomConfiguration-tab").trigger("click");
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    this.init = function () {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelRoom/GetConfiguration",
            data: { hotelId: hotelId },
            dataType: "html",
            success: function (response) {
                $("#hotelRoomConfigurationContent").html(response);
                hotelRoomConfigurationForm();
            }
        });
    }
}