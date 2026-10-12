
var VehicleType = function () {
    var po = null;
    var tf1 = null;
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
                url: "/SuperAdmin/VehicleType/Index",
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
            url: '/SuperAdmin/VehicleType/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("addDataModel");
                $("#createDataButton").on("click", function () {
                    if ($('#createDataFrom').valid()) {
                        $('#createDataFrom').trigger("submit");
                    }
                });
                initializeCategorySelect("addDataModel");
                tf1 = new tableForm("#tblPaxRange", "PaxRange", "AC");
                tf1.onRowAdded = function (r) {
                    r.find("input").attr("required", "required");
                }
                tf1.init();
                handleCreateSubmit();
            }
        });
    }

    handleCreateSubmit = function () {
        $("#createDataFrom").on("submit", function (e) {
            e.preventDefault();
            if (!tf1.isTemplateRowEmptyForInput()) {
                tf1.addTemplateRowToBody();
            }
            var form = $("#createDataFrom")[0];
            $("#addDataModel").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/VehicleType/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateVehicleType = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/VehicleType/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("updateDataModal");
                $("#updateDataButton").on("click", function () {
                    if ($('#updateDataFrom').valid()) {
                        $('#updateDataFrom').trigger("submit");
                    }
                });
                tf1 = new tableForm("#tblPaxRange", "PaxRange", "AC");
                tf1.onRowAdded = function (r) {
                    r.find("input").attr("required", "required");
                }
                tf1.init();
                initializeCategorySelect("updateDataModal");
                handleUpdateSubmit();
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateDataFrom").on("submit", function (e) {
            e.preventDefault();
            if (!tf1.isTemplateRowEmptyForInput()) {
                tf1.addTemplateRowToBody();
            }
            var form = $("#updateDataFrom")[0];
            $("#updateDataModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/VehicleType/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    deleteConfirmation = function (id) {
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/VehicleType/Delete', '#dataListForm');
    };

    initializeCategorySelect = function (id) {
        $('#ProductCategoryId').select2({
            dropdownParent: id ? $('#' + id) : "",
            ajax: {
                url: '/SuperAdmin/SubCategory/GetCategory',
                delay: 250,
                dataType: 'json',
                placeholder: 'Select category',
                data: function (params) {
                    var query = {
                        Keyword: params.term,
                    }
                    return query
                },
                processResults: function (data) {
                    var processedData = data.map(item => ({
                        id: item.value,
                        text: item.text
                    }))
                    return {
                        results: processedData
                    }
                }
            }
        });
    }

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function () {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }

}