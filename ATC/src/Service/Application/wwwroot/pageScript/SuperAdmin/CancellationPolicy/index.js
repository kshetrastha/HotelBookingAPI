var Policy = function () {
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
                url: form.action,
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
            url: '/SuperAdmin/CancellationPolicy/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("createDataModal");
                $("#createButton").on("click", function () {
                    if ($('#createFrom').valid()) {
                        $('#createFrom').trigger("submit");
                    }
                });
                handleCreateSubmit();
                initHtmlEditor('#Description');
            }
        });
    }

    handleCreateSubmit = function () {
        $("#createFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createFrom")[0];
            $("#createDataModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: form.action,
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updatePolicy = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/CancellationPolicy/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("updateModel");
                $("#updateButton").on("click", function () {
                    if ($('#updateFrom').valid()) {
                        $('#updateFrom').trigger("submit");
                    }
                });
                handleUpdateSubmit();
                initHtmlEditor('#Description');
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateFrom")[0];
            $("#updateModel").modal('toggle');
            ajaxCall({
                type: form.method,
                url: form.action,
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/CancellationPolicy/Delete', '#dataListForm');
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