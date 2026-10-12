var JobSchedule = function () {
    var me = this;

    this.init = function () {
        JobScheduleSubmitHandler();
    };

    JobScheduleSubmitHandler = function () {
        $("#submitJobScheduleButton").on("click", function () {
            formData = "";
            var form = $("#jobScheduleForm");
            formData = form.serializeArray();

            ajaxCall({
                url: '/SuperAdmin/JobSchedule/Create',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        setTimeout(function () {
                            window.location.href = "/superadmin/JobSchedule";
                        }, 3000);
                    }
                    removeExistingValidationError();

                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#jobScheduleForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                },
            });
        });
    }
}

var UpdateJobSchedule = function () {
    var me = this;

    this.init = function () {
        initializeMonthDays();
        initializeScheduler();
        JobScheduleSubmitHandler();
    };

    JobScheduleSubmitHandler = function () {
        $("#submitJobScheduleButton").on("click", function () {
            formData = "";
            var form = $("#jobScheduleForm");
            formData = form.serializeArray();

            ajaxCall({
                url: '/SuperAdmin/JobSchedule/Update',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        setTimeout(function () {
                            window.location.href = "/superadmin/JobSchedule";
                        }, 3000);
                    }
                    removeExistingValidationError();

                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#jobScheduleForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                },
            });
        });
    }
}
$(document).ready(function () {

    initializeMonthDays();
    initializeScheduler();

    $(".schedule-type").on("change", function () {
        updateUI();
        generateCronExpression();
    });

    $("#WeekDay, #MonthDay, #RunTime").on("change", function () {
        generateCronExpression();
    });

});

function initializeScheduler() {

    var cronExpression = $("#CronExpression").val();

    if (cronExpression) {
        parseCronExpression(cronExpression);
    }

    updateUI();

    generateCronExpression();

}

function parseCronExpression(cronExpression) {

    if (!cronExpression) return;

    var parts = cronExpression.split(" ");

    if (parts.length < 6) return;

    var minute = parts[1];
    var hour = parts[2];
    var dayOfMonth = parts[3];
    var month = parts[4];
    var dayOfWeek = parts[5];

    var scheduleType = "";
    var weekDay = "";
    var monthDay = "";

    if (dayOfMonth === "*" && dayOfWeek === "?") {

        scheduleType = "Daily";

    } else if (dayOfMonth === "?" && month === "*" && dayOfWeek !== "?" && dayOfWeek !== "*") {

        scheduleType = "Weekly";
        weekDay = dayOfWeek;

    } else if (dayOfMonth !== "*" && dayOfMonth !== "?" && dayOfWeek === "?") {

        scheduleType = "Monthly";
        monthDay = dayOfMonth;

    } else {

        return;

    }

    $("input[name='ScheduleType'][value='" + scheduleType + "']").prop("checked", true);

    if (hour && minute) {
        var time = ("0" + hour).slice(-2) + ":" + ("0" + minute).slice(-2);
        $("#RunTime").val(time);
    }

    if (scheduleType === "Weekly" && weekDay) {
        $("#WeekDay").val(weekDay);
    }

    if (scheduleType === "Monthly" && monthDay) {
        $("#MonthDay").val(parseInt(monthDay));
    }

}

function initializeMonthDays() {

    var monthDay = $("#MonthDay");

    monthDay.empty();

    for (var i = 1; i <= 31; i++) {

        monthDay.append(
            $("<option>", {
                value: i,
                text: i
            })
        );
    }

}

function updateUI() {

    var scheduleType = $("input[name='ScheduleType']:checked").val();

    $("#weeklySection").hide();
    $("#monthlySection").hide();

    switch (scheduleType) {

        case "Weekly":
            $("#weeklySection").show();
            break;

        case "Monthly":
            $("#monthlySection").show();
            break;

        default:
            break;
    }

}

function generateCronExpression() {

    var scheduleType = $("input[name='ScheduleType']:checked").val();

    var time = $("#RunTime").val();

    if (!time)
        return;

    var timeParts = time.split(":");

    var hour = parseInt(timeParts[0]);
    var minute = parseInt(timeParts[1]);

    var cronExpression = "";

    switch (scheduleType) {

        case "Daily":

            // Every day
            cronExpression = "0 " + minute + " " + hour + " * * ?";
            break;

        case "Weekly":

            // Every selected weekday
            var weekDay = $("#WeekDay").val();

            cronExpression = "0 " + minute + " " + hour + " ? * " + weekDay;
            break;

        case "Monthly":

            // Selected day every month
            var monthDay = $("#MonthDay").val();

            cronExpression = "0 " + minute + " " + hour + " " + monthDay + " * ?";
            break;

        default:

            cronExpression = "";
            break;
    }

    $("#CronExpression").val(cronExpression);

    if ($("#CronExpressionDisplay").length) {
        $("#CronExpressionDisplay").val(cronExpression);
    }

}