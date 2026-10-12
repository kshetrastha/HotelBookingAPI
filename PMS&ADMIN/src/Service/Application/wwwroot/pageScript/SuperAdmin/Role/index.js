var role = function () {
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
                url: "/SuperAdmin/Role/Index",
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
            type: 'GET',
            url: "/SuperAdmin/Role/Create",
            dataType: "html",
            success: function (data) {
                $("body").append(data)
                openModalWithoutValidation("add-Role");
                $("#createRoleButton").on("click", function () {
                    if ($('#createRoleFrom').valid()) {
                        $('#createRoleFrom').trigger("submit");
                    }
                });
                handleCreateSubmit();
            }
        });
    }

    handleCreateSubmit = function () {
        $("#createRoleFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createRoleFrom")[0];
            $("#add-Role").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Role/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/Role/Delete', '#dataListForm');
    };

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}