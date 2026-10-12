var PackageHotel = function () {
    var me = this;
    me.selectedPlaces = [];
    bindHotelSubmit = function () {
        $("#hotelAddUpdateForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#hotelAddUpdateForm")[0];
            var formData = new FormData(form);
            formData.delete("HotelDetailIds");
            me.selectedPlaces.forEach(id => formData.append("HotelDetailIds", id));
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/StaticPackage/UpdateHotel",
                data: formData,
                contentType: false,
                processData: false,
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        populateHotelListView();
                    }
                    removeExistingValidationError();

                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#hotelAddUpdateForm');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    populateHotelListView = function () {
        var id = $('#StaticPackageId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/Hotel',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $('#hotelSection').html(data);
                me.selectedPlaces = $("#hotelAddUpdateForm #HotelDetailIds").val() ? $("#hotelAddUpdateForm #HotelDetailIds").val().split(",") : [];
                bindHotelSubmit();
                handleSelectedPlace();
                searchPlaceInitialize();
                onChangePlaceCheckBox();
            }
        });
    }

    searchPlaceInitialize = function () {
        $(`#hotelSearchField`).on('keyup', function () {
            var searchKey = $(this).val();
            var packageId = $("#hotelAddUpdateForm #PackageId").val();
            fetchHotelList(packageId, searchKey);
        })
    }

    fetchHotelList = function (packageId, searckKey) {
        $.ajax({
            type: 'GET',
            url: '/SuperAdmin/StaticPackage/HotelSelectList',
            data: { Id: packageId, Keyword: searckKey },
            dataType: 'html',
            success: function (data) {
                $(`#hotelSearchDiv`).html(data);
                handleSelectedPlace();
                onChangePlaceCheckBox();
                handleCheckBoxCount();
            }
        });
    }

    onChangePlaceCheckBox = function () {
        $('.hotelCheckBoxData').on('change', function (e) {
            var placeId = $(this).val();
            if ($(this).is(":checked")) {
                if (!me.selectedPlaces.includes(placeId)) {
                    me.selectedPlaces.push(placeId);
                }
            } else {
                me.selectedPlaces = me.selectedPlaces.filter(id => id !== placeId);
            }
            handleCheckBoxCount();
        });

        $('#checkAllHotel').on('change', function (e) {
            if ($(this).is(":checked")) {
                me.selectedPlaces = [];
                $('.hotelCheckBoxData').each(function () {
                    $(this).prop('checked', true);
                    me.selectedPlaces.push($(this).val());
                });
            } else {
                $('.hotelCheckBoxData').prop('checked', false);
                me.selectedPlaces = [];
            }
            handleCheckBoxCount();
        })
    }

    handleSelectedPlace = function () {
        for (var i = 0; i < me.selectedPlaces.length; i++) {
            $(`#hotelSearchDiv #${me.selectedPlaces[i]}`).prop('checked', true);
        }
    }

    handleCheckBoxCount = function () {
        $('#selectedHotelList').html(`Selected List (${me.selectedPlaces.length})`)
    }

    this.init = function () {
        populateHotelListView();
    }
}