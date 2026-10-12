var calendar;
var startDate;
var endDate;
var selectedSurchargeNames = [];
var areAllSame = true;
var formData;
var HotelSupplierSetting = function () {
    var me = this;

    this.init = function () {
     
        hotelSurchargeSubmitHandler();
    };
    hotelSurchargeSubmitHandler = function () {
        $("#submitSurchargeButton").on("click", function () {
            formData = "";
            // Validate selected dates
           

            // Submit form via AJAX
            var form = $("#hotelSupplierForm");
            fillDataOnHiddenFields("#hotelSupplierForm", form);
            ajaxCall({
                url: '/SuperAdmin/HotelSupplierSetting/Create',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        setTimeout(function () {
                            window.location.href = "/superadmin/HotelSupplierSetting";
                        }, 3000); // 3000 ms = 3 seconds
                        //getSurchargeList(id);
                        //hotelSurCharge(id);
                    }
                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelSupplierForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                },
            });
        });
    }
    fillDataOnHiddenFields = function (formName, form) {
        // Retrieve selected days
    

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