var HotelDetails = function () {
    var po = null;
    updateHotelStatus = function (hotelId, status) {
        var stat = status == 'Publish';
        showConfirmationMessage(`You want to ${status} the hotel?.`, null, function () {
            ajaxCall({
                type : 'POST',
                data: { Id: hotelId, IsActive: stat },
                url: "/SuperAdmin/Hotel/UpdateStatus",
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(`${status} successful!`, function () {
                            po.refresh();
                        });
                    } else {
                        showErrorMessage(data.message);
                    }
                }
            });
        });
    }
    bindAjaxCallToList = function () {
        $("#dataListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })

        $("#dataListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#dataListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Hotel/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#dataListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}
var openCreateModel = function () {
    ajaxCall({
        url: '/SuperAdmin/Hotel/Create',
        type: 'GET',
        dataType: 'html',
        success: function (data) {
            $.fn.modal.Constructor.prototype.enforceFocus = function () { };
            $("body").append(data)
            openModalWithoutValidation("createDataModal");
            $('#PropertyId').select2({
                dropdownParent: $('#createDataModal'),
            });
            $("#createButton").on("click", function () {
                $('#createFrom').trigger("submit");
            });
            parentHotelAjaxOption("createDataModal");
            HotelSubChainAjaxOption("createDataModal");
            handleCreateSubmit();
        }
    });
}

var handleCreateSubmit = function () {
    $("#createFrom").on("submit", function (e) {
        e.preventDefault();
        var form = $("#createFrom")[0];
        ajaxCall({
            type: form.method,
            url: "/SuperAdmin/Hotel/Create",
            data: $(form).serialize(),
            dataType: "json",
            success: function (data) {
                // form posted successfully
                if (data.succeeded) {
                    $("#createDataModal").modal('toggle');
                    $('#dataListForm').trigger("submit");
                }
                removeExistingValidationError();
                //validation Error from fluent Validation 
                if (data.isSucceed != undefined && !data.isSucceed) {
                    showFluentValidationMessage(data.validationErrors, '#createFrom');
                    return
                }
                showTopBarMessage(data.iconType, data.message);
            }
        });
    });
}

var deleteHotelDetails = function (id) {
    showDeleteConfirmation({ Id: id }, '/SuperAdmin/Hotel/Delete', '#dataListForm');
};