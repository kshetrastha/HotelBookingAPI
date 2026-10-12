const NEW_GUID = "00000000-0000-0000-0000-000000000000";

var CouponCreate = function () {
    var me = this;
    me.selectedHotel = [];

    initListing = function () {
        initializeDateWithEndDate('#StartDate', '#EndDate');
        serviceListDivShowHide();
        handleSelectedHotel();
        hotelSearchHandler();
        onChangeHotelCheckBox();
    }
    handleSelectedHotel = function () {
        if (me.selectedHotel)
            for (var i = 0; i < me.selectedHotel.length; i++) {
                $(`#hotelSearchDiv #${me.selectedHotel[i]}`).prop('checked', true);
            }
    }
    serviceListDivShowHide = function () {

        $('#IsForAllPurhase').on('change', function (e) {
            if ($(this).is(":checked")) {
                $('#serviceListDiv').hide();
            } else {
                $('#serviceListDiv').show();
            }
        });
    }

    hotelSearchHandler = function () {
        $("#hotelSearchInput").on("keyup", function () {
            var searchText = $(this).val().toLowerCase();

            $(".hotel-item").each(function () {
                var label = $(this).find("label").text().toLowerCase();
                if (label.includes(searchText)) {
                    $(this).show();
                } else {
                    $(this).hide();
                }
            });

        });
    }

    handleCheckBoxCount = function () {
        $('#selectedHotelList').html(`Selected List (${me.selectedHotel.length})`)
    }

    onChangeHotelCheckBox = function () {
        $('.hotelCheckBoxData').on('change', function (e) {
            var placeId = $(this).val();
            if ($(this).is(":checked")) {
                if (!me.selectedHotel.includes(placeId)) {
                    me.selectedHotel.push(placeId);
                }
            } else {
                me.selectedHotel = me.selectedHotel.filter(id => id !== placeId);
            }
            handleCheckBoxCount();
        });

        $('#checkAllHotel').on('change', function (e) {
            if ($(this).is(":checked")) {
                me.selectedHotel = [];
                $('.hotelCheckBoxData').each(function () {
                    $(this).prop('checked', true);
                    me.selectedHotel.push($(this).val());
                });
            } else {
                $('.hotelCheckBoxData').prop('checked', false);
                me.selectedHotel = [];
            }
            handleCheckBoxCount();
        })
    }

    submitHandler = function () {
        $('#createDataForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#createDataForm")[0];
            var formData = new FormData(form);
            formData.delete("HotelIds");
            formData.append("IsForAllPurhase", $('#IsForAllPurhase').is(":checked"))
            if (!$('#IsForAllPurhase').is(":checked"))
                me.selectedHotel.forEach(id => formData.append("HotelIds", id));
            var url = $("#Id").val() == NEW_GUID ? "/SuperAdmin/Coupon/Create" : "/SuperAdmin/Coupon/Update";
            ajaxCall({
                type: "POST",
                url: url,
                data: formData,
                contentType: false,
                processData: false,
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage(data.message, function () {
                            location.href = `/SuperAdmin/Coupon`;
                        });
                        return;
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#createDataForm');
                        return
                    }
                    showErrorMessage(data.message);
                }
            });
        });
    }

    this.init = function () {
        initListing();
        submitHandler();
    }
}