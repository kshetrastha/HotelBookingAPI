var SelfBooking = function () {
    var me = this;
    me.hotelId = '';
    me.hotelName = '';
    me.checkInDate = '';
    me.checkOutDate = '';
    me.room = '';
    me.adult = '';
    me.child = '';
    searchFormInitialize = function () {
        $('#btn-search').on('click', function () {
            me.hotelId = $("#searchForm #HotelId").val();
            me.hotelName = $("#searchForm #HotelName").val();
            me.checkInDate = $('#searchForm #CheckInDate').val();
            me.checkOutDate = $('#searchForm #CheckOutDate').val();
            me.adult = $('#searchForm  #Adult').val();
            me.child = $('#searchForm #Child').val();
            me.room = $('#searchForm #Room').val();
            var data = {
                HotelId: me.hotelId,
                HotelName: me.hotelName,
                Room: me.room,
                Adult: me.adult,
                Child: me.child,
                CheckInDate: me.checkInDate,
                CheckOutDate: me.checkOutDate
            };
            ajaxCall({
                type: 'POST',
                dataType: 'html',
                url: `/SuperAdmin/Hotel/Booking`,
                data: data,
                success: function (data) {
                    $('#dataListDiv').html(data);
                    getTotalInitialize();
                    $('#dataListTotal').html('');
                }
            });
        });
    }

    getTotalInitialize = function () {
        $('#GetTotalPrice').on('click', function () {
            selectedRoom = [];
            $('.hotelRateSelectionClass').each(function (i, obj) {
                if (obj.value != '' && obj.value > 0) {
                    var beddingId = obj.dataset.beddingid;
                    var roomTypeId = obj.dataset.roomtypeid;
                    var hotelId = obj.dataset.hotelid;
                    var ratePlanId = obj.dataset.rateplanid;
                    var roomName = obj.dataset.roomname;
                    var amount = obj.dataset.amount;
                    var roomCount = obj.value;
                    selectedRoom.push({
                        BeddingRoomTypeMatrixId: beddingId,
                        HotelRoomTypeId: roomTypeId,
                        HotelId: hotelId,
                        RatePlanId: ratePlanId,
                        RoomName: roomName,
                        NoOfRoom: roomCount,
                        Amount: amount
                    })
                }
            });
            getTotalView();
        });
    }
    getTotalView = function () {
        var dataList = {
            hotelId: me.hotelId,
            hotelName: me.hotelName,
            checkInDate: me.checkInDate,
            checkOutDate: me.checkOutDate,
            Room: me.room,
            Adult: me.adult,
            Child: me.child,
            roomList: selectedRoom
        };
        ajaxCall({
            type: 'POST',
            dataType: 'html',
            url: `/SuperAdmin/Hotel/GetTotal`,
            data: dataList,
            success: function (data) {
                $('#dataListTotal').html(data);
                ContactPersonInit();
            }
        });
    }

    ContactPersonInit = function () {
        $('#reserveNowBtn').on('click', function () {
            var dataList = {
                hotelId: me.hotelId,
                hotelName: me.hotelName,
                checkInDate: me.checkInDate,
                checkOutDate: me.checkOutDate,
                Room: me.room,
                Adult: me.adult,
                Child: me.child,
                roomList: selectedRoom
            };
            ajaxCall({
                type: 'POST',
                dataType: 'html',
                url: `/SuperAdmin/Hotel/BookNow`,
                data: dataList,
                success: function (data) {
                    $("body").append(data)
                    removeExistingValidationError();
                    openModalWithoutValidation("BookNowModal");
                    $("#createButton").on("click", function () {
                        $('#bookNowForm').trigger("submit");
                    });
                    handleBookNowSubmit();
                }
            });
        });
    }

    handleBookNowSubmit = function () {
        $("#bookNowForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#bookNowForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Hotel/CreateBooking",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    // form posted successfully
                    if (data.succeeded) {
                        $("#BookNowModal").modal('toggle');
                        $('#btn-search').trigger('click');
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#bookNowForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    this.init = function () {
        searchFormInitialize();
        getTotalInitialize();
        initializedatePicker("#searchForm #CheckInDate", me.checkInDate);
        initializedatePicker("#searchForm #CheckOutDate", me.checkInDate);
    }
}

var initializedatePicker = function (id, strtDate) {
    $(id).datepicker({
        startDate: strtDate,
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
    });
}
