var CurrencyRate = function () {
    var me = this;

    this.init = function () {     
        CurrencyRateSubmitHandler();
        InitializeAddressScript();
    };
    CurrencyRateSubmitHandler = function () {
        $("#submitCurrencyRateButton").on("click", function () {
            formData = "";      
           // Submit form via AJAX
            var form = $("#currencyRateForm");
            formData = form.serializeArray();
            //fillDataOnHiddenFields("#currencyRateForm", form);

            ajaxCall({
                url: '/SuperAdmin/CurrencyRate/Create',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        setTimeout(function () {
                            window.location.href = "/superadmin/CurrencyRate";
                        }, 3000); // 3000 ms = 3 seconds
                       
                    }
                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#currencyRateForm');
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

var UpdateCurrencyRate = function () {
    var me = this;

    this.init = function () {
        CurrencyRateSubmitHandler();
        InitializeAddressScript();
    };
    CurrencyRateSubmitHandler = function () {
        $("#submitCurrencyRateButton").on("click", function () {
            formData = "";
            // Submit form via AJAX
            var form = $("#currencyRateForm");
            formData = form.serializeArray();
            //fillDataOnHiddenFields("#currencyRateForm", form);

            ajaxCall({
                url: '/SuperAdmin/CurrencyRate/Update',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        setTimeout(function () {
                            window.location.href = "/superadmin/CurrencyRate";
                        }, 3000); // 3000 ms = 3 seconds

                    }
                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#currencyRateForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                },
            });
        });
    }
    
}