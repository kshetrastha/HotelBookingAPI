var calendar;
var startDate;
var endDate;
var selectedSurchargeNames = [];
var areAllSame = true;
var formData;
var SurCharge = function () {
    var me = this;

    this.init = function () {
        initializedatePicker("#hotelSurchargeForm #StartDate");
        initializedatePicker("#hotelSurchargeForm #EndDate");
        hotelSurchargeSubmitHandler();
    };
    hotelSurchargeSubmitHandler = function () {
        $("#submitSurchargeButton").on("click", function () {
            formData = "";
            // Validate selected dates
            var selectedStartDate = $("#hotelSurchargeForm #StartDate").val();
            var selectedEndDate = $("#hotelSurchargeForm #EndDate").val();
            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }

            // Submit form via AJAX
            var form = $("#hotelSurchargeForm");
            fillDataOnHiddenFields("#hotelSurchargeForm", form);

            ajaxCall({
                url: '/SuperAdmin/ExternalSurcharge/Create',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        setTimeout(function () {
                            window.location.href = "/superadmin/ExternalSurcharge";
                        }, 3000); // 3000 ms = 3 seconds
                        //getSurchargeList(id);
                        //hotelSurCharge(id);
                    }
                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelSurchargeForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                },
            });
        });
    }
    fillDataOnHiddenFields = function (formName, form) {
        // Retrieve selected days
        var selectedDays = $(formName + ' .daysEnumHelpers:checkbox:checked').map(function () {
            return this.value;
        }).get();

        $(formName + ' #SelectedDays').val(selectedDays.join(','));

        // Retrieve selected room Ids
        formData = form.serializeArray();
        $('.room-checkbox:checked').each(function (index, element) {
            var name = 'HotelRoomTypeIds';
            var value = $(element).attr('id').replace('popup_', '');
            formData.push({ name: name, value: value });
        });

    }
}

var initializedatePicker = function (id) {
    $(id).datepicker({
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
        startDate: startDate,
        endDate: endDate
    });
}