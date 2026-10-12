var HotelPaymentConfig = function () {
    var po = null;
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
                url: "/SuperAdmin/HotelPaymentConfig/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#dataListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/HotelPaymentConfig/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("createDataModal");
                $("#createButton").on("click", function () {
                    $('#createFrom').trigger("submit");
                });
                AssignHotelAjaxOption("createDataModal", "createDataModal #HotelDetailsId")
                AssignEBankAjaxOption("createDataModal", "createDataModal #EBankCodeId")
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createFrom")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelPaymentConfig/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#createDataModal").modal('toggle');
                        po.refresh();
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

    updateEBank = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelPaymentConfig/Update",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("updateDataModal");
                $("#updateButton").on("click", function () {
                    $('#updateFrom').trigger("submit");
                });
                AssignHotelAjaxOption("updateDataModal", "createDataModal #HotelDetailsId");
                AssignEBankAjaxOption("updateDataModal", "createDataModal #EBankCodeId");
                handleUpdateSubmit();
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateFrom")[0];
            $("#updateDataModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelPaymentConfig/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#createDataModal").modal('toggle');
                        po.refresh();
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#updateFrom');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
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
