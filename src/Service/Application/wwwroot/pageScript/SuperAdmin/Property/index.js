var Property = function () {
    var po = null;
    bindAjaxCallToList = function () {
        $("#propertyListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })
        $("#propertyListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#propertyListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Property/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#propertyListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/Property/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-Property");
                $("#createPropertyButton").on("click", function () {
                    if ($('#createPropertyFrom').valid()) {
                        $('#createPropertyFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createPropertyFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createPropertyFrom")[0];
            $("#add-Property").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Property/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    updateProperty = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/Property/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-Property");
                $("#updatePropertyButton").on("click", function () {
                    if ($('#updatePropertyFrom').valid()) {
                        $('#updatePropertyFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#updatePropertyFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updatePropertyFrom")[0];
            $("#update-Property").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Property/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/Property/Delete', '#propertyListForm');
    };
    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#propertyListForm").trigger("submit");
        };
        po.init("#propertyListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}