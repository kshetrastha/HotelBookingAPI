var MAX_UPLOAD_FILES = 5;
var MAX_IMAGE_SIZE = 10;
var MAX_PARALLEL_FILES = 5;
openModal = function (id) {
    $("#" + id).modal({ show: true, backdrop: 'static' })
        .on('hidden.bs.modal', function (e) {
            $("#" + id).remove();
        });
    $("#" + id).modal('show');
    $.validator.unobtrusive.parse($("#" + id));
}

openModalWithoutValidation = function (id) {
    $("#" + id).modal({ show: true, backdrop: 'static' })
        .on('hidden.bs.modal', function (e) {
            $("#" + id).remove();
        });
    $("#" + id).modal('show');
}

//use this only to remove data from URL
showDeleteConfirmation = function (data, url, formid, isFormSubmit = true, callBack) {
    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            ajaxCall({
                url: url,
                data: data,
                type: 'DELETE',
                dataType: 'json',
                success: function (res) {

                    showTopBarMessage(res.iconType, res.message);

                    if (callBack)
                        callBack();
                    else {
                        if (isFormSubmit)
                            $(formid).trigger("submit");
                        else
                            $(formid).trigger("click");
                    }
                }
            })
        }
    });
}

//use this only to remove some data from view which takes a callback function
DeleteConfirmationFromView = function (callBack) {
    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            callBack();
            showTopBarMessage("success", "Deleted!");
        }
    });
}

//is not configured yet, need to adjust css
//showTopBarMessage = function (iconType, message) {
//    Swal.fire({
//        position: "center",
//        icon: iconType,
//        title: message,
//        showConfirmButton: false,
//        timer: 1500
//    });
//}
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

var showTopBarMessage = function (iconType, message) {
    $.toast({
        heading: iconType,
        icon: iconType,
        text: message,
        position: 'top-right',
        stack: false,
        hideAfter: 2500,
    })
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
                showTopBarMessage("error", "Your session has been expired!");
                location.reload();
            } else {
                showTopBarMessage("error", "Error occoured!");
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

showPreLoader = function () {
    $('.preloader').show();
}

hidePreLoader = function () {
    $('.preloader').hide();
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


var loadDropzoneWithCropper = function (containerId, paramName, PostUrl) {
    Dropzone.autoDiscover = false;
    $("#" + containerId).dropzone({
        paramName: paramName, // The name that will be used to transfer the file
        url: PostUrl,
        maxFilesize: MAX_IMAGE_SIZE, // MB
        maxFiles: MAX_UPLOAD_FILES,
        parallelUploads: MAX_PARALLEL_FILES,
        dictDefaultMessage: 'Drop files here to upload. ' + MAX_PARALLEL_FILES + ' files max for each upload.' + ' PNG or JPG no bigger than 800px wide and tall.',
        autoProcessQueue: false,
        autoDiscover: true,
        addRemoveLinks: true,
        init: function () {
            var myDropzone = Dropzone.forElement("#" + containerId);
        },
    });
}

var dataURItoBlob = function (dataURI) {
    var byteString = atob(dataURI.split(',')[1]);
    var ab = new ArrayBuffer(byteString.length);
    var ia = new Uint8Array(ab);
    for (var i = 0; i < byteString.length; i++) {
        ia[i] = byteString.charCodeAt(i);
    }
    return new Blob([ab], { type: 'image/jpeg' });
}


function initHtmlEditor(selector, invalidEle) {
    tinymce.remove(selector);
    tinymce.init({
        selector: selector,
        invalid_elements: invalidEle,
        height: 300,
        browser_spellcheck: true,
        plugins: [
            "advlist autolink lists link image charmap print preview anchor",
            "searchreplace visualblocks code fullscreen",
            "insertdatetime media table paste"
        ],
        toolbar: "insertfile undo redo | styleselect | bold italic | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link image",
        setup: function (editor) {
            editor.on('focus', function () {
                $(document).trigger('focusin');
            });
            editor.on('change', function () {
                tinymce.triggerSave();
                editor.save();
                $('form').validate().element(editor.getElement());
            });
            editor.on('input', function () {
                tinymce.triggerSave();
                $('form').validate().element(editor.getElement());
            });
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

var showWarningMessage = function (message, callback) {
    Swal.fire({
        title: "Warning!",
        text: message,
        icon: "warning",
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

function initializeDateWithEndDate(startSelector, endSelector, options) {
    // Default settings for the datepicker
    var defaults = {
        format: 'mm/dd/yyyy',
        autoclose: true
    };

    // Merge any custom options with the defaults
    var settings = $.extend({}, defaults, options);

    // Initialize the start date picker
    $(startSelector).datepicker(settings)
        .on('changeDate', function (e) {
            // Set the minimum date for the end date picker based on the selected start date
            $(endSelector).datepicker('setStartDate', e.date);
        });

    // Initialize the end date picker
    $(endSelector).datepicker(settings)
        .on('changeDate', function (e) {
            // Set the maximum date for the start date picker based on the selected end date
            $(startSelector).datepicker('setEndDate', e.date);
        });
}