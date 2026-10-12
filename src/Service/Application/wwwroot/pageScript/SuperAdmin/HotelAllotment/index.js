var calendar;
var startDate;
var endDate;
var HotelAllotment = function () {
    var me = this;
    me.ratePlanId = null;

    this.init = function () {
        allotment(me.ratePlanId);

        $('input[type=radio][name=AllotmentRoomTypeList]').on("change", function () {
            allotment(me.ratePlanId);
        });

        $('input[type=radio][name=InventoryType]').on("change", function () {
            beddingTypeAllotmentModel(me.ratePlanId);
        });
    };

    allotment = function (id) {
        var hotelId = $("#HotelId").val();
        var roomTypeId = $('input[name="AllotmentRoomTypeList"]:checked').val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelAllotment/GetDetails",
            data: { hotelId: hotelId, ratePlanId: id, roomTypeId: roomTypeId },
            dataType: "html",
            success: function (response) {
                $("#allotmentAddOrUpdateContainer").html(response);
                initializedatePicker("#hotelAllotmentForm #StartDate");
                initializedatePicker("#hotelAllotmentForm #EndDate");
                beddingTypeAllotmentModel(id);
                SetValueOnChangeOfShared()
                allotmentSubmitHandler();
            }
        });
    }

    var SetValueOnChangeOfShared = function () {
        $("#checkShared").on('change', function () {
            var isChecked = $(this).is(":checked");
            $("#SharedAllotment").prop("readonly", !isChecked);
            $("input[name^='AllotmentList']").prop("readonly", isChecked);
        });

        $("input[name^='allotmentCheck']").on('change', function () {
            var index = $(this).closest('th').index();
            var finalIndex = index - 1;
            var isChecked = $(this).is(":checked");
            $("input[name='AllotmentList[" + finalIndex + "].Allotments']").prop("readonly", !isChecked);
        });
    }
    allotmentSubmitHandler = function () {

        $("#submitAllotmentButton").on("click", function () {
            var selectedDays = $('#hotelAllotmentForm .daysEnumHelpers:checkbox:checked').map(function () {
                return this.value;
            }).get();
            $("#hotelAllotmentForm #SelectedDays").val(selectedDays.join(","));

            //get selected allotment type value
            var SelectedAllotMentType = $("input[name='TopupAllotment']:checked").val();
            $("#hotelAllotmentForm #TopupAllotment").val(SelectedAllotMentType);


            var selectedStartDate = $("#hotelAllotmentForm #StartDate").val();
            var selectedEndDate = $("#hotelAllotmentForm #EndDate").val();
            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }
            var form = $("#hotelAllotmentForm")[0]
            ajaxCall({
                url: '/SuperAdmin/HotelAllotment/AddAllotment',
                type: 'GET',
                data: $(form).serialize(),
                dataType: 'json',
                success: function (data) {
                    calendar.refetchEvents();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        })
    }

    beddingTypeAllotmentModel = function (id) {
        var RatePlanId = id ? id : $("#hotelAllotmentContainer #Id").val()
        var RoomTypeId = $('input[name="InventoryType"]:checked').val();
        var calendarEl = document.getElementById('beddingRatesCalendar');
        calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'dayGridMonth',
            height: 'auto',
            contentHeight: "auto",
            events: {
                url: '/SuperAdmin/HotelAllotment/GetAllotmentDetailRange',
                type: 'GET',
                extraParams: {
                    RatePlanId: RatePlanId,
                    RoomTypeId: RoomTypeId
                },
            },
            eventContent: function (arg) {
                return {
                    html: '<b>' + arg.event.title + '</b>'
                        + '<br>Type: ' + arg.event.extendedProps.allotmentTypeText
                        + '<br>Allotment: ' + arg.event.extendedProps.allotments + '/' + arg.event.extendedProps.bookedRoom
                        + '<br>Cut Off Days: ' + arg.event.extendedProps.cutOffDays
                        + '<br>Extra Bed: ' + (arg.event.extendedProps.isExtraBedAvailable ? 'Yes' : 'No')
                        + '<br>On Request: ' + (arg.event.extendedProps.onRequest ? 'Yes' : 'No')
                };
            },
            eventClick: function (info) {
                ajaxCall({
                    url: '/SuperAdmin/HotelAllotment/GetUpdateAllotmentView',
                    type: 'GET',
                    data: info.event.extendedProps,
                    dataType: 'html',
                    success: function (data) {
                        $('body').append(data);
                        openModalWithoutValidation("updateAllotmentDetail");
                        handleAllotmentDetailSubmit();
                    }
                });
            },
        });
        calendar.render();
    }

    handleAllotmentDetailSubmit = function () {
        $("#updateAllotmentDetailButton").on('click', function () {
            var form = $("#updateAllotmentDetailForm")[0]
            ajaxCall({
                url: '/SuperAdmin/HotelAllotment/UpdateAllotment',
                type: 'POST',
                data: $(form).serialize(),
                dataType: 'json',
                success: function (data) {
                    $("#updateAllotmentDetail").modal('toggle');
                    calendar.refetchEvents();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
}
var initializedatePicker = function (id) {
    $(id).datepicker({
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
        startDate: startDate,
        endDate: endDate
    });
}

var IsValidDateSelected = function (selectedDate) {
    return (new Date(selectedDate) >= new Date(startDate) && new Date(selectedDate) <= new Date(endDate));
}

var showRatePlanList = function () {
    var hotelId = $("#HotelId").val();
    window.location.replace('/SuperAdmin/HotelRate?hotelId=' + hotelId + '');
}