
var initDatePicker = function (selector) {
    $(selector).datepicker({
        format: 'yyyy-mm-dd',
        autoclose: true,
    });
}

function startEndDatePickers(startPickerSelector, endPickerSelector, disablePastDates = false, dateFormat = 'yyyy-mm-dd') {
    var today = new Date();

    var datepickerOption = {
        format: dateFormat,
        autoclose: true,
    };

    if (disablePastDates) {
        datepickerOption.startDate = today;
    }
    $(startPickerSelector).datepicker(datepickerOption).on('changeDate', function (e) {
        var startDate = e.date;
        $(endPickerSelector).datepicker('setStartDate', startDate);
    });

    $(endPickerSelector).datepicker(datepickerOption).on('changeDate', function (e) {
        var endDate = e.date;
        $(startPickerSelector).datepicker('setEndDate', endDate);
    });
}

showPreLoader = function () {
    $('#preloader').show();
    $('#status').show();
}

hidePreLoader = function () {
    $('#preloader').hide();
    $('#status').hide();
}


ajaxCall = function (options) {
    var ajax = function (options) {
        options.beforeSend = function () {
            showPreLoader();
        }
        this.req = $.ajax(options);

        this.req.done(function (result) {
            hidePreLoader();
        })
        this.req.fail(function (XMLHttpRequest, textStatus, errorThrown) {
            hidePreLoader();
            if (XMLHttpRequest.status == 401) {
                showErrorMessage("Your session has been expired!");
                location.reload();
            } else {
                showErrorMessage("Error occoured!");
            }
        });
        this.success = success
        this.error = error
        return this
    }

    var success = function (callback) {
        this.req.done(function (result) {
            if (callback)
                callback(result)
        });
        this.error = error
        return this;
    }
    var error = function (callback) {
        this.req.fail(function (XMLHttpRequest, textStatus, errorThrown) {
            if (callback)
                callback(XMLHttpRequest, textStatus, errorThrown)
        });
        this.success = success
        return this
    }
    return new ajax(options);
}

showConfirmationMessage = function (message, isFormSubmit = true, callBack) {
    Swal.fire({
        title: "Are you sure?",
        text: message,
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes"
    }).then((result) => {
        if (result.isConfirmed) {
            if (callBack)
                callBack();
            else {
                if (isFormSubmit)
                    $(formid).trigger("submit");
                else
                    $(formid).trigger("click");
            }
        }
    });
}

var showSuccessMessage = function (message, callback) {
    Swal.fire({
        title: "Success",
        text: message,
        icon: "success",
        showCancelButton: false,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "OK"
    }).then((result) => {

        if (result.isConfirmed && callback) {
            callback();
        }
    });
}

var showErrorMessage = function (message, callback) {
    Swal.fire({
        title: "Error",
        text: message,
        icon: "error",
        showCancelButton: false,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "OK"
    }).then((result) => {

        if (result.isConfirmed && callback) {
            callback();
        }
    });
}


removeExistingValidationError = function () {
    $('.field-validation-error').empty();
    $('.input-validation-error').removeClass('input-validation-error');
}

showFluentValidationMessage = function (validationErrors, formName) {
    var validator = $(formName).validate()

    validationErrors.forEach(function (error) {
        validator.settings.messages[error.propertyName] = error.message;

        var input = $('[name="' + error.propertyName + '"]');
        var errorElement = input.siblings('span[data-valmsg-for="' + error.propertyName + '"]');
        if (errorElement.length == 0) errorElement = input.closest('td').find('span[data-valmsg-for="' + error.propertyName + '"]');
        if (errorElement.length > 0) {
            errorElement.html(error.message);
            errorElement.show();
        }
        // Mark the field as invalid
        input.addClass('input-validation-error');
    });
    $.validator.unobtrusive.parse(formName);
}
