var HotelCheckOut = function () {
    handleCheckoutSubmit = async function () {
        $('#submitHotelCheckoutButton').on('click', async function () {
            var form = $("#hotelCheckoutForm")[0];
            var loyaltyValidation = await checkLoyaltyValid();
            if ($(form).valid() && loyaltyValidation.succeeded) {
                var useLoyaltyPoint = $("#useLoyaltyDiv #UseLoyaltyPoint").val();
                var pointValue = $("#useLoyaltyDiv #LoyaltyPoint").val();
                $("#hotelCheckoutForm #UseLoyaltyPoint").val(useLoyaltyPoint);
                $("#hotelCheckoutForm #LoyaltyPoint").val(pointValue);
                ajaxCall({
                    type: form.method,
                    url: form.action,
                    data: $(form).serialize(),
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
        });

        $('#useLoyaltyDiv #applyLoyaltyButton').on('click', async function () {
            var data = await checkLoyaltyValid();
            if (data.succeeded)
                $('#totalPriceDiv').html(data.data);
            else
                showErrorMessage(data.message);
        });

        checkLoyaltyValid = async function () {
            var useLoyaltyPoint = $("#useLoyaltyDiv #UseLoyaltyPoint").val();
            var pointValue = $("#useLoyaltyDiv #LoyaltyPoint").val();
            modelData.useLoyaltyPoint = useLoyaltyPoint;
            modelData.loyaltyPoint = pointValue;

            return new Promise((resolve, reject) => {
                ajaxCall({
                    type: "POST",
                    url: "/Hotel/CalculateTotalPrice",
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
    }

    this.init = function () {
        handleCheckoutSubmit();
        handleLoyaltyPoints();
    }
}