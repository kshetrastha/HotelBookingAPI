var UpdatePackage = function () {
    var me = this;
    me.selectedValues = null;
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

    initializeCancellation = function () {
        $('#package-cancellation-tab').on('click', function () {
            if ($('#cancellationSection').children().length == 0) {
                var canc = new PackageCancellation();
                canc.init();
            }
        });
    }

    initializeImageSection = function () {
        $('#package-image-tab').on('click', function () {
            if ($('#packageImageSection').children().length == 0) {
                var pimg = new PackageImage();
                pimg.init();
            }
        });
    }

    initializeItinerarySection = function () {
        $('#package-itinerary-tab').on('click', function () {
            if ($('#itinerarySection').children().length == 0) {
                var piti = new PackageItinerary();
                piti.init();
            } else {
                initHtmlEditor('#updateSingleItineraryForm #Description');
            }
        });
    }

    initializePriceSection = function () {
        $('#package-price-tab').on('click', function () {
            if ($('#priceSection').children().length == 0) {
                var pp = new PackagePrice();
                pp.init();
            }
        });
    }

    initializeHotelSection = function () {
        $('#package-hotel-tab').on('click', function () {
            if ($('#hotelSection').children().length == 0) {
                var phot = new PackageHotel();
                phot.init();
            }
        });
    }

    updateFormHandler = function () {
        $('#updateDataForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#updateDataForm")[0];
            ajaxCall({
                type: form.method,
                url: '/SuperAdmin/StaticPackage/Update',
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

    this.init = function () {
        initializedatePicker(".initializeDatepicker");
        DestinationSelect2Initializer("--Select Destination--");
        initHtmlEditor('.initializeTinyMce');
        $('#CityId').val(this.selectedValues).trigger('change');

        updateFormHandler();
        initializeItinerarySection();
        initializeImageSection();
        initializeCancellation();
        initializePriceSection();
        initializeHotelSection();

        $('#package-detail-tab').on('click', function () {
            initHtmlEditor('#updateDataForm #Description');
        });
    }
}
var initializedatePicker = function (id) {
    $(id).datepicker({
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
    });
}
