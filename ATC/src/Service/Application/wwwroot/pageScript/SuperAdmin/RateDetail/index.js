var calendar;
var startDate;
var endDate;
var RateDetail = function () {
    var me = this;
    this.ratePlanId = null;

    this.init = function () {
        getDataBasedOnRoomType(me.ratePlanId);
        $('input[type=radio][name=RoomTypeList]').on("change", function () {
            getDataBasedOnRoomType(me.ratePlanId);
        });

        $('input[type=radio][name=InventoryType]').on("change", function () {
            beddingTypeRateModel();
        });
    };

    getDataBasedOnRoomType = function (id) {
        var hotelId = $("#HotelId").val();
        var roomTypeId = $('input[name="RoomTypeList"]:checked').val();
        ajaxCall({
            url: '/SuperAdmin/RateDetail/GetDetails',
            type: 'GET',
            data: { hotelId: hotelId, ratePlanId: id, roomTypeId: roomTypeId },
            dataType: 'html',
            success: function (data) {
                $("#rateAddOrUpdateContainer").html(data);
                startDate = $("#hotelInventoryForm #StartDate").val();
                endDate = $("#hotelInventoryForm #EndDate").val();

                initializedatePicker("#hotelInventoryForm #StartDate");
                initializedatePicker("#hotelInventoryForm #EndDate");
                initializedatePicker("#chargeablesAddUpdateForm #StartDate");
                initializedatePicker("#chargeablesAddUpdateForm #EndDate");

                beddingSubmitHandler();
                beddingTypeRateModel(id);

                //chargeables logic
                chargeablesFormSubmitHandler();
                getchargeablesList(id);

                // Meal Plan logic
                mealPlanFromSubmitHandker();
                // Extra Bed Config
                extraBedFromSubmitHandker();

            }
        })
    }

    beddingSubmitHandler = function () {
        $("#submitRatesButton").on("click", function () {
            var selectedDays = $('#hotelInventoryForm .daysEnumHelpers:checkbox:checked').map(function () {
                return this.value;
            }).get();
            $("#hotelInventoryForm #SelectedDays").val(selectedDays.join(","));

            var selectedStartDate = $("#hotelInventoryForm #StartDate").val();
            var selectedEndDate = $("#hotelInventoryForm #EndDate").val();
            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }
            var form = $("#hotelInventoryForm")[0]
            ajaxCall({
                url: '/SuperAdmin/RateDetail/AddRates',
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

    beddingTypeRateModel = function (id) {
        var RatePlanId = id ? id : $("#hotelRateListContent #Id").val()
        var RoomTypeId = $('input[name="InventoryType"]:checked').val();
        var calendarEl = document.getElementById('beddingRatesCalendar');
        calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'dayGridMonth',
            height: 'auto',
            contentHeight: "auto",
            events: {
                url: '/SuperAdmin/RateDetail/GetRateDetailRange',
                type: 'GET',
                extraParams: {
                    RatePlanId: RatePlanId,
                    RoomTypeId: RoomTypeId
                },
            },

            eventContent: function (arg) {
                return RateDetailsShow(arg);
            },
            eventClick: function (info) {
                ajaxCall({
                    url: '/SuperAdmin/RateDetail/GetUpdateRatesView',
                    type: 'POST',
                    data: info.event.extendedProps,
                    dataType: 'html',
                    success: function (data) {
                        $('body').append(data);
                        openModalWithoutValidation("updateRatesDetail");
                        handleRateDetailSubmit();
                    }
                });
            },
        });
        calendar.render();
    }

    var RateDetailsShow = function (arg) {
        var htmlContent = '<b>' + arg.event.title + '</b>' +
            '<br>Amount: ' + arg.event.extendedProps.amount + '(' + arg.event.extendedProps.markupText + 'm/u)';

        function appendItems(items, title, chargeKey, markupKey) {
            if (items && Array.isArray(items)) {
                htmlContent += '<br><span>' + title + '</span>:';
                items.forEach(function (item) {
                    htmlContent += '<br>Incl ' + item.mealType + ': ' + (item.isIncluded ? 'Yes' : 'No') +
                        //'<br>ADT : ' + item[chargeKey] + '(' + (item.adIsMarkupPercentage ? item[markupKey] + '%' : item[markupKey]) + ' m/u)';
                        '<br>ADT: ' + item.markUpForCalender;
                        appendChildItems(item.childItems, item.childText, 'chCharge', 'chMarkup');
                });
            }
        }

        function appendChildItems(childItems, childTitle, chargeKey, markupKey) {
            if (childItems && Array.isArray(childItems)) {
                //childItems.forEach(function (child) {
                //    htmlContent += '<br>' + child[childTitle] + ' : ' + child[chargeKey] +
                //        '(' + (child.adIsMarkupPercentage ? child[markupKey] + '%' : child[markupKey]) + ' m/u)';
                //});
                childItems.forEach(function (child) {
                    htmlContent += '<br>' + child[childTitle] + ' : ' + childItems.markUpForChildCalender ;
                });
            }
        }

        appendItems(arg.event.extendedProps.mealPlan, "Meal Plan", "adCharge", "adMarkup");
        appendItems(arg.event.extendedProps.extraBed, "Extra Bed", "charge", "markup");

        return {
            html: htmlContent
        };
    }
    getchargeablesList = function (id) {
        showPreLoader();
        ajaxCall({
            url: '/SuperAdmin/RateDetail/GetChargeablesList',
            type: 'GET',
            data: { RatePlanId: id },
            dataType: 'html',
            success: function (data) {
                $("#chargeablesListContainer").html(data);
                clearChargeablesAddUpdateForm(id);
            }
        });
    }

    chargeablesFormSubmitHandler = function () {
        $("#submitChargeablesAddUpdateForm").on('click', function (e) {
            e.preventDefault();
            var selectedStartDate = $("#chargeablesAddUpdateForm #StartDate").val()
            if (!IsValidDateSelected(selectedStartDate)) {
                showTopBarMessage("error", "Invalid start date selected.");
                return;
            }
            var selectedEndDate = $("#chargeablesAddUpdateForm #EndDate").val()
            if (!IsValidDateSelected(selectedEndDate)) {
                showTopBarMessage("error", "Invalid end date selected.");
                return;
            }
            var ratePlanId = $("#hotelInventoryForm #Id").val();
            var form = $("#chargeablesAddUpdateForm")[0]

            ajaxCall({
                url: '/SuperAdmin/RateDetail/AddUpdateChargeables',
                type: 'POST',
                data: $(form).serialize(),
                dataType: 'json',
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                    if (data.succeeded)
                        getchargeablesList(ratePlanId);
                }
            });
        });
    }

    handleRateDetailSubmit = function () {
        $("#updateRateDetailButton").on("click", function () {
            var form = $("#updateRatesDetailForm")[0];
            ajaxCall({
                url: '/SuperAdmin/RateDetail/UpdateRates',
                type: 'PUT',
                data: $(form).serialize(),
                dataType: 'json',
                success: function (response) {
                    $("#updateRatesDetail").modal('toggle');
                    calendar.refetchEvents();
                    showTopBarMessage("success", "Rate updated successfully.");
                }
            });
        });
    }

    getChargeableform = function (data) {
        ajaxCall({
            url: '/SuperAdmin/RateDetail/AddUpdateChargeables',
            type: 'GET',
            data: data,
            dataType: 'html',
            success: function (response) {
                $("#chargeablesAddUpdateContainer").html(response);
                chargeablesFormSubmitHandler();
                initializedatePicker("#chargeablesAddUpdateForm #StartDate");
                initializedatePicker("#chargeablesAddUpdateForm #EndDate");
            }
        });
    }

    deleteChargeablesDetail = function (id) {
        var ratePlanId = $("#hotelInventoryForm #Id").val();
        showDeleteConfirmation({ Id: id }, "/SuperAdmin/RateDetail/DeleteChargeables", null, null, function () { getchargeablesList(ratePlanId); })  // parameterized callback function passing
    }

    clearChargeablesAddUpdateForm = function (id) {
        getChargeableform({ RatePlanId: id });
    }

    editChargeablesDetail = function (id) {
        var ratePlanId = $("#hotelInventoryForm #Id").val();
        getChargeableform({ RatePlanId: ratePlanId, Id: id });
    }

    //meal paln section
    var mealPlanFromSubmitHandker = function () {

        $('.mealIsIncluded').on('click', function () {
            enableDisablePax($(this));
        });
        $("#submitMealPlanAddUpdateForm").on('click', function (e) {
            e.preventDefault();
            var selectedDays = $('#hotelInventoryForm .daysEnumHelpers:checkbox:checked').map(function () {
                return this.value;
            }).get();

            $("#mealPlanAddUpdateForm #SelectedDays").val(selectedDays.join(","));

            var selectedStartDate = $("#hotelInventoryForm #StartDate").val();
            var selectedEndDate = $("#hotelInventoryForm #EndDate").val();

            $("#mealPlanAddUpdateForm #StartDate").val(selectedStartDate);
            $("#mealPlanAddUpdateForm #EndDate").val(selectedEndDate);

            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }
            var selectedRoomIds = $('.room-checkbox:checked').map(function () {
                return $(this).attr('id');
            }).get();

            $("#mealPlanAddUpdateForm #BeddingRoomTypeMatrixIdList").val(JSON.stringify(selectedRoomIds));

            var ratePlanId = $("#hotelInventoryForm #Id").val();
            var form = $("#mealPlanAddUpdateForm")[0]

            ajaxCall({
                url: '/SuperAdmin/RateDetail/AddMealType',
                type: 'POST',
                data: $(form).serialize(),
                dataType: 'json',
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                    relaodMealPlan(ratePlanId);
                }
            });
        });
    }

    var enableDisablePax = function (element) {
        var dropdownName = $(element).attr('name');
        // Extract the index from the name attribute using regex
        var match = dropdownName.match(/\[(.*?)\]/);
        if (match && match.length > 1 && match[1]) {
            var index = match[1];

            // Get the value of the selected option
            //var included = $(element).prop('checked');
            var included = $(element).val() === 'true';

            // Select the Pax input field using the index
            var paxInput = $('input[name="MealPlan[' + index + '].Pax"]');

            // Disable the Pax input field if "No" is selected, otherwise enable it
            if (!included) {
                paxInput.val('');
                paxInput.prop('disabled', true);
            } else {

                paxInput.prop('disabled', false);
            }
        }
    }



    var relaodMealPlan = function (ratePlanId) {
        getDataBasedOnRoomType(ratePlanId)
    }

    clearMealPlanAddUpdateForm = function (Id) {
        var hotelId = $("#HotelId").val();
        var roomTypeId = $('input[name="RoomTypeList"]:checked').val();
        ajaxCall({
            url: '/SuperAdmin/RateDetail/RefreshMealPlan',
            type: 'GET',
            data: { hotelId: hotelId, ratePlanId: Id, roomTypeId: roomTypeId },
            dataType: 'html',
            success: function (data) {
                $("#MealConfigAddUpdateContainer").html(data);
                $('.mealIsIncluded').on('change', function () {
                    enableDisablePax($(this));
                });
            }
        });
    }

    // Extra Bed Configuration.
    var extraBedFromSubmitHandker = function () {
        $("#submitExtraBedAddUpdateForm").on('click', function (e) {
            e.preventDefault();
            var selectedDays = $('#hotelInventoryForm .daysEnumHelpers:checkbox:checked').map(function () {
                return this.value;
            }).get();
            $("#ExtraBedAddUpdateForm #SelectedDays").val(selectedDays.join(","));

            var selectedStartDate = $("#hotelInventoryForm #StartDate").val();
            var selectedEndDate = $("#hotelInventoryForm #EndDate").val();

            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }

            $("#ExtraBedAddUpdateForm #StartDate").val(selectedStartDate);
            $("#ExtraBedAddUpdateForm #EndDate").val(selectedEndDate);

            // get Selected room type
            var selectedRoomIds = $('.extraBed-room-checkbox:checked').map(function () {
                return this.id.replace('extrabed_', ''); // Remove "extrabed_" prefix
            }).get();
            $("#ExtraBedAddUpdateForm #BeddingRoomTypeMatrixIdList").val(JSON.stringify(selectedRoomIds));

            var ratePlanId = $("#hotelInventoryForm #Id").val();
            var form = $("#ExtraBedAddUpdateForm")[0];

            ajaxCall({
                url: '/SuperAdmin/RateDetail/ConfigureExtraBed',
                type: 'POST',
                data: $(form).serialize(),
                dataType: 'json',
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                    relaodMealPlan(ratePlanId);
                }
            });
        });
    }
    clearExtraBedAddUpdateForm = function (Id) {
        var hotelId = $("#HotelId").val();
        var roomTypeId = $('input[name="RoomTypeList"]:checked').val();
        ajaxCall({
            url: '/SuperAdmin/RateDetail/RefreshExtraBedFrom',
            type: 'GET',
            data: { hotelId: hotelId, ratePlanId: Id, roomTypeId: roomTypeId },
            dataType: 'html',
            success: function (data) {
                $("#ExtraBedConfigAddUpdateContainer").html(data);
                extraBedFromSubmitHandker();
            }
        });
    }

}

var IsValidDateSelected = function (selectedDate) {
    return (new Date(selectedDate) >= new Date(startDate) && new Date(selectedDate) <= new Date(endDate));
}

var initializedatePicker = function (id) {
    $(id).datepicker({
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
        startDate: startDate,
        endDate: endDate
    });
}

var showRatePlanList = function () {
    var hotelId = $("#HotelId").val();
    window.location.replace('/SuperAdmin/HotelRate?hotelId=' + hotelId + '');
}