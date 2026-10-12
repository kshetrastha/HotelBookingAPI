var RoomType = function () {
    var po = null;

    bindAjaxCallToList = function () {
        $("#roomTypeListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })

        $("#roomTypeListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#roomTypeListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomType/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#roomTypeListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/RoomType/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-RoomType");
                $("#createRoomTypeButton").on("click", function () {
                    if ($('#createRoomTypeFrom').valid()) {
                        $('#createRoomTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createRoomTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createRoomTypeFrom")[0];
            $("#add-RoomType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomType/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    updateRoomType = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/RoomType/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-RoomType");
                $("#updateRoomTypeButton").on("click", function () {
                    if ($('#updateRoomTypeFrom').valid()) {
                        $('#updateRoomTypeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#updateRoomTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateRoomTypeFrom")[0];
            $("#update-RoomType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomType/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/RoomType/Delete', '#roomTypeListForm');
    };

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#roomTypeListForm").trigger("submit");
        };
        po.init("#roomTypeListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}