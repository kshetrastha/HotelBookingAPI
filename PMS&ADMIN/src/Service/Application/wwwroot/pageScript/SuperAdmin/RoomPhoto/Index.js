
var RoomPhoto = function () {
    var po = null;
    bindAjaxCallToList = function () {
        $("#roomPhotoListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })
        $("#roomPhotoListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#roomPhotoListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomPhoto/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#roomPhotoListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/RoomPhoto/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-RoomPhoto");
                $("#createRoomPhotoButton").on("click", function () {
                    if ($('#createRoomPhotoFrom').valid()) {
                        $('#createRoomPhotoFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createRoomPhotoFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createRoomPhotoFrom")[0];
            $("#add-RoomPhoto").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomPhoto/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    updateRoomPhoto = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/RoomPhoto/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-RoomPhoto");
                $("#updateRoomPhotoButton").on("click", function () {
                    if ($('#updateRoomPhotoFrom').valid()) {
                        $('#updateRoomPhotoFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#updateRoomPhotoFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateRoomPhotoFrom")[0];
            $("#update-RoomPhoto").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomPhoto/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/RoomPhoto/Delete', '#roomPhotoListForm');
    };
    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#roomPhotoListForm").trigger("submit");
        };
        po.init("#roomPhotoListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}