var calendar;
var startDate;
var endDate;
var RateAllotmentSummaary = function () {
    var me = this;
    me.ratePlanId = null;

    this.init = function () {
        beddingTypeAllotmentSummaryModel(me.ratePlanId);

        $('input[type=radio][name=InventoryType]').on("change", function () {
            beddingTypeAllotmentSummaryModel(me.ratePlanId);
        });
    };




    var beddingTypeAllotmentSummaryModel = function (id) {
        var RatePlanId = id ? id : $("#hotelAllotmentContainer #Id").val()
        var RoomTypeId = $('input[name="InventoryType"]:checked').val();
        var calendarEl = document.getElementById('rateAllotmentSummaryCalendar');
        calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'dayGridMonth',
            height: 'auto',
            contentHeight: "auto",
            events: {
                url: '/SuperAdmin/RateAllotmentSummary/GetRateAllotmentSummary',
                type: 'GET',
                extraParams: {
                    RatePlanId: RatePlanId,
                    RoomTypeId: RoomTypeId
                },
            },
            eventContent: function (arg) {

                // Define a variable to hold the HTML content

                var htmlContent = '<b>' + arg.event.title + '</b>' +
                    '<br>Amount: ' + arg.event.extendedProps.amount + '(' + arg.event.extendedProps.markupText + 'm/u)';
                // Check if there are meal plans
                if (arg.event.extendedProps.mealPlan && arg.event.extendedProps.mealPlan.length > 0) {
                    // Iterate over meal plans and add them to the HTML content
                    htmlContent += '<br><span>Meal Plan </span>:';

                    arg.event.extendedProps.mealPlan.forEach(function (meal) {
                        htmlContent += '<br>Incl ' + meal.mealType + ': ' + (meal.isIncluded ? 'Yes' : 'No') + ' (' + meal.pax + ')';
                    });
                }
                // Check if there are extra beds
                if (arg.event.extendedProps.extraBed && arg.event.extendedProps.extraBed.length > 0) {
                    // Iterate over extra beds and add them to the HTML content
                    htmlContent += '<br><span>Extra Bed </span>:';
                    arg.event.extendedProps.extraBed.forEach(function (bed) {
                        htmlContent += '<br>Incl ' + bed.mealType + ': ' + (bed.isIncluded ? 'Yes' : 'No');
                    });
                }

                htmlContent += '<br>Allotment: ' + arg.event.extendedProps.allotments + '/' + arg.event.extendedProps.bookedRoom;
                htmlContent += '<br><button class="view-more-btn">View More</button>';

                // Return the HTML content
                return {
                    html: htmlContent
                };
            },
            eventClick: function (info) {
                ajaxCall({
                    url: '/SuperAdmin/RateAllotmentSummary/ViewSummary',
                    type: 'POST',
                    data: info.event.extendedProps,
                    dataType: 'html',
                    success: function (data) {
                        $('body').append(data);
                        openModalWithoutValidation("myModal");

                    }
                });
            },
        });
        calendar.render();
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