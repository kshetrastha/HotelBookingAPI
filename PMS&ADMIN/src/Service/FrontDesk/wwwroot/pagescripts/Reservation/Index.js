var Reservation = function () {
    var me = this;
    var tf1 = null;
    me.CheckInDate = '';
    me.CheckOutDate = '';

    submitReservationForm = function (isSubmitOnly) {
        // Ensure all template rows are added if not empty
        var paidAmount = $('#paymentStatusIds #paidAmount').val();
        $('#reservatioForm #PaymentType').val($('input[name="paymentType"]:checked').val());
        $('#reservatioForm #PaymentStatus').val($('#paymentStatusIds #PaymentStatus').val());
        $('#reservatioForm #PaidAmount').val(paidAmount == '' ? 0 : paidAmount);
        if (validateAtLeastOneRoomSelected()) {
            if (!tf1.isTemplateRowEmptyForInput()) {
                tf1.addTemplateRowToBody();
            }
            $('#roomListValidation').html('');
            var formData = new FormData($("#reservatioForm")[0]);
            ajaxCall({
                url: "/Dashboard/BookNow",
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                dataType: "json",
                success: function (data) {
                    var redirectToUrl = '/Booking';
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#reservatioForm');
                        return
                    }
                    if (!isSubmitOnly)
                        redirectToUrl = `/Dashboard/ReservationDetail/${data.data}`;
                    showSuccessMessage(data.message, function () {
                        location.href = redirectToUrl;
                    })
                }
            });
        } else {
            $('#roomListValidation').html('Select at least one room.');
        }
    }

    formSubmitHandler = function () {
        $("#reservatioForm").on("submit", function (e) {
            e.preventDefault();
            submitReservationForm(true);
        })
    }

    handleSubmitAndCheckIn = function () {
        $('#submitAndCheckin').on("click", function () {
            submitReservationForm(false);
        })
    }

    updateNightSelected = function (selector, displaySelector) {
        $(selector).on('change', function () {
            updateDateSelected();
            if (me.CheckInDate && me.CheckOutDate) {
                var startParts = me.CheckInDate.split('-');
                var endParts = me.CheckOutDate.split('-');

                var startDate = new Date(startParts[0], startParts[1] - 1, startParts[2]);
                var endDate = new Date(endParts[0], endParts[1] - 1, endParts[2]);

                var timeDiff = endDate - startDate;
                var nights = timeDiff / (1000 * 60 * 60 * 24); // convert ms to days

                if (nights >= 0) {
                    $('#totalNightsCalc').val(`${nights}`);
                } else {
                    $('#totalNightsCalc').val();
                }
            }
            $(displaySelector).val($(selector).val());
        });
    }

    updateDateSelected = function () {
        me.CheckInDate = $('#CheckInDate').val();
        me.CheckOutDate = $('#CheckOutDate').val();
    }
    addNewRoomRow = function () {
        selectRoomTypeEnable(false);
    }

    selectRoomTypeEnable = function (replaceView) {
        var roomCount = parseInt($('.roomListClass').length) + 1;
        ajaxCall({
            url: '/Dashboard/RoomList',
            type: 'GET',
            data: { roomCount: roomCount, CheckInDate: me.CheckInDate, CheckOutDate: me.CheckOutDate },
            dataType: 'json',
            success: function (data) {
                if (replaceView) {
                    $("#roomInformationList").html(data.data);
                } else {
                    $("#roomInformationList").append(data.data);
                }
            }
        });
    };



    removeRowFromView = function (rowIndex) {
        showConfirmationMessage("You want to delete?", false, function () {
            $(`#roomInformationList #roomList_${rowIndex}`).remove();
            const rows = document.querySelectorAll('.roomListClass');
            rows.forEach((row, newIndex) => {
                const currentIndex = newIndex;
                row.id = 'roomList_' + currentIndex;

                // Update all child inputs/selects
                row.querySelectorAll('[name], [id]').forEach(el => {
                    if (el.name) {
                        el.name = el.name.replace(/roomList\[\d+\]/, `roomList[${currentIndex}]`);
                    }
                    if (el.id) {
                        el.id = el.id.replace(/_(\d+)$/, `_${currentIndex}`);
                    }
                });

                // Update onchange attributes if needed
                const select = row.querySelector(`#roomType_${currentIndex}`);
                if (select) select.setAttribute('onchange', `populateRate('${currentIndex}')`);

                const roomCount = row.querySelector(`#roomCount_${currentIndex}`);
                if (roomCount) roomCount.setAttribute('onchange', `populateRate('${currentIndex}')`);
                // Update delete button onclick handler
                const delBtn = row.querySelector("button.btn-primary[onclick^='removeRowFromView']");
                if (delBtn) delBtn.setAttribute('onclick', `removeRowFromView('${currentIndex}')`);
            });
        });
    }

    populateRate = function (rowIndex) {
        var beddingRoomTypeMatrixId = $(`#roomType_${rowIndex}`).val();
        var roomCount = parseInt($(`#roomCount_${rowIndex}`).val());

        const roomSelect = document.getElementById(`roomType_${rowIndex}`);
        const selectedOption = roomSelect.options[roomSelect.selectedIndex];

        // Get data attributes
        const ratePlanId = selectedOption.getAttribute('data-rateplanid');
        const hotelId = selectedOption.getAttribute('data-hoteldetailsid');
        const hotelRoomTypeId = selectedOption.getAttribute('data-hotelRoomTypeId');
        const roomName = selectedOption.getAttribute('data-roomName');

        // Populate hidden inputs
        document.querySelector(`input[name="roomList[${rowIndex}].RatePlanId"]`).value = ratePlanId || '';
        document.querySelector(`input[name="roomList[${rowIndex}].HotelId"]`).value = hotelId || '';
        document.querySelector(`input[name="roomList[${rowIndex}].HotelRoomTypeId"]`).value = hotelRoomTypeId || '';
        document.querySelector(`input[name="roomList[${rowIndex}].RoomName"]`).value = roomName || '';

        if (roomCount > 0) {
            $('#roomListValidation').html('');
            updateDateSelected();
            ajaxCall({
                url: '/Dashboard/PriceList',
                type: 'GET',
                data: {
                    BeddingRoomTypeMatrixId: beddingRoomTypeMatrixId,
                    CheckInDate: me.CheckInDate,
                    CheckOutDate: me.CheckOutDate,
                    RatePlanId: ratePlanId
                },
                dataType: 'json',
                success: function (data) {
                    var priceList = data.data;
                    var singlePrice = priceList.reduce((sum, item) => sum + item.amount, 0);
                    const totalAmount = priceList.reduce((sum, item) => sum + item.amount, 0) * roomCount;
                    $(`#roomAmount_${rowIndex}`).val(totalAmount);
                    $(`input[name="roomList[${rowIndex}].PriceSelected`).val(singlePrice);
                    updateAmount();
                }
            });
        } else {
            $(`#roomAmount_${rowIndex}`).val(0);
        }
    }

    updateAmount = function () {
        let total = 0;
        $('.selectedRoomAmount').each(function () {
            const val = parseFloat($(this).val());
            if (!isNaN(val)) total += val;
        });
        $('#roomChargesTotal').html(total);
        $('#totalAmount').html(`MYR ${total}`);
    }

    updateTotalAmountView = function () {
        $('#roomInformationList').on('change', function () {
            updateAmount();
        })
    }

    function validateAtLeastOneRoomSelected() {
        let isValid = false;
        document.querySelectorAll('select[name$=".NoOfRoom"]').forEach(select => {
            if (parseInt(select.value) > 0) {
                isValid = true;
            }
        });
        return isValid;
    }

    this.init = function () {
        startEndDatePickers('#CheckInDate', '#CheckOutDate', true);
        updateNightSelected('#CheckInDate', '#checkInDateDisplay');
        updateNightSelected('#CheckOutDate', '#checkOutDateDisplay');
        updateDateSelected();
        selectRoomTypeEnable(true);
        tf1 = new tableForm("#tblFileList", "ContactPerson.DocumentList", "AC");
        tf1.init();
        updateTotalAmountView();
        formSubmitHandler();
        handleSubmitAndCheckIn();
    }
}