var HotelRoomType = function () {
    var po = null;

    var bindAjaxCallToList = function () {
        //$("#hotelRoomTypeListForm").on("keydown", function (e) {
        //    if (e.key === 'Enter') {
        //        $("#PaginationSetting_PageNum").val(1);
        //    }
        //})

        $("#hotelRoomTypeListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#hotelRoomTypeListForm")[0];
            ajaxCall({
                type: form.method,
                url:  "/SuperAdmin/HotelRoomType/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#hotelRoomTypeListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }

    var openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/HotelRoomType/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModalWithoutValidation("add-HotelRoomType");
                $("#createHotelRoomTypeButton").on("click", function () {
                    if ($('#createHotelRoomTypeFrom').valid()) {
                        $('#createHotelRoomTypeFrom').trigger("submit");
                    }
                });
                handleCreateSubmit();
            }
        });
    }
    var handleCreateSubmit = function () {
        $("#createHotelRoomTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createHotelRoomTypeFrom")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelRoomType/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#add-HotelRoomType").modal('toggle');
                        //$('#hotelRoomTypeListForm').trigger("submit");
                        po.refresh()
                    }
                    removeExistingValidationError();
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, "#createHotelRoomTypeFrom");
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    var updateHotelRoomType = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelRoomType/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-hotelRoomType");
                $("#updateHotelRoomTypeButton").on("click", function () {
                    if ($('#updateHotelRoomTypeFrom').valid()) {
                        $('#updateHotelRoomTypeFrom').trigger("submit");
                    }
                });
                handleUpdateSubmit();
            }
        });
    }

    var handleUpdateSubmit = function () {
        $("#updateRoomTypeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateRoomTypeFrom")[0];
            $("#update-RoomType").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelRoomType/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    $('#hotelRoomTypeListForm').trigger("submit");
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    var deleteConfirmation = function (id) {
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/HotelRoomType/Delete', '#hotelRoomTypeListForm');
    };


    this.init = function () {
        bindAjaxCallToList();
        $('#hotelRoomTypeListContainer').on('click', '.btn-submit', function () {
            openCreateModel();
        });
        $('#hotelRoomTypeListContainer').on('click', '.update-btn', function () {
            var id = $(this).data('id');
            updateHotelRoomType(id);
        });
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#hotelRoomTypeListForm").trigger("submit");
        };
        po.init("#hotelRoomTypeListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}

