var PackageItinerary = function () {

    singleSubmithandler = function () {
        initHtmlEditor('#updateSingleItineraryForm #Description');
        $('#updateSingleItineraryForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#updateSingleItineraryForm")[0];
            ajaxCall({
                type: form.method,
                url: '/SuperAdmin/StaticPackage/UpdateItinerary',
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message);
                        return;
                    }
                    showErrorMessage(data.message);
                }
            });
        });
    }

    fileSubmithandler = function () {
        $('#updateFileItineraryForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#updateFileItineraryForm");
            var file = $('#updateFileItineraryForm #File')[0].files[0];
            if (!file) {
                showErrorMessage("Please select a file to upload.");
                return;
            }

            var formData = new FormData(form.get(0));
            formData.append('file', file);
            ajaxCall({
                url: '/SuperAdmin/StaticPackage/UpdateItinerary',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message);
                        return;
                    }
                    showErrorMessage(data.message);
                },
            });
        });
    }

    dayToDaySubmithandler = function () {
        $("#updateDayByDayItineraryDataForm #StaticDetailId").val($('#StaticPackageId').val());
        initHtmlEditor('#updateDayByDayItineraryDataForm #Info');
        $('#updateDayByDayItineraryDataForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#updateDayByDayItineraryDataForm");
            var formData = new FormData(form.get(0));

            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/StaticPackage/DayByDayItineraryUpdate",
                processData: false,
                contentType: false,
                data: formData,
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message, function () {
                            fetchDayToDayList();
                        });
                        return;
                    }
                    showErrorMessage(data.message);
                }
            });
        });
    }
    fetchDayToDayList = function () {
        var stId = $('#StaticPackageId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/DayToDayItinerary',
            data: { Id: stId },
            dataType: "html",
            success: function (data) {
                $('#dayByDayItinerary').html(data);
                $("#updateCancellationDataForm #StaticDetailId").val(stId);
                dayToDaySubmithandler();
            }
        });
    }

    editDayByDaySingle = function (id) {
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/DayToDayItineraryDetail',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                var stId = $('#StaticPackageId').val();
                $('#createUpdateDayByDayModel').html(data);
                $("#updateCancellationDataForm #StaticDetailId").val(stId);
                dayToDaySubmithandler();
            }
        });
    }

    packageItineraryFetch = function () {
        var id = $('#StaticPackageId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/Itinerary',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $('#itinerarySection').html(data);
                singleSubmithandler();
                fileSubmithandler();
                dayToDaySubmithandler();
            }
        });
    }

    this.init = function () {
        packageItineraryFetch();
    }
}