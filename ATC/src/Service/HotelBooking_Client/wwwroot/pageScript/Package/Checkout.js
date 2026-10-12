var PackageCheckout = function () {
    handleCheckoutSubmit = async function () {
        $('#submitPackageCheckoutButton').on('click', async function () {
            var form = $("#packageCheckoutForm")[0];
            var loyaltyValidation = await updatePriceView();
            if ($(form).valid() && loyaltyValidation.succeeded) {
                var useLoyaltyPoint = $("#useLoyaltyDiv #UseLoyaltyPoint").val();
                var pointValue = $("#useLoyaltyDiv #LoyaltyPoint").val();
                $("#packageCheckoutForm #UseLoyaltyPoint").val(useLoyaltyPoint);
                $("#packageCheckoutForm #LoyaltyPoint").val(pointValue);
                var formData = $(form).serializeArray();
                $("input:checkbox:checked").each(function (obj, ind) {
                    var name = 'RoomsSelected[' + obj + '].RoomWithPrice';
                    var roomType = 'RoomsSelected[' + obj + '].RoomType';
                    var totalPrice = 'RoomsSelected[' + obj + '].TotalPrice';
                    var value = $(this).val();
                    var roomtypeVal = ind.dataset.roomtype
                    var priceval = ind.dataset.price
                    formData.push({ name: name, value: value });
                    formData.push({ name: roomType, value: roomtypeVal });
                    formData.push({ name: totalPrice, value: priceval });
                });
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
            if (modelData.roomsSelected.length == 0) {
                showErrorMessage("Please select rooms first.")
                return;
            }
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


    updateRoomPriceModel = function () {
        $("input[type='checkbox']").on('change', async function () {
            var selectedRooms = []
            $("input:checkbox:checked").each(function (obj, ind) {
                var Price = parseFloat($(this).data("price"));
                var roomType = $(this).data("roomtype");
                var roomWithPrice = $(this).val();
                selectedRooms.push({ RoomWithPrice: roomWithPrice, RoomType: roomType, TotalPrice: Price })
            });
            modelData.roomsSelected = selectedRooms;
            var data = await updatePriceView();
            if (data.succeeded) {
                $('#totalPriceDiv').html(data.data);
                $('#totalPriceDiv').show();
            }
            else {
                $('#totalPriceDiv').hide();
            }
        });
    }

    updatePriceView = async function () {
        return new Promise((resolve, reject) => {
            ajaxCall({
                type: "POST",
                url: "/Package/TotalPrice",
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

    handleRoomSelection = function () {
        updateRoomPriceModel();
    }

    handleRoomSelectionValidation = function () {
        $('.btn-check').on('change', function () {
            const roomGroupId = $(this).attr('name').match(/\[(\d+)\]/)[1];
            const roomSelector = `[name="[${roomGroupId}].RoomPriceValue"]`;

            // Get all selected types in this group
            const selectedTypes = $(roomSelector + ':checked').map(function () {
                return $(this).data('roomtype');
            }).get();

            const hasQuad = selectedTypes.includes("Quad");
            const hasTrp = selectedTypes.includes("TRP");

            $(roomSelector).each(function () {
                const type = $(this).data('roomtype');
                const checkbox = $(this);
                const label = $(`label[for="${checkbox.attr('id')}"]`);

                if (hasQuad) {
                    // Quad selected: Only Quad enabled
                    if (type === "Quad") {
                        checkbox.prop('disabled', false);
                        label.removeClass('disabled-room-option');
                    } else {
                        checkbox.prop('checked', false).prop('disabled', true);
                        label.addClass('disabled-room-option');
                    }
                } else if (hasTrp) {
                    // Trp selected: Trp + CnB only
                    if (type === "TRP" || type === "Child No Bed") {
                        checkbox.prop('disabled', false);
                        label.removeClass('disabled-room-option');
                    } else {
                        checkbox.prop('checked', false).prop('disabled', true);
                        label.addClass('disabled-room-option');
                    }
                } else if (selectedTypes.length > 0) {
                    // Some other option selected: Only CWB and CnB allowed
                    if (selectedTypes.includes(type) || type === "Child With Bed" || type === "Child No Bed") {
                        checkbox.prop('disabled', false);
                        label.removeClass('disabled-room-option');
                    } else {
                        checkbox.prop('checked', false).prop('disabled', true);
                        label.addClass('disabled-room-option');
                    }
                } else {
                    // Nothing selected: Enable everything
                    checkbox.prop('disabled', false);
                    label.removeClass('disabled-room-option');
                }
            });
        });
    }

    this.init = function () {
        handleRoomSelection();
        handleLoyaltyPoints();
        handleCheckoutSubmit();
        handleRoomSelectionValidation();
    }
}