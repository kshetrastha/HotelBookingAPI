var ContactType = function () {
    var po = null;
    bindAjaxCallToList = function () {
        $("#contactTypeListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })
        $("#contactTypeListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#contactTypeListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/ContactType/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#contactTypeListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }

    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/ContactType/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-ContactType");
                $("#createContactTypeButton").on("click", function () {
                    if ($('#createContactTypeFrom').valid()) {
                        $('#createContactTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }

    handleCreateSubmit = function () {
        $("#createContactTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createContactTypeFrom")[0];
            $("#add-ContactType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/ContactType/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateContactType = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/ContactType/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-ContactType");
                $("#updateContactTypeButton").on("click", function () {
                    if ($('#updateContactTypeFrom').valid()) {
                        $('#updateContactTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateContactTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateContactTypeFrom")[0];
            $("#update-ContactType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/ContactType/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/ContactType/Delete', '#contactTypeListForm');
    };

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#contactTypeListForm").trigger("submit");
        };
        po.init("#contactTypeListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}