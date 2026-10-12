var PackagePrice = function () {

    packagePriceFetch = function () {
        var id = $('#StaticPackageId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/Price',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $('#priceSection').html(data);
                initializeSellingCalculation();
                handlePriceSubmit();
            }
        });
    }

    initializeSellingCalculation = function () {
        $('.cost-input, .markup-input, .markup-type').on('input change', function () {
            var index = $(this).data('index');

            // Get the cost and markup values
            var cost = parseFloat($('.cost-input[data-index="' + index + '"]').val()) || 0;
            var markup = parseFloat($('.markup-input[data-index="' + index + '"]').val()) || 0;

            // Check if the markup type is percentage or fixed amount
            var isPercentage = $('.markup-type[data-index="' + index + '"]').val() === 'True';

            // Calculate the selling price
            var selling = isPercentage ? cost + (cost * (markup / 100)) : cost + markup;

            // Update the corresponding selling input
            $('.selling-input[data-index="' + index + '"]').val(selling.toFixed(2)); // Rounds to 2 decimal places
        });
    }

    handlePriceSubmit = function () {
        $('#packagePriceUpdateForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#packagePriceUpdateForm")[0];
            ajaxCall({
                type: form.method,
                url: '/SuperAdmin/StaticPackage/UpdatePrice',
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message);
                        return;
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#packagePriceUpdateForm');
                        return
                    }
                    showErrorMessage(data.message);
                }
            });
        });
    }

    this.init = function () {
        packagePriceFetch();
    }
}