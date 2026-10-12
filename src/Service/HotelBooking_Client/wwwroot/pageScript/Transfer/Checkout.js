var TransferCheckout = function () {
    handleCheckoutSubmit = async function () {
        $('#submitTransferCheckoutButton').on('click', async function () {
            var form = $("#transferCheckoutForm")[0];
            var loyaltyValidation = await updatePriceView();
            if ($(form).valid() && loyaltyValidation.succeeded) {
                var useLoyaltyPoint = $("#useLoyaltyDiv #UseLoyaltyPoint").val();
                var pointValue = $("#useLoyaltyDiv #LoyaltyPoint").val();
                $("#transferCheckoutForm #UseLoyaltyPoint").val(useLoyaltyPoint);
                $("#transferCheckoutForm #LoyaltyPoint").val(pointValue);
                var formData = $(form).serializeArray();
                ajaxCall({
                    type: form.method,
                    url: form.action,
                    data: formData,
                    dataType: "json",
                    success: function (data) {
                        if (data.succeeded) {
                            $('body').append(data.data)
                            $('#dispatchSenangPayForm').submit();
                        } else {
                            showErrorMessage(data.message);
                        }
                    }
                });
            } else if (!loyaltyValidation.succeeded) {
                showErrorMessage(loyaltyValidation.message);
            }
        });
    }

    handleLoyaltyPoints = async function () {
        $("#useLoyaltyDiv #UseLoyaltyPoint").on('change', function () {
            var val = $(this).val();
            if (val == '3')
                $("#useLoyaltyDiv #LoyaltyPoint").prop('disabled', false);
            else {
                $("#useLoyaltyDiv #LoyaltyPoint").val(0);
                $("#useLoyaltyDiv #LoyaltyPoint").prop('disabled', true);
            }
            var useLoyaltyPoint = $("#useLoyaltyDiv #UseLoyaltyPoint").val();
            var pointValue = $("#useLoyaltyDiv #LoyaltyPoint").val();
            modelData.useLoyaltyPoint = useLoyaltyPoint;
            modelData.loyaltyPoint = pointValue;
        });

        $('#useLoyaltyDiv #applyLoyaltyButton').on('click', async function () {
            var useLoyaltyPoint = $("#useLoyaltyDiv #UseLoyaltyPoint").val();
            var pointValue = $("#useLoyaltyDiv #LoyaltyPoint").val();
            modelData.useLoyaltyPoint = useLoyaltyPoint;
            modelData.loyaltyPoint = pointValue;

            var data = await updatePriceView();
            if (data.succeeded) {
                $('#totalPriceDiv').html(data.data);
                $('#totalPriceDiv').show();
            }
            else {
                $('#totalPriceDiv').hide();
                showErrorMessage(data.message);
            }
        });

    }

    updatePriceView = async function () {
        return new Promise((resolve, reject) => {
            ajaxCall({
                type: "POST",
                url: "/Transfer/TotalPrice",
                data: modelData,
                dataType: "json",
                success: function (data) {
                    resolve(data);
                },
                error: function (error) {
                    reject(error);
                }
            });
        });
    }


    this.init = function () {
        handleLoyaltyPoints();
        handleCheckoutSubmit();
    }
}