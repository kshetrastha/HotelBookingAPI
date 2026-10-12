var CreatePackage = function () {
    var staticPackageId = null;
    DestinationSelect2Initializer = function (placeHolder) {
        $('#CityId').select2({
            placeholder: placeHolder,
            ajax: {
                url: '/Region/CityFromCountry',
                delay: 250,
                dataType: 'json',
                placeholder: placeHolder ? placeHolder : '-- Select --',
                data: function (params) {
                    var query = {
                        countryId: $('#CountryId').val(),
                        Keyword: params.term,
                    }
                    return query
                },
                processResults: function (data) {
                    return {
                        results: data
                    }
                },
            }
        });
    }
    this.init = function () {
        initializedatePicker("#StartDate");
        initializedatePicker("#EndDate");
        initializedatePicker("#SaleStartDate");
        initializedatePicker("#SaleEndDate");
        initializedatePicker("#TravelStart");
        initializedatePicker("#TravelEnd");
        DestinationSelect2Initializer("--Select Destination--");
        initHtmlEditor('.initializeTinyMce');
        $('#createDataForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#createDataForm")[0];
            ajaxCall({
                type: form.method,
                url: form.action,
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message, function () {
                            location.href = `/SuperAdmin/StaticPackage/Update/${data.data}`;
                        });
                        return;
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#createDataForm');
                        return
                    }
                    showErrorMessage(data.message);
                }
            });
        });

    }
}
var initializedatePicker = function (id) {
    $(id).datepicker({
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
    });
    
}
