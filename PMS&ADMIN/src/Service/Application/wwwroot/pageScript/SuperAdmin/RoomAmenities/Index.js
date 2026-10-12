var RoomAmenities = function () {
    var po = null;

    bindAjaxCallToList = function () {
        $("#roomAmenitiesListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })

        $("#roomAmenitiesListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#roomAmenitiesListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomAmenities/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#roomAmenitiesListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }

    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/RoomAmenities/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-RoomAmenities");
                $("#createRoomAmenitiesButton").on("click", function () {
                    if ($('#createRoomAmenitiesFrom').valid()) {
                        $('#createRoomAmenitiesFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createRoomAmenitiesFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createRoomAmenitiesFrom")[0];
            $("#add-RoomAmenities").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomAmenities/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateRoomAmenities = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/RoomAmenities/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-RoomAmenities");
                $("#updateRoomAmenitiesButton").on("click", function () {
                    if ($('#updateRoomAmenitiesFrom').valid()) {
                        $('#updateRoomAmenitiesFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#updateRoomAmenitiesFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateRoomAmenitiesFrom")[0];
            $("#update-RoomAmenities").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/RoomAmenities/Update",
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
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/RoomAmenities/Delete', '#roomAmenitiesListForm');
    };
    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#roomAmenitiesListForm").trigger("submit");
        };
        po.init("#roomAmenitiesListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}