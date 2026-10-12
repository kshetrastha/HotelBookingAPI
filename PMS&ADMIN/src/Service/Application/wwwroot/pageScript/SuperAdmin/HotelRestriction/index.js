var startDate;
var endDate;
var selectedRestrictionNames = [];
var areAllSame = true;
var formData;
var HotelRestriction = function () {
    var me = this;
    this.ratePlanId = null;
    var po = null;


    this.init = function () {
        hotelRestriction(me.ratePlanId);
    };
    hotelRestriction = function (id) {

        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelRestriction/Create",
            data: { hotelId: hotelId, ratePlanId: id },
            dataType: "html",
            success: function (response) {
                $("#restrictionListAddOrUpdateContainer").html(response);
                initializedatePicker("#hotelRestrictionForm #StartDate");
                initializedatePicker("#hotelRestrictionForm #EndDate");
                hotelRestrictionSubmitHandler(id);
                getRestrictionList(id);
                editSelected(id);
                ClearFields();
            }
        });
    }
    hotelRestrictionSubmitHandler = function (id) {
        $("#submithotelRestrictionButton").on("click", function () {
            formData = "";
            // Retrieve selected days
            var selectedDays = $('#hotelRestrictionForm .daysEnumHelpers:checkbox:checked').map(function () {
                return this.value;
            }).get();

            $("#hotelRestrictionForm #SelectedDays").val(selectedDays.join(","));

            // Retrieve selected room Ids
            var form = $("#hotelRestrictionForm");

            formData = form.serializeArray();
            $('.room-checkbox:checked').each(function (index, element) {
                var name = 'HotelRoomTypeIds';
                var value = $(element).attr('id');
                formData.push({ name: name, value: value });
            });

            // Validate selected dates
            var selectedStartDate = $("#hotelRestrictionForm #StartDate").val();
            var selectedEndDate = $("#hotelRestrictionForm #EndDate").val();
            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }

            // Submit form via AJAX
            ajaxCall({
                url: '/SuperAdmin/HotelRestriction/Create',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        getRestrictionList(id);
                        hotelRestriction(id);
                        removeExistingValidationError();
                    }

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelRestrictionForm');
                        return
                    }
                },
            });
        });
    }

    getRestrictionList = function (id) {
        ajaxCall({
            url: '/SuperAdmin/HotelRestriction/GetList',
            type: 'GET',
            data: { RatePlanId: id },
            dataType: 'html',
            success: function (data) {
                $("#hotelRestrictionList").html(data);
            }
        });
    }

    hotelRestrictionUpdateSubmitHandler = function (id) {
        var ratePlanId = $("#hotelRestrictionUpdateForm #RatePlanId").val();
        $("#submithotelRestritionUpdateButton").on("click", function () {
            // Validate selected dates
            var selectedStartDate = $("#hotelRestrictionUpdateForm #StartDate").val();
            var selectedEndDate = $("#hotelRestrictionUpdateForm #EndDate").val();
            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }
            // Submit form via AJAX
            var form = $("#hotelRestrictionUpdateForm")[0];
            ajaxCall({
                url: '/SuperAdmin/HotelRestriction/Update',
                type: 'POST',
                data: $(form).serialize(),
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        getRestrictionList(ratePlanId);
                        hotelRestriction(ratePlanId)
                        removeExistingValidationError();
                    }
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors);
                        $.validator.unobtrusive.parse('#hotelRestrictionUpdateForm');
                        return
                    }
                },
            });
        });
    }
    editHotelRestrictionDetail = function (id) {
        gethotelRestrictionFrom(id);
    }
    gethotelRestrictionFrom = function (id) {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelRestriction/EditRestriction",
            data: { Id: id, hotelId: hotelId },
            dataType: "html",
            success: function (response) {
                $("#restrictionListAddOrUpdateContainer").html(response);
                initializedatePicker("#hotelRestrictionUpdateForm #StartDate");
                initializedatePicker("#hotelRestrictionUpdateForm #EndDate");
                hotelRestrictionUpdateSubmitHandler(id);
            }
        });
    }
    deleteHotelRestrictionDetail = function (id) {
        var ratePlanId = $("#hotelRestrictionForm #RatePlanId").val();
        showDeleteConfirmation({ Id: id }, "/SuperAdmin/HotelRestriction/Delete", null, null, function () { getRestrictionList(ratePlanId); })  // parameterized callback function passing
    }
    editSelected = function () {
        var hotelId = $("#HotelId").val();
        $("#editSelectedItem").on('click', function () {
            // check if the policy are with same name or not.
            checkRestrictionName(this)
            if (!areAllSame) {
                return showTopBarMessage("error", "Please select restriction of same name");
            }
            var selectedRestrictionIds = $('input[name="selectedCheckbox"]:checked').map(function () {
                return $(this).data('id');
            }).get();

            ajaxCall({
                type: "GET",
                url: "/SuperAdmin/HotelRestriction/EditSelected",
                data: { hotelId: hotelId, selelctedIds: JSON.stringify(selectedRestrictionIds) },
                dataType: "html",
                success: function (data) {
                    $("body").append(data);
                    openModal("update-restriction");
                    initializedatePicker("#hotelRestrictionSelectedUpdateForm #StartDate");
                    initializedatePicker("#hotelRestrictionSelectedUpdateForm #EndDate");
                    $("#submithotelRestrictionSelectedUpdateButton").on("click", function () {
                        if ($('#hotelRestrictionSelectedUpdateForm').valid()) {
                            $('#hotelRestrictionSelectedUpdateForm').trigger("submit");
                        }
                    });
                    handleUpdateSubmit();
                }
            });
        });
    }
    handleUpdateSubmit = function () {
        $("#hotelRestrictionSelectedUpdateForm").on("submit", function (e) {
            e.preventDefault();

            // Validate selected dates
            var selectedStartDate = $("#hotelRestrictionSelectedUpdateForm #StartDate").val();
            var selectedEndDate = $("#hotelRestrictionSelectedUpdateForm #EndDate").val();

            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage('error', 'Start date cannot be greater than end date.');
                return;
            }

            var ratePlanId = $("#hotelRestrictionSelectedUpdateForm, #RatePlanId").val();
            var form = $("#hotelRestrictionSelectedUpdateForm");
            fillDataOnHiddenFields('#hotelRestrictionSelectedUpdateForm', form)


            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/HotelRestriction/UpdateList",
                data: formData,
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        getRestrictionList(ratePlanId);
                        removeExistingValidationError();
                        $("#update-restriction").modal('toggle');
                    }
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelRestrictionSelectedUpdateForm');
                        return
                    }
                  
                }
            });
        });
    }
    fillDataOnHiddenFields = function (formName, form) {
        formData = "";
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
    checkRestrictionName = function (element) {
        selectedRestrictionNames = [];
        $('input[name="selectedCheckbox"]:checked').each(function () {
            // Find the closest <tr> parent
            var tr = $(this).closest('tr');
            // Find the <td> element containing the restriction name (the second <td>)
            var restrictionName = tr.find('td:eq(1)').text();
            // Push the restriction name into the array
            selectedRestrictionNames.push(restrictionName);
        });
        areAllSame = selectedRestrictionNames.every(function (name) {
            return name === selectedRestrictionNames[0];
        });
    }
    ClearFields = function () {
        $("#clearRestrictionFields").on('click', function () {
            var ratePlanId = $("#hotelRestrictionForm #RatePlanId").val();
            hotelRestriction(ratePlanId)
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