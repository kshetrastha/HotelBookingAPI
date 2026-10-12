var HotelRoom = function () {
    var tf1 = null;
    showRoomTypeList = function () {
        var hotelId = $("#HotelId").val();
        window.location.replace('/SuperAdmin/HotelRoom?hotelId=' + hotelId + '');
    }

    updateRoomNumber = function (id) {
        ajaxCall({
            url: '/SuperAdmin/HotelRoomType/RoomList',
            type: 'GET',
            data: { Id: id },
            dataType: 'html',
            success: function (data) {
                $('body').append(data);
                openModal("addUpdateRoomNumberModel");
                tf1 = new tableForm("#tblRoomNumber", "DataList", "AC");
                tf1.init();
                handleupdateRoomNumber();
            }
        });
    }

    handleupdateRoomNumber = function () {
        $("#createRoomNumber").on("click", function (e) {
            if (!tf1.isTemplateRowEmptyForInput()) {
                tf1.addTemplateRowToBody();
            }
            e.preventDefault();
            var form = $("#updateRoomNumberForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelRoomType/UpdateRoomNumber",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, "#updateRoomNumberForm");
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                    $('#addUpdateRoomNumberModel').modal('toggle');
                }
            });
        });
    }

    updateRoomAmenities = function (id) {
        ajaxCall({
            url: '/SuperAdmin/HotelRoomAmenities/GetList',
            type: 'GET',
            data: { hotelRoomTypeId: id },
            dataType: 'html',
            success: function (data) {
                $('body').append(data);
                openModal("updateAmenitiesModal");
                handleUpdateRoomAmenities();
            }
        });
    }
    handleUpdateRoomAmenities = function () {
        $("#saveRoomAmenities").on("click", function (e) {
            e.preventDefault();
            var form = $("#updateAmenitiesForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelRoomAmenities/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, "#updateAmenitiesForm");
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                    $('#updateAmenitiesModal').modal('toggle');
                }
            });
        });
    }
    updateRoomFacility = function (id) {
        ajaxCall({
            url: '/SuperAdmin/HotelRoomFacilities/GetList',
            type: 'GET',
            data: { hotelRoomTypeId: id },
            dataType: 'html',
            success: function (data) {
                $('body').append(data);
                openModal("updateFacilitiesModal");
                handleUpdateRoomFacility();
            }
        });
    }
    handleUpdateRoomFacility = function () {
        $("#saveRoomFacilities").on("click", function (e) {
            e.preventDefault();
            var form = $("#updateFacilitiesForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelRoomFacilities/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, "#updateFacilitiesForm");
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                    $('#updateFacilitiesModal').modal('toggle');
                }
            });
        });
    }

    openCreateModel = function () {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            url: '/SuperAdmin/HotelRoom/Create',
            type: 'GET',
            data: { hotelId: hotelId },
            dataType: 'html',
            success: function (data) {
                $("#hotelRoomTypeContent").html(data);
                handleCreateSubmit();
            }
        });
    }
    editRoomType = function (Id) {
        ajaxCall({
            url: '/SuperAdmin/HotelRoom/Edit',
            type: 'GET',
            data: { roomTypeId: Id },
            dataType: 'html',
            success: function (data) {
                $("#hotelRoomTypeContent").html(data);
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#createRoomTypeForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createRoomTypeForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelRoom/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, "#createRoomTypeForm");
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    getRoomDataInitial = function () {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            url: '/SuperAdmin/HotelRoomType/GetList',
            type: 'GET',
            data: { hotelId: hotelId },
            dataType: 'html',
            success: function (data) {
                $("#hotelRoomTypeContent").html(data);
                handleRoomTypeSubmit();
            }
        });
    }

    getRoomTypeData = function () {
        $("#roomType-tab").on("click", function (e) {
            getRoomDataInitial();
        })
    }

    handleRoomTypeSubmit = function () {
        $(".saveRoomTypeButton").on("click", function (e) {
            var roomTypeId = this.dataset.roomtypeid;
            e.preventDefault();
            var form = $("#hotelRoomTypeForm_" + roomTypeId)[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/HotelRoomType/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, "#hotelRoomTypeForm_" + roomTypeId);
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    this.init = function () {
        getRoomDataInitial();
        getRoomTypeData();
    }
}

var hotelRoomBeddingModal = function (id) {
    var hotelId = $("#HotelId").val();
    if ($('#BeddingCollapse_' + id + ' .accordion-body').find("div").length == 0) {
        ajaxCall({
            url: '/SuperAdmin/HotelBedding/GetList',
            type: 'GET',
            data: { hotelRoomTypeId: id, hotelId: hotelId },
            dataType: 'html',
            success: function (data) {
                $('#BeddingCollapse_' + id + ' .accordion-body').html(data);
            }
        });
    }
}

var hotelRoomAmenitiesModal = function (id) {
    if ($('#AmenitiesCollapse_' + id + ' .accordion-body').find("div").length == 0) {
        ajaxCall({
            url: '/SuperAdmin/HotelRoomAmenities/GetList',
            type: 'GET',
            data: { hotelRoomTypeId: id },
            dataType: 'html',
            success: function (data) {
                $('#AmenitiesCollapse_' + id + ' .accordion-body').html(data);
            }
        });
    }
}

var hotelRoomFacilitiesModal = function (id) {
    if ($('#FacilitiesCollapse_' + id + ' .accordion-body').find("div").length == 0) {
        ajaxCall({
            url: '/SuperAdmin/HotelRoomFacilities/GetList',
            type: 'GET',
            data: { hotelRoomTypeId: id },
            dataType: 'html',
            success: function (data) {
                $('#FacilitiesCollapse_' + id + ' .accordion-body').html(data);
            }
        });
    }
}

var Bedding_Provided_Change = function (id) {
    var isSelected = $(".Bedding_Provided_" + id).is(":checked");
    if (isSelected) {
        $(".IsShared_" + id).prop('disabled', false);
        $(".Occupancy_" + id).prop('disabled', false);
    } else {
        $(".IsShared_" + id).prop('disabled', true);
        $(".Occupancy_" + id).prop('disabled', true);
        $(".Occupancy_" + id).val('');
    }
};

var RoomType_Provided_Change = function (id) {
    var isSelected = $(".RoomType_Provided_" + id).is(":checked");
    if (isSelected) {
        $(".RoomNumber_" + id).prop('disabled', false);
        $(".AvailableRooms_" + id).prop('disabled', false);
        $(".Description_" + id).prop('disabled', false);
    } else {
        $(".RoomNumber_" + id).prop('disabled', true);
        $(".AvailableRooms_" + id).prop('disabled', true);
        $(".Description_" + id).prop('disabled', true);
    }
}

var IsProvidedChange = function (id) {
    var isSelected = $(".IsProvided_" + id).is(":checked");
    if (isSelected)
        $(".IsPaid_" + id).prop('disabled', false);
    else {
        $(".IsPaid_" + id).prop('disabled', true);
        IsPaidChange(id);
    }
};

var IsPaidChange = function (id) {
    var isSelected = $(".IsPaid_" + id).is(":checked");
    if (isSelected)
        $(".Price_" + id).prop('disabled', false);
    else
        $(".Price_" + id).prop('disabled', true);
};





