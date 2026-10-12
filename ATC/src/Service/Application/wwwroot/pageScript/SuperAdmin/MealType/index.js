var MealType = function () {
    var po = null;
    bindAjaxCallToList = function () {
        $("#mealTypeListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })
        $("#mealTypeListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#mealTypeListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/MealType/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#mealTypeListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/MealType/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-MealType");
                $("#createMealTypeButton").on("click", function () {
                    if ($('#createMealTypeFrom').valid()) {
                        $('#createMealTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createMealTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createMealTypeFrom")[0];
            $("#add-MealType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/MealType/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    updateMealType = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/MealType/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-MealType");
                $("#updateMealTypeButton").on("click", function () {
                    if ($('#updateMealTypeFrom').valid()) {
                        $('#updateMealTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#updateMealTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateMealTypeFrom")[0];
            $("#update-MealType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/MealType/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/MealType/Delete', '#mealTypeListForm');
    };
    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#mealTypeListForm").trigger("submit");
        };
        po.init("#mealTypeListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}