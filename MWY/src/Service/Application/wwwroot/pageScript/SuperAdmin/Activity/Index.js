
var Activity = function () {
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
                url: "/SuperAdmin/Activities/Index",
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
            url: '/SuperAdmin/Activities/Create',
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
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }

    handleCreateSubmit = function () {
        $("#createDataFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createDataFrom")[0];
            $("#addDataModel").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Activities/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateActivity = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/Activities/GetDetail",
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
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateDataFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateDataFrom")[0];
            $("#updateDataModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Activities/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/Activities/Delete', '#dataListForm');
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