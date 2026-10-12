
var HotelRoomInventory = function () {
   
    addNewInventoryConfiguration = function () {
        $(".addNewInventoryConfiguration").on('click', function () {
            var totalCount = $('#hotelRoomInventoryConfiguration tr').length;
            var data = $(".configurationToBeCopied tbody").html();
            data = data.replace(/replaceNumber/g, totalCount);
            $("#hotelRoomInventoryConfiguration").append(data);
            $("#updateInventoryFrom #IsExtraBed").each(function () {
                hideShowBedding(this);
            });
        });
        
    }
    handleInventorySubmit = function () {
        $("#hotelInventoryForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#hotelInventoryForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Inventory/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();

                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelInventoryForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });

    }
    editHotelInventoryDetail = function (id) {
        ajaxCall({
            url: '/SuperAdmin/Inventory/GetDetail',
            type: 'GET',
            data: { id: id },
            dataType: 'html',
            success: function (data) {
                $("#hotelInventoryUpdateContainer").html(data);
                hideInventoryList();
                hotelInventoryDetailSubmitHandler();
                beddingHideShowHandler();
                addNewInventoryConfiguration();
            }
        });
    }

    hideShowBedding = function (element) {
        if ($(element).is(":checked")) {
            $(".ChildEB").prop('readonly', false);
            $(".AdultEB").prop('readonly', false);
        }

        else {
            $(".ChildEB").prop('readonly', true);
            $(".AdultEB").prop('readonly', true);
        }
    }
    var hotelInventoryDetailSubmitHandler = function () {
        $("#updateInventoryButton").on("click", function (e) {
            e.preventDefault();
            var form = $("#updateInventoryFrom")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Inventory/UpdateDetail",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();

                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors);
                        $.validator.unobtrusive.parse('#hotelInventoryForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                    //showInventoryList();
                }
            });
        });
    }
    var beddingHideShowHandler = function () {
        $("#updateInventoryFrom #IsExtraBed").on("click", function () {
            hideShowBedding(this);
        });
    }
    var hideInventoryList = function () {
        $("#hotelInventoryUpdateContainer").show()
        $("#hotelInventoryListContainer").hide()
    }
    RemoveHotelConfiguration = function (Id, data) {
        function removeFromView() {
            $(Id).remove();
        }

        if (Id.type == 'button') {
            DeleteConfirmationFromView(function () {
                $(Id).parentsUntil()[1].remove();
            });
        } else
            showDeleteConfirmation({ Id: data }, "/SuperAdmin/Inventory/DeleteInventoryConfig", null, null, removeFromView)
    }
    RemoveInventoryInclusions = function (Id, data) {
        function removeFromView() {
            $(Id).remove();
        }

        if (Id.type == 'button') {
            DeleteConfirmationFromView(function () {
                $(Id).parentsUntil()[1].remove();
            });
        } else
            showDeleteConfirmation({ Id: data }, "/SuperAdmin/Inventory/DeleteInventoryInclusion", null, null, removeFromView)
    }
    addNewInclusions = function () {
        var totalCount = $('#hotelRoomInventoryInclusions tr').length;
        var data = $(".inclusionsToBeCopied tbody").html();
        data = data.replace(/replaceNumber/g, totalCount);
        $("#hotelRoomInventoryInclusions").append(data);
    }
    inventoryAttributesModal = function (id) {
        ajaxCall({
            url: '/SuperAdmin/Inventory/GetAttributeDetails',
            type: 'GET',
            data: { id: id },
            dataType: 'html',
            success: function (data) {
                $("#hotelInventoryUpdateContainer").html(data);
                hideInventoryList();
                inventoryAttributesSubmitHandeler();

            }
        });
    }
    inventoryAttributesSubmitHandeler = function () {
        $("#updateHotelRoomAttributeFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateHotelRoomAttributeFrom")[0];
            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/Inventory/SaveHotelRoomAttribute",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    var hideInventoryList = function () {
        $("#hotelInventoryUpdateContainer").show()
        $("#hotelInventoryListContainer").hide()
    }

    showInventoryList = function () {
        var hotelId = $("#HotelId").val();
        window.location.replace('/SuperAdmin/Inventory?hotelId=' + hotelId + '');
    }
    this.init = function () {
        handleInventorySubmit();
    }
}