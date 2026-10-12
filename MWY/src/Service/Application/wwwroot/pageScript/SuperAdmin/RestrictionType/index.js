
var RestrictionType = function () {
    var po = null;
    bindAjaxCallToList = function () {
        $("#restrictionTypeListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })
        $("#restrictionTypeListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#restrictionTypeListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RestrictionType/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#restrictionTypeListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/RestrictionType/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-RestrictionType");
                $("#createRestrictionTypeButton").on("click", function () {
                    if ($('#createRestrictionTypeFrom').valid()) {
                        $('#createRestrictionTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createRestrictionTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createRestrictionTypeFrom")[0];
            $("#add-RestrictionType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RestrictionType/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    updateRestrictionType = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/RestrictionType/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-RestrictionType");
                $("#updateRestrictionTypeButton").on("click", function () {
                    if ($('#updateRestrictionTypeFrom').valid()) {
                        $('#updateRestrictionTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#updateRestrictionTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateRestrictionTypeFrom")[0];
            $("#update-RestrictionType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RestrictionType/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/RestrictionType/Delete', '#restrictionTypeListForm');
    };
    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#restrictionTypeListForm").trigger("submit");
        };
        po.init("#mealTypeListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}