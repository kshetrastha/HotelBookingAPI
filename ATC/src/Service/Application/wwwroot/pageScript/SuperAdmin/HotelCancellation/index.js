var calendar;
var startDate;
var endDate;
var selectedPolicyNames = [];
var areAllSame = true;
var formData;
var HotelCancellation = function () {
    var me = this;
    this.ratePlanId = null;
    var po = null;
    this.init = function () {
        hotelCancellation(me.ratePlanId);
    };
    hotelCancellation = function (id) {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelCancellation/Create",
            data: { hotelId: hotelId, ratePlanId: id },
            dataType: "html",
            success: function (response) {
                $("#cancellationAddOrUpdateContainer").html(response);
                initializedatePicker("#hotelCancellationForm #StartDate");
                initializedatePicker("#hotelCancellationForm #EndDate");
                hotelCancellationSubmitHandler(id);
                getCancellationList(id);
                editSelected();
            }
        });
    }
    getCancellationList = function (id) {
        showPreLoader();
        ajaxCall({
            url: '/SuperAdmin/HotelCancellation/GetCancellationList',
            type: 'GET',
            data: { RatePlanId: id },
            dataType: 'html',
            success: function (data) {
                $("#hotelCancellationList").html(data);
            }
        });
    }

    // handel Create Function 
    hotelCancellationSubmitHandler = function (ratePlanId) {
        let policyId = null
        $('.policy-radio').on('click', function () {
            const policyName = $(this).data('policy-name');
            policyId = $(this).attr('id');
            $('#policyNameInput').val(policyName);
            $('#CancellationPolicyId').val(policyId);
            clearValidationMessages();
        });
        $('.PenaltyType').on('change', function () {
            const penaltyType = $(this).val();
            disablefields(penaltyType, false, "hotelCancellationForm");
        });
        $("#submithotelCancellationButton").on("click", function () {
            if (policyId != null)
                checkCancellationPolicy(policyId, ratePlanId);
            else {
                createSubmitHandler(ratePlanId);
            }
        });
    }
    checkCancellationPolicy = function (policyId, ratePlanId) {
        ajaxCall({
            url: '/SuperAdmin/HotelCancellation/CheckCancelltionPolicy',
            type: 'POST',
            data: { PolicyId: policyId },
            dataType: 'json',
            success: function (data) {
                if (data.succeeded) {
                    showConfirmationMessage(data.message, null, function () { createSubmitHandler(ratePlanId); });
                } else {
                    createSubmitHandler(ratePlanId);
                }
            },
        });
    }
    createSubmitHandler = function (ratePlanId) {
        const policyName = $('.policy-radio:checked').data('policy-name') || "";
        const extraPolicyName = $("#ExtraPolicyName").val();
        const fullName = extraPolicyName ? `${policyName}-${extraPolicyName}` : policyName;
        $('#hotelCancellationForm #Name').val(fullName);

        const selectedDays = $('#hotelCancellationForm .daysEnumHelpers:checkbox:checked')
            .map(function () { return this.value; })
            .get()
            .join(",");
        $("#hotelCancellationForm #SelectedDays").val(selectedDays);

        const form = $("#hotelCancellationForm");
        let formData = form.serializeArray();

        $('.room-checkbox:checked').each(function () {
            formData.push({ name: 'HotelRoomTypeIds', value: this.id });
        });

        const selectedStartDate = $("#hotelCancellationForm #StartDate").val();
        const selectedEndDate = $("#hotelCancellationForm #EndDate").val();
        if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
            showTopBarMessage("error", "Start date is less than end date.");
            return;
        }

        ajaxCall({
            url: '/SuperAdmin/HotelCancellation/Create',
            type: 'POST',
            data: formData,
            dataType: 'json',
            success: function (data) {
                if (data.succeeded) {
                    showTopBarMessage(data.iconType, data.message);
                    getCancellationList(ratePlanId);
                    hotelCancellation(ratePlanId);
                }
                handleValidationErrors(data);
            },
        });
    }

    // handel update function 
    hotelCancellationUpdateSubmitHandler = function (id) {

        var ratePlanId = $("#hotelCancellationUpdateForm #RatePlanId").val();
        // disabled enable field as penality Type
        $('.PenaltyType').on('change', function () {
            var penaltyType = $(this).val();
            var clearField = true;
            disablefields(penaltyType, clearField, "hotelCancellationUpdateForm");
        });
        $("#submithotelCancellationUpdateButton").on("click", function () {
            // Validate selected dates
            var selectedStartDate = $("#hotelCancellationUpdateForm #StartDate").val();
            var selectedEndDate = $("#hotelCancellationUpdateForm #EndDate").val();
            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage("error", "Start date is less than end date.");
                return;
            }
            // Submit form via AJAX
            var form = $("#hotelCancellationUpdateForm")[0];
            ajaxCall({
                url: '/SuperAdmin/HotelCancellation/Update',
                type: 'POST',
                data: $(form).serialize(),
                dataType: 'json',
                success: function (data) {
                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        getCancellationList(ratePlanId);
                        hotelCancellation(ratePlanId)
                        removeExistingValidationError();
                    }
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelCancellationUpdateForm');
                        return
                    }
                },
            });
        });
    }
    editHotelCancellationDetail = function (id) {
        gethotelCancellationsFrom(id);
    }
    gethotelCancellationsFrom = function (id) {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelCancellation/EditCancellation",
            data: { Id: id, hotelId: hotelId },
            dataType: "html",
            success: function (response) {
                $("#cancellationAddOrUpdateContainer").html(response);
                initializedatePicker("#hotelCancellationForm #StartDate");
                initializedatePicker("#hotelCancellationForm #EndDate");
                hotelCancellationUpdateSubmitHandler(id);
                var penalityType = $("#hotelCancellationUpdateForm #PenaltyType").val();
                var clearField = false;
                disablefields(penalityType, clearField, "hotelCancellationUpdateForm");
            }
        });
    }

    // delete policy
    deleteHotelCancellationDetail = function (id) {
        var ratePlanId = $("#hotelCancellationForm #RatePlanId").val();
        showDeleteConfirmation({ Id: id }, "/SuperAdmin/HotelCancellation/Delete", null, null, function () { getCancellationList(ratePlanId); })  // parameterized callback function passing
    }

    //Update Selected Policy.
    editSelected = function () {
        var hotelId = $("#HotelId").val();
        $("#editSelectedItem").on('click', function () {
            // check if the policy are with same name or not.
            checkPolicyName(this)
            if (!areAllSame) {
                return showTopBarMessage("error", "Please select policy of same name");
            }
            var selectedPolicyIds = $('input[name="selectedCheckbox"]:checked').map(function () {
                return $(this).data('id');
            }).get();

            ajaxCall({
                type: "GET",
                url: "/SuperAdmin/HotelCancellation/EditSelected",
                data: { hotelId: hotelId, selelctedIds: JSON.stringify(selectedPolicyIds) },
                dataType: "html",
                success: function (data) {
                    $("body").append(data);
                    openModal("update-cancellation");
                    initializedatePicker("#hotelCancellationSelectedUpdateForm #StartDate");
                    initializedatePicker("#hotelCancellationSelectedUpdateForm #EndDate");
                    // for disable the fild according to selected value.
                    var penaltyType = $("#hotelCancellationSelectedUpdateForm #PenaltyType ").val();
                    disablefields(penaltyType, false, "hotelCancellationSelectedUpdateForm");

                    $("#submithotelCancellationSelectedUpdateButton").on("click", function () {
                        if ($('#hotelCancellationSelectedUpdateForm').valid()) {
                            $('#hotelCancellationSelectedUpdateForm').trigger("submit");
                        }
                    });
                    handleUpdateSubmit();
                }
            });
        });
    }
    handleUpdateSubmit = function () {
        $('.PenaltyType').on('change', function () {
            var penaltyType = $("#hotelCancellationSelectedUpdateForm #PenaltyType ").val();
            disablefields(penaltyType, true, "hotelCancellationSelectedUpdateForm");
        });
        $("#hotelCancellationSelectedUpdateForm").on("submit", function (e) {
            e.preventDefault();

            // Validate selected dates
            var selectedStartDate = $("#hotelCancellationSelectedUpdateForm #StartDate").val();
            var selectedEndDate = $("#hotelCancellationSelectedUpdateForm #EndDate").val();

            if (new Date(selectedStartDate) > new Date(selectedEndDate)) {
                showTopBarMessage('error', 'Start date cannot be greater than end date.');
                return;
            }

            var ratePlanId = $("#hotelCancellationSelectedUpdateForm, #RatePlanId").val();
            var form = $("#hotelCancellationSelectedUpdateForm");
            fillDataOnHiddenFields('#hotelCancellationSelectedUpdateForm', form)

            $("#update-cancellation").modal('toggle');

            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/HotelCancellation/UpdateList",
                data: formData,
                dataType: "json",
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                    getCancellationList(ratePlanId)
                }
            });
        });
    }

    // handel policy override function.
    overrideHotelCancellationDetail = function (id) {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelCancellation/OverrideCancellation",
            data: { Id: id, hotelId: hotelId },
            dataType: "html",
            success: function (response) {
                $("body").append(response);
                openModal("update-overridecancellation");

                initializedatePicker("#hotelCancellationOverrideForm #StartDate");
                initializedatePicker("#hotelCancellationOverrideForm #EndDate");

                // for disable the fild according to selected value.
                var penaltyType = $("#hotelCancellationOverrideForm #PenaltyType ").val();
                disablefields(penaltyType, false, "hotelCancellationOverrideForm");
                $("#submitOverrideCancellationUpdateButton").on("click", function () {
                    if ($('#hotelCancellationOverrideForm').valid()) {
                        $('#hotelCancellationOverrideForm').trigger("submit");
                    }
                });
                handleOverrideSubmit();

            }
        });
    }
    handleOverrideSubmit = function () {
        $('.PenaltyType').on('change', function () {
            var penaltyType = $("#hotelCancellationOverrideForm #PenaltyType ").val();
            disablefields(penaltyType, true, "hotelCancellationOverrideForm");
        });
        $("#hotelCancellationOverrideForm").on("submit", function (e) {
            e.preventDefault();
            showConfirmationMessage("You want to override the policy of this date?.",null, function () { UpdateOverrideData(); });
        });
    }
    UpdateOverrideData = function () {

        // Cache jQuery selectors
        var form = $("#hotelCancellationOverrideForm"),
            policyRadio = $('.policy-radio:checked'),
            startDateInput = form.find("#StartDate"),
            endDateInput = form.find("#EndDate"),
            policyNameInput = form.find("#PolicyName"),
            ratePlanIdInput = form.find("#RatePlanId");

        // Get extra policy name and concatenate with policy type
        var policyName = policyRadio.data('policy-name'),
            extraPolicyName = form.find("#ExtraPolicyName").val(),
            name = extraPolicyName ? policyName + "-" + extraPolicyName : policyName;
        policyNameInput.val(name);

        // Validate selected dates
        var selectedStartDate = new Date(startDateInput.val()),
            selectedEndDate = new Date(endDateInput.val());
        if (selectedStartDate > selectedEndDate) {
            showTopBarMessage('error', 'Start date cannot be greater than end date.');
            return;
        }
        fillDataOnHiddenFields('#hotelCancellationOverrideForm', form)

        // Construct form data
        var formData = form.serialize();

        // Submit AJAX request
        $.ajax({
            type: "POST",
            url: "/SuperAdmin/HotelCancellation/OverrideCancellation",
            data: formData,
            dataType: "json",
            success: function (data) {
                showTopBarMessage(data.iconType, data.message);
                getCancellationList(ratePlanIdInput.val());
                $("#update-overridecancellation").modal('toggle');
            },
            error: function (xhr, status, error) {
                showTopBarMessage('error', 'An error occurred while processing the request.');
            }
        });
    }

    // extra function.
    handleValidationErrors = function (data) {
        removeExistingValidationError();
        if (data.isSucceed !== undefined && !data.isSucceed) {
            showFluentValidationMessage(data.validationErrors, '#hotelCancellationForm');
        }
    }
    clearValidationMessages = function () {
        $('#cancellationValidatiomMessage').empty();
        $('#nameValidationMessage').empty();
    }
    disablefields = function (penaltyType, clearField, formName) {
        var NumberOfNightInput = $("#" + formName + " #NumberOfNight");
        var AmountInput = $("#" + formName + " #Amount");
        if (clearField) {
            NumberOfNightInput.val('');
            AmountInput.val('');
        }
        switch (penaltyType) {
            case "1":
                NumberOfNightInput.prop('disabled', true);
                AmountInput.prop('disabled', true);
                break;
            case "2":
                NumberOfNightInput.prop('disabled', false);
                AmountInput.prop('disabled', true);
                break;
            case "3":
                AmountInput.prop('disabled', false);
                NumberOfNightInput.prop('disabled', true);
                break;
            default:
                NumberOfNightInput.prop('disabled', false);
                AmountInput.prop('disabled', false);
                break;
        }
    }
    checkPolicyName = function (element) {
        selectedPolicyNames = [];
        $('input[name="selectedCheckbox"]:checked').each(function () {
            // Find the closest <tr> parent
            var tr = $(this).closest('tr');
            // Find the <td> element containing the policy name (the second <td>)
            var policyName = tr.find('td:eq(1)').text();
            // Push the policy name into the array
            selectedPolicyNames.push(policyName);
        });
        areAllSame = selectedPolicyNames.every(function (name) {
            return name === selectedPolicyNames[0];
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