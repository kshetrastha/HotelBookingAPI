var MAX_UPLOAD_FILES = 5;
var MAX_IMAGE_SIZE = 10;
var MAX_PARALLEL_FILES = 5;
openModal = function (id) {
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

                    //showTopBarMessage(res.iconType, res.message);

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
            showSuccessMessage("Deleted!");
        }
    });
}

showConfirmationMessage = function (message, isFormSubmit = true, callBack, cancelCallback) {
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
        else if (result.dismiss === Swal.DismissReason.cancel) {
            if (cancelCallback)
                cancelCallback();
        }
    });
}

infiniteAjaxCall = function (options) {
    var ajax = function (options) {
        options.beforeSend = function () {
            showInfPreLoader();
        }
        this.req = $.ajax(options);

        this.req.done(function (result) {
            hideInfPreLoader();
        })
        this.req.fail(function (XMLHttpRequest, textStatus, errorThrown) {
            hideInfPreLoader();
            if (XMLHttpRequest.status == 401) {
                showErrorMessage("Your session has been expired!", function () {
                    location.reload();
                });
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

showInfPreLoader = function () {
    $('#infiniteLoading').show();
}

hideInfPreLoader = function () {
    setTimeout(() => {
        $('#infiniteLoading').hide();
    }, 500)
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
                showErrorMessage("Your session has been expired!", function () {
                    location.reload();
                });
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

showPreLoader = function () {
    const preloader = document.querySelector('.js-preloader')
    if (!preloader) return
    preloader.classList.remove('-is-hidden')
}

hidePreLoader = function () {
    const preloader = document.querySelector('.js-preloader')
    if (!preloader) return
    setTimeout(() => {
        preloader.classList.add('-is-hidden')
    }, 300)
}

removeExistingValidationError = function () {
    $('.field-validation-error').empty();
    $('.input-validation-error').removeClass('input-validation-error');
}

showFluentValidationMessage = function (validationErrors) {
    $.each(validationErrors, function (e, property, message) {
        var container = $('span[data-valmsg-for="' + property.propertyName + '"]');
        container.addClass('field-validation-error');
        container.removeClass('field-validation-valid');
        container.append('<span>' + property.message + '</span>');

        // Highlight the input field with errors
        $('#' + property.propertyName).addClass('input-validation-error');
    });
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

var initHtmlEditor = function (selector, invalidEle) {
    var container = "body";
    if ($(selector).parents("div.modal").length > 0) {
        //   container = ".modal";
    }
    tinymce.remove(selector);
    tinymce.init({
        selector: selector,
        invalid_elements: invalidEle,
        theme: "modern",
        height: 200,
        browser_spellcheck: true,
        ui_container: container,
        plugins: [
            "advlist autolink link image lists charmap print preview hr anchor pagebreak",
            "searchreplace wordcount visualblocks visualchars code fullscreen insertdatetime media nonbreaking",
            "save table directionality emoticons template paste textcolor"
        ],
        toolbar: "insertfile undo redo | fontselect fontsizeselect forecolor backcolor bold italic styleselect | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | link image | print preview media fullpage | emoticons",
        init_instance_callback: function (editor) {

            editor.on('change', function (e) {

                $(selector).val(editor.getContent());
            });
        },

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

var InitSingleDatePicker = function (Id) {
    $(Id).daterangepicker({
        singleDatePicker: true,
        showDropdowns: true,
        autoApply: true,
    });
    $(Id).val('');
}

function debounce(fn, delay) {
    let timer;
    return function (...args) {
        clearTimeout(timer);
        timer = setTimeout(() => fn.apply(this, args), delay);
    };
}

var roomCountChange = (function () {
    // Store handlers in a WeakMap so you can detach them later
    const handlers = new WeakMap();

    return function () {
        const targets = document.querySelectorAll('.search-form-counters');
        if (!targets) return;

        targets.forEach(item => {
            const counters = item.querySelectorAll('.search-counter');

            counters.forEach(el => {
                const count = el.querySelector('.search-count');
                const buttonDown = el.querySelector('.search-down');
                const buttonUp = el.querySelector('.search-up');

                // If we already attached handlers, remove them
                if (handlers.has(buttonDown)) {
                    const { down, up } = handlers.get(buttonDown);
                    buttonDown.removeEventListener('click', down);
                    buttonUp.removeEventListener('click', up);
                }

                // Define new handlers
                const downHandler = () => {
                    if (count.innerHTML != 0) {
                        count.innerHTML = parseInt(count.innerHTML) - 1;
                        if (buttonDown.getAttribute('data-type')) {
                            item.querySelector(el.getAttribute('data-value-change')).innerHTML = parseInt(count.innerHTML);

                            const parent = document.getElementById("paxListDiv");
                            if (parent.lastElementChild) {
                                parent.removeChild(parent.lastElementChild);
                            }
                        }
                        updateCounters();
                    }
                };

                const upHandler = () => {
                    const dataCount = parseInt(count.innerHTML) + 1;
                    count.innerHTML = dataCount;
                    if (buttonDown.getAttribute('data-type')) {
                        $.ajax({
                            type: 'POST',
                            dataType: 'html',
                            url: `/Home/RoomPax`,
                            data: {
                                RoomNumber: dataCount,
                                Adult: 1,
                                Child: 0
                            },
                            success: function (data) {
                                $('#paxListDiv').append(data);
                                roomCountChange();
                                updateCounters();
                            }
                        });
                    } else {
                        updateCounters()
                    }
                };

                // Attach new handlers
                buttonDown.addEventListener('click', downHandler);
                buttonUp.addEventListener('click', upHandler);

                // Save them for next time
                handlers.set(buttonDown, { down: downHandler, up: upHandler });
            });
        });
    };
})();


var updateCounters = function () {
    var totalAdult = 0;

    $('#paxListDiv .adultCounter').each(function () {
        var val = parseInt($(this).html());
        if (!isNaN(val)) {
            totalAdult += val;
        }
    });

    $('.search-count-adult').html(totalAdult);

    var totalChild = 0;

    $('#paxListDiv .childCounter').each(function () {
        var val = parseInt($(this).html());
        if (!isNaN(val)) {
            totalChild += val;
        }
    });

    $('.search-count-child').html(totalChild);

    $('.search-count-room').html($('#paxListDiv .paxItem').length);
}

AddChildAge = function (roomIndex, childIndex) {
    $.ajax({
        type: 'POST',
        dataType: 'html',
        url: `/Home/ChildAge`,
        data: {
            RoomNumber: roomIndex, 
            ChildIndex: childIndex,
        },
        success: function (data) {
            $('#ChildAgeDiv-Room-' + roomIndex).append(data);
           
        }
    });
}  

$(document).on('click', '.changeChildCount', function () {
    var type = $(this).data("childtype");
    var room = $(this).data("room");
    var $counter = $(this).closest('.search-counter');
    var $childCounterEl = $counter.find('.childCounter');
    var childCount = parseInt($childCounterEl.text(), 10) || 0;

    if (type == 'add') {
        AddChildAge(room, childCount)
    }
    else if (type == 'remove') {
        childCount = childCount + 1;
        $('.CIContainer-R-' + room + '-C-' + childCount).remove()
    }
})