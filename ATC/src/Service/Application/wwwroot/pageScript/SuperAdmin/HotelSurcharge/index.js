var calendar;
var startDate;
var endDate;
var selectedSurchargeNames = [];
var areAllSame = true;
var formData;
var SurCharge = function () {
    var me = this;
    this.ratePlanId = null;
    var po = null;


    this.init = function () {
        hotelSurCharge(me.ratePlanId);
    };
    hotelSurCharge = function (id) {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/SurCharge/Create",
            data: { hotelId: hotelId, ratePlanId: id },
            dataType: "html",
            success: function (response) {
                $("#surChargeAddOrUpdateContainer").html(response);
                initializedatePicker("#hotelSurchargeForm #StartDate");
                initializedatePicker("#hotelSurchargeForm #EndDate");
                hotelSurchargeSubmitHandler(id);
                getSurchargeList(id);
                editSelected();
            }
        });
    }
    hotelSurchargeSubmitHandler = function (id) {
        $("#submitSurchargeButton").on("click", function () {
            formData = "";
            // Validate selected dates
            var selectedStartDate = $("#hotelSurchargeForm #StartDate").val();
            var selectedEndDate = $("#hotelSurchargeForm #EndDate").val();
            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }

            // Submit form via AJAX
            var form = $("#hotelSurchargeForm");
            fillDataOnHiddenFields("#hotelSurchargeForm", form);

            ajaxCall({
                url: '/SuperAdmin/SurCharge/Create',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        getSurchargeList(id);
                        hotelSurCharge(id);
                    }
                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelSurchargeForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                },
            });
        });
    }
    getSurchargeList = function (id) {
        showPreLoader();
        ajaxCall({
            url: '/SuperAdmin/SurCharge/GetList',
            type: 'GET',
            data: { RatePlanId: id },
            dataType: 'html',
            success: function (data) {
                $("#hotelSurChargeList").html(data);
            }
        });
    }
    editHotelSurchargeDetail = function (id) {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/SurCharge/GetDetail",
            data: { Id: id, hotelId: hotelId },
            dataType: "html",
            success: function (response) {
                $("#surChargeAddOrUpdateContainer").html(response);
                initializedatePicker("#hotelSurchargeUpdateForm #StartDate");
                initializedatePicker("#hotelSurchargeUpdateForm #EndDate");
                hotelSurchargeUpdateSubmitHandler(id);
            }
        });
    }
    hotelSurchargeUpdateSubmitHandler = function (id) {

        var ratePlanId = $("#hotelSurchargeUpdateForm #RatePlanId").val();

        $("#submitSurchargeUpdateButton").on("click", function () {
            formData = "";

            // Validate selected dates
            var selectedStartDate = $("#hotelSurchargeUpdateForm #StartDate").val();
            var selectedEndDate = $("#hotelSurchargeUpdateForm #EndDate").val();
            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }
            // Submit form via AJAX
            var form = $("#hotelSurchargeUpdateForm");
            fillDataOnHiddenFields("#hotelSurchargeUpdateForm", form);

            ajaxCall({
                url: '/SuperAdmin/SurCharge/Update',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        getSurchargeList(ratePlanId);
                        hotelSurCharge(ratePlanId)
                        removeExistingValidationError();
                    }
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelSurchargeUpdateForm');
                        return
                    }
                },
            });
        });
    }
    fillDataOnHiddenFields = function (formName, form) {
        // Retrieve selected days
        var selectedDays = $(formName + ' .daysEnumHelpers:checkbox:checked').map(function () {
            return this.value;
        }).get();

        $(formName + ' #SelectedDays').val(selectedDays.join(','));

        // Retrieve selected room Ids
        formData = form.serializeArray();
        $('.room-checkbox:checked').each(function (index, element) {
            var name = 'HotelRoomTypeIds';
            var value = $(element).attr('id').replace('popup_', '');
            formData.push({ name: name, value: value });
        });

    }
    deleteHotelSuechargeDetail = function (id) {
        var ratePlanId = $("#hotelSurchargeForm #RatePlanId").val();
        showDeleteConfirmation({ Id: id }, "/SuperAdmin/SurCharge/Delete", null, null, function () { getSurchargeList(ratePlanId); })  // parameterized callback function passing
    }
    editSelected = function () {
        var hotelId = $("#HotelId").val();
        $("#editSelectedSurcharge").on('click', function () {
            // check if the Surcharge are with same name or not.
            checkSurchargeName(this)

            if (!areAllSame) {
                return showTopBarMessage("error", "Please select surcharge of same name");
            }
            var selectedIds = $('input[name="selectedSurcharge"]:checked').map(function () {
                return $(this).data('id');
            }).get();

            ajaxCall({
                type: "GET",
                url: "/SuperAdmin/SurCharge/EditSelecetd",
                data: { hotelId: hotelId, selelctedIds: JSON.stringify(selectedIds) },
                dataType: "html",
                success: function (data) {
                    $("body").append(data);
                    openModal("update-surcharge");
                    initializedatePicker("#hotelsurchargeSelectedUpdateForm #StartDate");
                    initializedatePicker("#hotelsurchargeSelectedUpdateForm #EndDate");


                    $("#submitsurchargeSelectedUpdateButton").on("click", function () {
                        if ($('#hotelsurchargeSelectedUpdateForm').valid()) {
                            $('#hotelsurchargeSelectedUpdateForm').trigger("submit");
                        }
                    });
                    handleUpdateSubmit();
                }
            });
        });
    }
    checkSurchargeName = function (element) {
        selectedSurchargeNames = [];
        $('input[name="selectedSurcharge"]:checked').each(function () {
            // Find the closest <tr> parent
            var tr = $(this).closest('tr');
            // Find the <td> element containing the policy name (the second <td>)
            var surchargeName = tr.find('td:eq(1)').text();
            // Push the policy name into the array
            selectedSurchargeNames.push(surchargeName);
        });
        areAllSame = selectedSurchargeNames.every(function (name) {
            return name === selectedSurchargeNames[0];
        });
    }
    handleUpdateSubmit = function () {

        $("#hotelsurchargeSelectedUpdateForm, #surchargeType").on('change', function () {
            var selectedId = $("#surchargeType").val();
            $("#hotelsurchargeSelectedUpdateForm, #SurChargeTypeId").val(selectedId);
        });

        $("#hotelsurchargeSelectedUpdateForm").on("submit", function (e) {
            e.preventDefault();
            formData = "";
            var ratePlanId = $("#hotelsurchargeSelectedUpdateForm, #RatePlanId").val();
            var form = $("#hotelsurchargeSelectedUpdateForm");
            fillDataOnHiddenFields('#hotelsurchargeSelectedUpdateForm', form)

            $("#update-surcharge").modal('toggle');

            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/SurCharge/UpdateList",
                data: formData,
                dataType: "json",
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                    getSurchargeList(ratePlanId)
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
var showRatePlanList = function () {
    var hotelId = $("#HotelId").val();
    window.location.replace('/SuperAdmin/HotelRate?hotelId=' + hotelId + '');
}