var TransferDetailCreate = function(){
    initListing = function(){
        InitializeSubcategory();
        CityWithoutStateSelect2Initializer('', 'CityFromId', '/SuperAdmin/TransferPlace/CityDropdown', 'Select City');
        CityWithoutStateSelect2Initializer('', 'CityToId', '/SuperAdmin/TransferPlace/CityDropdown', 'Select City');
        InitializeZone('ZoneFromIds','CityFromId');
        InitializeZone('ZoneToIds','CityToId');
        initHtmlEditor('.initializeTinyMce');
        initializeDateWithEndDate('#SaleStartDate', '#SaleEndDate');
        initializeDateWithEndDate('#TravelStart', '#TravelEnd');
        InitializeVehicleType();
    }
    submitHandler = function(){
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
                            location.href = `/SuperAdmin/TransferDetail/Update/${data.data}`;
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

    this.init = function(){
        initListing();
        submitHandler();
    }
}