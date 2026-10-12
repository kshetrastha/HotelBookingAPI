var FrontDesk = function () {
    var me = this;
    me.hotelId = '';
    me.hotelName = '';
    me.checkInDate = '';
    me.checkOutDate = '';
    me.room = '';
    me.adult = '';
    me.child = '';

    searchFormInitialize = function () {
        $('#btn-search').on('click', function (e) {
            e.preventDefault();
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
                url: `/FrontDesk/Home/Index`,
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
                var selectedOption = $(this).find('option:selected');
                var value = selectedOption.val();
                if (value != '' && value > 0) {
                    var beddingId = selectedOption.data('beddingid');
                    var roomTypeId = selectedOption.data('roomtypeid');
                    var hotelId = selectedOption.data('hotelid');
                    var ratePlanId = selectedOption.data('rateplanid');
                    var roomName = selectedOption.data('roomname');
                    var amount = selectedOption.data('amount');
                    var roomCount = value;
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
            url: `/FrontDesk/Home/GetTotal`,
            data: dataList,
            success: function (data) {
                $('#dataListTotal').html(data);
            }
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
