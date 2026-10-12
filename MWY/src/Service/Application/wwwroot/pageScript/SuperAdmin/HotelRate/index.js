
var HotelRate = function () {
    fetchHotelratePlans = function () {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            url: '/SuperAdmin/HotelRate/GetAll',
            type: 'GET',
            data: { hotelId: hotelId },
            dataType: 'html',
            success: function (data) {
                $("#ratePlanListContainer").html(data);
            }
        });
    }

    this.init = function () {
        fetchHotelratePlans();
    };
}

var openRatePlanCreateModel = function () {
    var hotelId = $("#HotelId").val();
    ajaxCall({
        url: '/SuperAdmin/HotelRate/Create',
        type: 'GET',
        data: { hotelId: hotelId },
        dataType: 'html',
        success: function (data) {
            $('body').append(data);
            openModalWithoutValidation("createRatePlanModel");
            $('.date-pick').datepicker({
                format: 'mm/dd/yyyy',
                orientation: 'bottom',
                autoclose: true
            });
            createRatePlanSubmitHandler();
        }
    });
}

var createRatePlanSubmitHandler = function () {
    $("#createRatePlanButton").on("click", function () {
        var form = $("#createRatePlanForm")[0];
        ajaxCall({
            url: '/SuperAdmin/HotelRate/Create',
            type: 'POST',
            data: $(form).serialize(),
            dataType: 'json',
            success: function (data) {
                if (data.succeeded) {
                    $("#createRatePlanModel").modal('toggle');
                    fetchHotelratePlans();
                }

                removeExistingValidationError();

                //validation Error from fluent Validation 
                if (data.isSucceed != undefined && !data.isSucceed) {
                    showFluentValidationMessage(data.validationErrors, '#createRatePlanForm');
                    return
                }

                showTopBarMessage(data.iconType, data.message);
            }
        });
    });
}

var editHotelRatePlanDetails = function (id) {
    var hotelId = $("#HotelId").val();
    window.location.replace('/SuperAdmin/RateDetail?hotelId=' + hotelId + '&ratePlanId=' + id + '');
    ajaxCall({
        url: '/SuperAdmin/HotelRate/GetRoomTypeList',
        type: 'GET',
        data: { hotelId: hotelId },
        dataType: 'html',
        success: function (data) {
            $("#v-pills-tabContent").html(data);
            hideRatePlanList();
        }
    });
}

var hideRatePlanList = function () {
    $("#v-pills-tabContent").show()
    $("#ratePlanListContainer").hide()
}

var showRatePlanList = function () {
    $("#v-pills-tabContent").hide()
    $("#v-pills-tabContent").html("")
    $("#ratePlanListContainer").show()
}






