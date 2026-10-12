var BoardBasis = function () {
    var po = null;

    bindAjaxCallToList = function () {
        $("#boardBasisListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })

        $("#boardBasisListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#boardBasisListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/BoardBasis/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#boardBasisListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }

    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/BoardBasis/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-BoardBasis");
                $("#createBoardBasisButton").on("click", function () {
                    if ($('#createBoardBasisFrom').valid()) {
                        $('#createBoardBasisFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }

    handleCreateSubmit = function () {
        $("#createBoardBasisFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createBoardBasisFrom")[0];
            $("#add-BoardBasis").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/BoardBasis/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateBoardBasis = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/BoardBasis/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-BoardBasis");
                $("#updateBoardBasisButton").on("click", function () {
                    if ($('#updateBoardBasisFrom').valid()) {
                        $('#updateBoardBasisFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateBoardBasisFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateBoardBasisFrom")[0];
            $("#update-BoardBasis").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/BoardBasis/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/BoardBasis/Delete', '#boardBasisListForm');
    };

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#boardBasisListForm").trigger("submit");
        };
        po.init("#boardBasisListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}