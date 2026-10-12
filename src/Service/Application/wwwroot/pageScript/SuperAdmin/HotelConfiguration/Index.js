const NEW_GUID = "00000000-0000-0000-0000-000000000000";
var HotelConfig = function () {

    hotelConfigurationHandler = function () {
        $("#HotelConfigurationForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#HotelConfigurationForm")[0];
            var configURL = "/SuperAdmin/HotelConfiguration/UpdateConfig";
            var configId = $("#HotelConfigurationForm #Id").val();
            if (configId == NEW_GUID)
                configURL = "/SuperAdmin/HotelConfiguration/CreateConfig";

            ajaxCall({
                type: "POST",
                url: configURL,
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();

                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#HotelConfigurationForm');
                        return
                    }
                    loadData();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    addNewHotelStories = function () {
        var totalCount = $('#HotelStoriesListTableBody tr').length;
        var data = $(".dataToBeCopied tbody").html();
        //data = '<tr>' + data.replace("replaceNumber", totalCount) + "</tr>";
        data = data.replace(/replaceNumber/g, totalCount);
        $("#HotelStoriesListTableBody").append(data);
    }
    addNewChildConfig = function () {
        var totalCount = $('#childConfigListTableBody tr').length;
        var data = $(".dataToBeCopiedChildConfig tbody").html();
        //data = '<tr>' + data.replace("replaceNumber", totalCount) + "</tr>";
        data = data.replace(/replaceNumber/g, totalCount);
        $("#childConfigListTableBody").append(data);
    }

    RemoveHotelStory = function (Id) {
        if (Id.type == 'button') {
            DeleteConfirmationFromView(function () {
                $(Id).parentsUntil()[1].remove();
            });
        } else
            showDeleteConfirmation({ Id: Id }, "/SuperAdmin/HotelConfiguration/DeleteConfig", "#configuration-tab", false)
    }
    RemoveChildConfig = function (Id) {
        if (Id.type == 'button') {
            DeleteConfirmationFromView(function () {
                $(Id).parentsUntil()[1].remove();
            });
        } else
            showDeleteConfirmation({ Id: Id }, "/SuperAdmin/HotelConfiguration/DeleteChildConfig", null, null, function () { loadData(); })
    }

    loadData = function () {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelConfiguration/GetConfiguration",
            data: { hotelId: hotelId },
            dataType: "html",
            success: function (response) {
                $("#hotelConfigurationContent").html(response);
                hotelConfigurationHandler();
            }
        });
    }

    this.init = function () {
        hotelConfigurationHandler();
        //loadData();
    }
}