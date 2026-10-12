var RoomAttribute = function () {
    var po = null;
    bindAjaxCallToList = function () {
        
        $("#roomAttributeListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })
        $("#roomAttributeListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#roomAttributeListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomAttribute/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#roomAttributeListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/RoomAttribute/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-RoomAttribute");
                $("#createRoomAttributeButton").on("click", function () {
                    if ($('#createRoomAttributeFrom').valid()) {
                        $('#createRoomAttributeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createRoomAttributeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createRoomAttributeFrom")[0];
            $("#add-RoomAttribute").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomAttribute/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    updateProperty = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/RoomAttribute/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {

                $("body").append(data);
                openModal("update-RoomAttribute");
                $("#updateRoomAttributeButton").on("click", function () {
                    if ($('#updateRoomAttributeFrom').valid()) {
                        $('#updateRoomAttributeFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#updateRoomAttributeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateRoomAttributeFrom")[0];
            $("#update-RoomAttribute").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomAttribute/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/RoomAttribute/Delete', '#roomAttributeListForm');
    };
    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#roomAttributeListForm").trigger("submit");
        };
        po.init("#roomAttributeListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}
