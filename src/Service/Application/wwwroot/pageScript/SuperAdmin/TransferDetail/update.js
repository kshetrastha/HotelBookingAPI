var TransferDetailUpdate = function(){
    var me = this;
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

    initializeCancellation = function () {
        $('#transfer-cancellation-tab').on('click', function () {
            if ($('#cancellationSection').children().length == 0) {
                var canc = new TransferCancellation();
                canc.init();
            }
        });
    }

    initializeTransferPrice = function () {
        $('#transfer-price-tab').on('click', function () {
            if ($('#priceSection').children().length == 0) {
                var tp = new TransferPrice();
                tp.init();
            }
        });
    }
    
    initializeImageSection = function () {
        $('#transfer-image-tab').on('click', function () {
            if ($('#transferImageSection').children().length == 0) {
                var timg = new TransferImage();
                timg.init();
            }
        });
    }

     submitHandler = function(){
        $('#updateDataForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#updateDataForm")[0];
            ajaxCall({
                type: form.method,
                url: form.action,
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message, function () {
                            location.reload();
                        });
                        return;
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors,'#updateDataForm');
                        return
                    }
                    showErrorMessage(data.message);
                }
            });
        });
    }

    this.init = function(){
        $(".initializeMultiSelect").each(function () {
            var selectedValues = $(this).attr("data-selected");
            if (selectedValues) {
                selectedValues = JSON.parse(selectedValues);
                $(this).val(selectedValues).select2().trigger("change");
            }
        });
        initListing();
        submitHandler();
        initializeCancellation();
        initializeImageSection();
        initializeTransferPrice();
    }

}