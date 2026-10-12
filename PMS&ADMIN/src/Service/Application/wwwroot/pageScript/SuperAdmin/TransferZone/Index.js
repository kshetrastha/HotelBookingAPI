var TransferZone = function () {
    var po = null;
    var me = this;
    me.selectedPlaces = [];

    bindAjaxCallToList = function () {
        $("#dataListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        });

        $("#dataListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#dataListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/TransferZone/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#dataListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }

    openCreateModel = function () {
        me.selectedPlaces = [];
        ajaxCall({
            url: '/SuperAdmin/TransferZone/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("addDataModel");
                $("#createDataButton").on("click", function () {
                    $('#createDataFrom').trigger("submit");
                });
                CityWithoutStateSelect2Initializer('addDataModel', 'addDataModel #CityId', '/SuperAdmin/TransferPlace/CityDropdown', 'Select City');
                handleCreateSubmit();
                handleCityIdChange('#createDataFrom');
                searchPlaceInitialize('#createDataFrom');
            }
        });
    }

    searchPlaceInitialize = function (model) {
        $(`${model} #PlaceSearchField`).on('keyup', function () {
            var searchKey = $(this).val();
            var cityId = $(`${model} #CityId`).val();
            if (cityId)
                fetchPlaceListFromCity(model, cityId, searchKey);
        })
    }

    fetchPlaceListFromCity = function (model, cityId, searckKey) {
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/TransferZone/PlaceSelectList',
            data: { cityId: cityId, Keyword: searckKey },
            dataType: 'html',
            success: function (data) {
                $(`${model} #placeSearchDiv`).html(data);
                handleSelectedPlace(model);
                onChangePlaceCheckBox();
                handleCheckBoxCount();
            }
        });
    }


    handleCityIdChange = function (model) {
        $(`${model} #CityId`).on('change', function () {
            var cityId = $(this).val();
            var searchKey = $(`${model} #PlaceSearchField`).val();
            if (cityId)
                fetchPlaceListFromCity(model, cityId, searchKey);
            else
                $(`${model} #placeSearchDiv`).html('');

        });
    }

    handleSelectedPlace = function (model) {
        for (var i = 0; i < me.selectedPlaces.length; i++) {
            $(`${model} #placeSearchDiv #${me.selectedPlaces[i]}`).prop('checked', true);
        }
    }

    onChangePlaceCheckBox = function () {
        $('.placesCheckBoxData').on('change', function (e) {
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

        $('#checkAllPlace').on('change', function (e) {
            if ($(this).is(":checked")) {
                me.selectedPlaces = [];
                $('.placesCheckBoxData').each(function () {
                    $(this).prop('checked', true);
                    me.selectedPlaces.push($(this).val());
                });
            } else {
                $('.placesCheckBoxData').prop('checked', false);
                me.selectedPlaces = [];
            }
            handleCheckBoxCount();
        })
    }

    handleCheckBoxCount = function () {
        $('#selectedPlaceList').html(`Selected List (${me.selectedPlaces.length})`)
    }

    handleCreateSubmit = function () {
        $("#createDataFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createDataFrom")[0];
            var formData = new FormData(form);
            formData.delete("Places");
            me.selectedPlaces.forEach(id => formData.append("Places", id));
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/TransferZone/Create",
                data: formData,
                contentType: false, 
                processData: false, 
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#addDataModel").modal('toggle');
                        po.refresh();
                    }
                    removeExistingValidationError();

                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#createDataFrom');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateTransferZone = function (id) {
        me.selectedPlaces = [];
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/TransferZone/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("updateDataModal");
                $("#updateDataButton").on("click", function () {
                    $('#updateDataFrom').trigger("submit");
                });
                var cityId = $(`#updateDataModal #CityId`).val();
                me.selectedPlaces = $("#Places").val() ? $("#updateDataModal #Places").val().split(",") : [];
                CityWithoutStateSelect2Initializer('updateDataModal', 'updateDataModal #CityId', '/SuperAdmin/TransferPlace/CityDropdown', 'Select City');
                fetchPlaceListFromCity('#updateDataFrom', cityId);
                handleCityIdChange('#updateDataFrom');
                searchPlaceInitialize('#updateDataFrom');
                handleUpdateSubmit();
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateDataFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateDataFrom")[0];
            var formData = new FormData(form);
            formData.delete("Places");
            me.selectedPlaces.forEach(id => formData.append("Places", id));
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/TransferZone/Update",
                data: formData,
                contentType: false,
                processData: false,
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#updateDataModal").modal('toggle');
                        po.refresh();
                    }
                    removeExistingValidationError();
                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#updateDataFrom');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    //deleteConfirmation = function (id) {
    //    showDeleteConfirmation({ Id: id }, '/SuperAdmin/TransferZone/Delete', '#dataListForm');
    //};

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function () {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}