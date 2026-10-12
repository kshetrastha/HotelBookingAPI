
var SurChargeType = function () {
    var po = null;
    bindAjaxCallToList = function () {
        $("#surChargeTypeListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })
        $("#surChargeTypeListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#surChargeTypeListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/SurChargeType/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#surChargeTypeListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/SurChargeType/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-SurChargeType");
                $("#createSurChargeTypeButton").on("click", function () {
                    if ($('#createSurChargeTypeFrom').valid()) {
                        $('#createSurChargeTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createSurChargeTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createSurChargeTypeFrom")[0];
            $("#add-SurChargeType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/SurChargeType/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    updateSurChargeType = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/SurChargeType/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-SurChargeType");
                $("#updateSurChargeTypeButton").on("click", function () {
                    if ($('#updateSurChargeTypeFrom').valid()) {
                        $('#updateSurChargeTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#updateSurChargeTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateSurChargeTypeFrom")[0];
            $("#update-SurChargeType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/SurChargeType/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/SurChargeType/Delete', '#surChargeTypeListForm');
    };
    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#surChargeTypeListForm").trigger("submit");
        };
        po.init("#surChargeTypeListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}