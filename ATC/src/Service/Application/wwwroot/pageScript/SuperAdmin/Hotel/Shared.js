const NEW_GUID = "00000000-0000-0000-0000-000000000000";

var parentHotelAjaxOption = function (id) {
    $('#HotelChainId').select2({
        dropdownParent: id ? $('#' + id) : "",
        ajax: {
            url: '/SuperAdmin/Hotel/HotelChainDropdown',
            delay: 250,
            dataType: 'json',
            placeholder: 'Select hotel chain',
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
                }))
                return {
                    results: processedData
                }
            }
        }
    });
}

var HotelSubChainAjaxOption = function (id) {
    $('#HotelSubChainId').select2({
        dropdownParent: id ? $('#' + id) : "",
        ajax: {
            url: '/SuperAdmin/Hotel/HotelSubChainDropdown',
            delay: 250,
            dataType: 'json',
            placeholder: 'Select hotel subchain',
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
                }))
                return {
                    results: processedData
                }
            }
        }
    });
}

var AssignHotelAjaxOption = function (id, selectId) {
    $('#' + selectId).select2({
        dropdownParent: id ? $('#' + id) : "",
        ajax: {
            url: '/SuperAdmin/Hotel/HotelDropdown',
            delay: 250,
            dataType: 'json',
            placeholder: 'Select hotels',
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

var AssignEBankAjaxOption = function (id, selectId) {
    $('#' + selectId).select2({
        dropdownParent: id ? $('#' + id) : "",
        ajax: {
            url: '/SuperAdmin/EBank/EBankDropdown',
            delay: 250,
            dataType: 'json',
            placeholder: 'Select EBank',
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