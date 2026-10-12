var HotelCheckOut = function () {
    handleCheckoutSubmit = async function () {
        $('#submitHotelCheckoutButton').on('click', async function () {
            var selectedPayment = $('input[name="paymentMethod"]:checked').val();
            var surcharge = $('#hdn-Surcharge').val();
            $('#Surcharge').val(surcharge);
            if (selectedPayment == 'senangPay') {
                $('#PaymentType').val('SenangPay')
                var form = $("#hotelCheckoutForm")[0];
                //var loyaltyValidation = await checkLoyaltyValid();
                if ($(form).valid() /*&& loyaltyValidation.succeeded*/) {
                    //var useLoyaltyPoint = $("#useLoyaltyDiv #UseLoyaltyPoint").val();
                    //var pointValue = $("#useLoyaltyDiv #LoyaltyPoint").val();
                    //$("#hotelCheckoutForm #UseLoyaltyPoint").val(useLoyaltyPoint);
                    //$("#hotelCheckoutForm #LoyaltyPoint").val(pointValue);
                    ajaxCall({
                        type: form.method,
                        url: form.action,
                        data: $(form).serialize(),
                        dataType: "json",
                        success: function (data) {
                            if (data.succeeded) {
                                $('body').append(data.data)
                                $('#dispatchSenangPayForm').submit();

                                showSuccessMessage(data.message);
                            } else {
                                showErrorMessage(data.message);
                            }
                        }
                    }); 
                }
            }
            else if (selectedPayment == 'USDT-BEP20' || selectedPayment == 'GVC-BEP20') {
                $('#PaymentType').val(selectedPayment)
                var form = $("#hotelCheckoutForm")[0];
                //var loyaltyValidation = await checkLoyaltyValid();
                if ($(form).valid() /*&& loyaltyValidation.succeeded*/) {
                    //var useLoyaltyPoint = $("#useLoyaltyDiv #UseLoyaltyPoint").val();
                    //var pointValue = $("#useLoyaltyDiv #LoyaltyPoint").val();
                    //$("#hotelCheckoutForm #UseLoyaltyPoint").val(useLoyaltyPoint);
                    //$("#hotelCheckoutForm #LoyaltyPoint").val(pointValue);
                    ajaxCall({
                        type: form.method,
                        url: form.action,
                        data: $(form).serialize(),
                        dataType: "json",
                        success: function (data) {
                            if (data.succeeded) {
                                $('body').append(data.data)
                                openModal('cregisModal')
                                $("#qrCode_depositv2").qrcode({
                                    text: $("#paymentaddress_qr").val()
                                });
                                $("#btnCopyAddressv2").on("click", function () {
                                    var copyAddress = $(this).data("clipboard-text");
                                    navigator.clipboard.writeText(copyAddress)
                                });

                                $("#btnCopyAmtv2").on("click", function () {
                                    var copyAddress = $(this).data("clipboard-text");
                                    navigator.clipboard.writeText(copyAddress)
                                });

                                $('.btnclose').on('click', function () {
                                    window.location.reload();
                                })
                                handlePostPayment()
                                //showSuccessMessage(data.message);
                            } else {
                                showErrorMessage(data.message);
                            }
                        }
                    });
                }

            }
            else {
                showErrorMessage('Select a method to pay first');

            }

        });



    }

    function handlePostPayment() {

        var intervalId = setInterval(function () {

            var bookingId = $('#BookingOrderId').val();

            $.ajax({
                type: 'GET',
                url: '/Hotel/Getpaymentstatus?BookingNumber=' + bookingId,
                dataType: 'json',
                success: function (data) {

                    if (data.succeeded) {
                        clearInterval(intervalId); // stop polling
                        window.location.href = '/Hotel/BookingDetail/' + data.data;
                    }
                },
                error: function () {
                    console.log('Error while checking payment status');
                }
            });

        }, 10000); // 10 seconds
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