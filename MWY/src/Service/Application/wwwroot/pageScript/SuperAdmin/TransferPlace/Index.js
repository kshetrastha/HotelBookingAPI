var TransferPlace = function () {
    var po = null;

    bindAjaxCallToList = function () {
        $("#dataListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        });

        $("#dataListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#dataListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/TransferPlace/Index",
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
            url: '/SuperAdmin/TransferPlace/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("addDataModel");
                $("#createDataButton").on("click", function () {
                    $('#createDataFrom').trigger("submit");
                });
                CityWithoutStateSelect2Initializer('addDataModel', 'addDataModel #CityId', '/Region/CityDropdown', 'Select City');
                handleCreateSubmit();
            }
        });
    }

    handleCreateSubmit = function () {
        $("#createDataFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createDataFrom")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/TransferPlace/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#addDataModel").modal('toggle');
                        po.refresh();
                    }
                    removeExistingValidationError();

                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#createDataFrom');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateTransferPlace = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/TransferPlace/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("updateDataModal");
                $("#updateDataButton").on("click", function () {
                    $('#updateDataFrom').trigger("submit");
                });
                CityWithoutStateSelect2Initializer('updateDataModal', 'updateDataModal #CityId', '/Region/CityDropdown', 'Select City');
                handleUpdateSubmit();
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateDataFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateDataFrom")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/TransferPlace/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#updateDataModal").modal('toggle');
                        po.refresh();
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#updateDataFrom');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    deleteConfirmation = function (id) {
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/TransferPlace/Delete', '#dataListForm');
    };

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function () {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}