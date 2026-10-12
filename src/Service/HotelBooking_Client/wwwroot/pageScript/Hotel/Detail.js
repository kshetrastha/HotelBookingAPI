var HotelDetail = function () {
    var me = this;
    me.initialSearchKey = '';
    me.start = '';
    me.end = '';
    me.Nationality = '';
    me.DateRange = '';
    me.Room = '';
    me.Adult = '';
    me.Child = '';

    changeDateDetails = function () {
        $("#searchHotelDetail").on('click', function () {
            var hotelId = $("#searchDetailForm #Id").val();
            var searchKey = $("#searchDetailForm #CityName").val();
            var dateRange = $('#searchDetailForm #DateRange').val();

            var counterData = {
                hotelId: hotelId,
                searchKey: searchKey,
                DateRange: dateRange,
            };

            var pax = [];
            $('#paxListDiv .paxItem').each(function () {
                var roomNum = $(this).find('#romNum').val();
                var adult = $(this).find('.adultCounter').html();
                var child = $(this).find('.childCounter').html();

                pax.push({
                    RoomNumber: roomNum,
                    Adult: parseInt(adult),
                    Child: parseInt(child)
                });
            });
            pax.forEach(function (item, index) {
                counterData[`PAX[${index}].RoomNumber`] = item.RoomNumber;
                counterData[`PAX[${index}].Adult`] = item.Adult;
                counterData[`PAX[${index}].Child`] = item.Child;
            });
            var params = $.param(counterData);

            window.location.href = `/Hotel/Detail?${params}`;

        });
    }

    roomConfirmationPopup = function () {
        var pax = [];
        $('#paxListDiv .paxItem').each(function () {
            var roomNum = $(this).find('#romNum').val();
            var adult = $(this).find('.adultCounter').html();
            var child = $(this).find('.childCounter').html();

            pax.push({
                RoomNumber: roomNum,
                Adult: parseInt(adult),
                Child: parseInt(child)
            });
        });
        var dataList = {
            Nationality: me.Nationality,
            DateRange: me.DateRange,
            Room: me.Room,
            Adult: me.Adult,
            Child: me.Child,
            pax: pax,
            roomList: selectedRoom
        };
        ajaxCall({
            type: 'POST',
            dataType: 'html',
            url: `/Hotel/RoomConfirmation`,
            data: dataList,
            success: function (data) {
                $('#selectedRoomTypesReservation').html(data);
                stickyRoomPrice();
            }
        });
    }

    RoomDetail = function (Id) {
        var modelId = `#showroom_info_${Id}`
        ajaxCall({
            type: 'GET',
            dataType: 'html',
            url: `/Hotel/RoomDetail?BeddingRoomTypeMatrixId=${Id}`,
            success: function (data) {
                $('body').append(data);
                cruiseSlider();
                galleryInit();
                ToggleRoomDetail(modelId);
            }
        });
    }

    ToggleRoomDetail = function (modelId) {
        var $showroomInfo = $(modelId);
        $showroomInfo.toggleClass($showroomInfo.data('x-toggle'));
    }

    CloseRoomDetail = function (Id) {
        var modelId = `#showroom_info_${Id}`
        $(modelId).remove();
    }

    selectionChange = function () {
        selectedRoom = [];
        $('.hotelRateSelectionClass').each(function (i, obj) {
            if (obj.value != '') {
                var beddingId = obj.dataset.beddingid;
                var roomTypeId = obj.dataset.roomtypeid;
                var hotelId = obj.dataset.hotelid;
                var ratePlanId = obj.dataset.rateplanid;
                var roomName = obj.dataset.roomname;
                var roomCount = obj.value;
                var selectedPrice = obj.options[obj.selectedIndex].dataset.selectedprice
                selectedRoom.push({
                    BeddingRoomTypeMatrixId: beddingId,
                    HotelRoomTypeId: roomTypeId,
                    HotelId: hotelId,
                    RatePlanId: ratePlanId,
                    RoomName: roomName,
                    NoOfRoom: roomCount,
                    PriceSelected: selectedPrice
                })
            }
        });
        roomConfirmationPopup();
    }

    stickyRoomPrice = function () {
        var $sticky = $('.sticky');
        var $stickyrStopper = $('.sticky-stopper');
        if (!!$sticky.offset()) { // make sure ".sticky" element exists

            var generalSidebarHeight = $sticky.innerHeight();
            var stickyTop = $sticky.offset().top;
            var stickOffset = 120;
            var stickyStopperPosition = $stickyrStopper.offset().top;
            var stopPoint = stickyStopperPosition - generalSidebarHeight - stickOffset;
            var diff = stopPoint + stickOffset;
            $(window).scroll(function () { // scroll event
                var windowTop = $(window).scrollTop(); // returns number

                if (stopPoint < windowTop) {
                    $sticky.css({ position: 'absolute', top: diff });
                } else if (stickyTop < windowTop + stickOffset) {
                    $sticky.css({ position: 'fixed', top: stickOffset });
                } else {
                    $sticky.css({ position: 'absolute', top: 'initial' });
                }
            });
        }
    }

    this.init = function () {
        $('#DateRange').daterangepicker({
            startDate: moment(me.start),
            endDate: moment(me.end),
            opens: 'left'
        });
        changeDateDetails();
        stickyRoomPrice();
        roomCountChange();

        $('.post-list').masonry({
            itemSelector: '.post-card',
            percentPosition: 'true',
            fitWidth: true,
        });
    }
}