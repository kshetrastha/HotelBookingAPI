var OFFSET = 120;
var BREAK = 1202;

// Booking widget sidebar — stable, never replaced by AJAX
var $bookingSidebar = $('.col-xl-4.sticky-wrapper .sticky').first();
var $bookingSidebarStopper = $('.col-xl-4.sticky-wrapper').siblings('.sticky-stopper').first();
var $bookingSidebarParent = $('.col-xl-4.sticky-wrapper').first();

// Natural position of each sidebar before any sticky styles applied
var bookingSidebarPos = {};
var reserveSidebarPos = {};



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

            if ($('#isthirdparty').val() == 'true' || $('#isthirdparty').val() == 'True') {
                var counterData = {
                    searchKey: searchKey,
                    DateRange: dateRange,
                    city: searchKey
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

                window.location.href = `/Hotel/searchHotel?${params}`;

            }
            else {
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
            }



        });
    }
    roomConfirmationTravelPrologue = function () {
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
            roomList: selectedRoom,
            Address: $('#Address').val(),
            hotelDetails: $('#HotelDetails').val(),
            Currency: $('#Currency').val()
        };
        ajaxCall({
            type: 'POST',
            dataType: 'html',
            url: `/Hotel/RoomConfirmationTP`,
            data: dataList,
            success: function (data) {
                $('#selectedRoomTypesReservation').html(data);
                stickyRoomPrice();
                stickyInit();

            }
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
                var displayPrice = obj.options[obj.selectedIndex].dataset.displayprice
                var currency = obj.options[obj.selectedIndex].dataset.currency
                selectedRoom.push({
                    BeddingRoomTypeMatrixId: beddingId,
                    HotelRoomTypeId: roomTypeId,
                    HotelId: hotelId,
                    RatePlanId: ratePlanId,
                    RoomName: roomName,
                    NoOfRoom: roomCount,
                    PriceSelected: selectedPrice,
                    DisplayPrice: displayPrice,
                    Currency: currency
                })
            }
        });
        roomConfirmationPopup();
    }

    // on select room event only for travel Prologue

    selectionChangeTP = function (selectElement) {

        if (selectedRoom.length === 0) {
            SelectTPRoom(selectElement)

        }
        else {


            showConfirmationMessage('Are you selection this Room? this will remove your previous selection',
                false, function () {
                    SelectTPRoom(selectElement)
                }, function () {

                    $(selectElement).val('');
                })
        }
    }

    SelectTPRoom = function (selectElement) {
        selectedRoom = [];

        if (!selectElement.value) {
            return;
        }

        selectedRoom.push({
            HotelId: selectElement.dataset.hotelid,
            RequestCode: selectElement.dataset.requestcode,
            AvailToken: selectElement.dataset.availtoken,
            ProviderCode: selectElement.dataset.providercode,
            roomDescription: selectElement.dataset.description,
            roomTotalCoastInclusive: selectElement.dataset.totalcostinclusive,
            numberOfRooms: selectElement.options[selectElement.selectedIndex].dataset.noofrooms,
            PriceSelected: selectElement.options[selectElement.selectedIndex].dataset.selectedprice,
            roomNumber: selectElement.dataset.roomno,
            roomtypecode: selectElement.dataset.roomtypecode,
            roomcategorycode: selectElement.dataset.roomcategorycode,
            roomcode: selectElement.dataset.roomcode,
            source: selectElement.dataset.source
        });
        $('.hotelRateSelectionClassTp').not(selectElement).val('');
        roomConfirmationTravelPrologue()
    }

    //selectionChangeTP = function () {
    //    selectedRoom = [];
    //    $('.hotelRateSelectionClassTp').each(function (i, obj) {
    //        if (obj.value != '') {
    //            var hotelId = obj.dataset.hotelid;
    //            var requestCode = obj.dataset.requestcode;
    //            var AvailToken = obj.dataset.availtoken;
    //            var ProviderCode = obj.dataset.providercode;
    //            var roomNumber = obj.dataset.roomno;
    //            var roomDescription = obj.dataset.description;
    //            var roomTotalCoastInclusive = obj.dataset.totalcostinclusive;
    //            var roomtypecode = obj.dataset.roomtypecode;
    //            var roomcategorycode = obj.dataset.roomcategorycode;
    //            var roomcode = obj.dataset.roomcode;
    //            var source = obj.dataset.source;
    //            var selectedPrice = obj.options[obj.selectedIndex].dataset.selectedprice
    //            var numberOfRooms = obj.options[obj.selectedIndex].dataset.noofrooms
    //            selectedRoom.push({
    //                HotelId: hotelId,
    //                RequestCode: requestCode,
    //                AvailToken: AvailToken,
    //                ProviderCode: ProviderCode,
    //                roomDescription: roomDescription,
    //                roomTotalCoastInclusive: roomTotalCoastInclusive,
    //                numberOfRooms: numberOfRooms,
    //                PriceSelected: selectedPrice,
    //                roomNumber: roomNumber,
    //                roomtypecode: roomtypecode,
    //                roomcategorycode: roomcategorycode,
    //                roomcode: roomcode,
    //                source: source
    //            })
    //        }
    //    });
    //    roomConfirmationTravelPrologue()
    //}

    stickyRoomPrice = function () {
        stickyInit();
    }

    this.init = function () {
        $('#DateRange').daterangepicker({
            startDate: moment(me.start),
            endDate: moment(me.end),
            minDate: moment(),
            maxDate: moment().add(365, 'days'),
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


function getReserveSidebar() {
    return $('#selectedRoomTypesReservation .sidebar.sticky').first();
}

function getReserveSidebarParent() {
    return $('#selectedRoomTypesReservation').first();
}

function savePositions() {
    var $reserveSidebar = getReserveSidebar();

    $bookingSidebar.css({ position: '', top: '', left: '', width: '' });
    $reserveSidebar.css({ position: '', top: '', left: '', width: '' });

    var bookingRect = $bookingSidebar[0].getBoundingClientRect();
    bookingSidebarPos = {
        top: bookingRect.top + window.pageYOffset,
        left: bookingRect.left,
        width: bookingRect.width
    };

    if ($reserveSidebar.length) {
        var reserveRect = $reserveSidebar[0].getBoundingClientRect();
        reserveSidebarPos = {
            top: reserveRect.top + window.pageYOffset,
            left: reserveRect.left,
            width: reserveRect.width
        };
    }
}

function updateSidebars() {
    var $reserveSidebar = getReserveSidebar();
    var $reserveSidebarParent = getReserveSidebarParent();

    var windowWidth = $(window).width();
    var scrollTop = $(window).scrollTop();

    if (windowWidth < BREAK) {
        $bookingSidebar.css({ position: '', top: '', left: '', width: '' });
        $reserveSidebar.css({ position: '', top: '', left: '', width: '' });
        return;
    }

    // ── Booking Widget Sidebar ── (unchanged)
    var bookingHeight = $bookingSidebar.outerHeight(true);
    var bookingStopAt = $bookingSidebarStopper.offset().top - bookingHeight - OFFSET;

    if (scrollTop >= bookingStopAt) {
        $bookingSidebar.css({
            position: 'absolute',
            top: bookingStopAt - $bookingSidebarParent.offset().top + OFFSET,
            left: '',
            width: bookingSidebarPos.width
        });
    } else if (scrollTop + OFFSET >= bookingSidebarPos.top) {
        $bookingSidebar.css({
            position: 'fixed',
            top: OFFSET,
            left: bookingSidebarPos.left,
            width: bookingSidebarPos.width
        });
    } else {
        $bookingSidebar.css({ position: '', top: '', left: '', width: '' });
    }

    // ── Reserve Sidebar ──
    if (!$reserveSidebar.length) return;

    var reserveHeight = $reserveSidebar.outerHeight(true);
    var roomGridBottom = $reserveSidebarParent.offset().top + $reserveSidebarParent.outerHeight(true);
    var reserveStopAt = roomGridBottom - reserveHeight - OFFSET;

    if (scrollTop >= reserveStopAt) {
        $reserveSidebar.css({
            position: 'absolute',
            top: reserveStopAt - $reserveSidebarParent.offset().top + OFFSET,
            left: '',
            width: reserveSidebarPos.width
        });
    } else if (scrollTop + OFFSET >= reserveSidebarPos.top) {
        $reserveSidebar.css({
            position: 'fixed',
            top: OFFSET,
            left: reserveSidebarPos.left,
            width: reserveSidebarPos.width
        });
    } else {
        $reserveSidebar.css({ position: '', top: '', left: '', width: '' });
    }
}


var stickyInit = function () {
    // Unbind first to prevent stacking duplicate handlers on each AJAX call
    $(window).off('scroll.sticky resize.sticky');

    function init() {
        savePositions();
        updateSidebars();
    }

    $(window).on('scroll.sticky', updateSidebars);
    $(window).on('resize.sticky', init);

    setTimeout(init, 150);
    $(window).on('load', init);
}


