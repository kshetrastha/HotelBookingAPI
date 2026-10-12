var InitializeSubcategory = function () {
    $('#ProductSubCategoryId').select2({
        ajax: {
            url: "/SuperAdmin/SubCategory/Dropdown",
            delay: 250,
            dataType: 'json',
            data: function (params) {
                var id = $("#ProductCategoryId").val();
                var query = {
                    Id: id,
                    Keyword: params.term,
                }
                return query
            },
            processResults: function (data) {
                var processedData = data.map(item => ({
                    id: item.value,
                    text: item.text 
                }));

                return {
                    results: processedData
                }
            }
        }
    });
}

var InitializeZone = function (zoneId,cityId) {
    $(`#${zoneId}`).select2({
        ajax: {
            url: "/SuperAdmin/TransferZone/Dropdown",
            delay: 250,
            dataType: 'json',
            data: function (params) {
                var id = $(`#${cityId}`).val();
                if (!id) {
                    $(`[data-valmsg-for='${cityId}']`).text("Please select city first.");
                    return false; 
                }else
                    $(`[data-valmsg-for='${cityId}']`).text('');

                var query = {
                    Id: id,
                    Keyword: params.term,
                }
                return query
            },
            processResults: function (data) {
                var processedData = data.map(item => ({
                    id: item.value,
                    text: item.text 
                }));
                return {
                    results: processedData
                }
            }
        }
    });
}

var InitializeVehicleType = function () {
    $('#VehicleTypeIds').select2({
        ajax: {
            url: "/SuperAdmin/VehicleType/Dropdown",
            delay: 250,
            dataType: 'json',
            data: function (params) {
                var query = {
                    Keyword: params.term,
                }
                return query
            },
            processResults: function (data) {
                var processedData = data.map(item => ({
                    id: item.value,
                    text: item.text 
                }));
                return {
                    results: processedData
                }
            }
        }
    });
}

var initializedatePicker = function (id) {
    $(id).datepicker({
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
    });
}