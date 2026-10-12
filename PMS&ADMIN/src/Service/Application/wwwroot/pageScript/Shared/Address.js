var InitializeAddressScript = function (selector, model) {
    var countrySelector = selector != undefined ? `${selector} #CountryId` : "CountryId";
    var stateSelector = selector != undefined ? `${selector} #StateId` : "StateId";
    var citySelector = selector != undefined ? `${selector} #CityId` : "CityId";

    countrySelect2Initializer(model, countrySelector, "/Region/CountryDropdown", "Select Country");

    //Enabling or disabling based on country value and initalizing City and state
    enableDisableRegions();
    $(`#${countrySelector}`).on("change", function () {

        //Reset values when country is changed
        $(`#${stateSelector}`).val('').trigger('change');
        //Enabling or disabling based on country value and initalizing City and state
        enableDisableRegions(selector, model);
    });

    $(`#${stateSelector}`).on("change", function () {
        $(`#${citySelector}`).val('').trigger('change');
        enableDisableCities(selector);
    })
}

var enableDisableRegions = function (selector, model) {
    var countrySelector = selector != undefined ? `${selector} #CountryId` : "CountryId";
    var stateSelector = selector != undefined ? `${selector} #StateId` : "StateId";
    var selectedCountry = $(`#${countrySelector}`).val();
    if (selectedCountry > 0) {
        $(`#${stateSelector}`).prop("disabled", false);

        //initalizing state
        RegionSelect2Initializer(model, stateSelector, "/Region/StateDropdown", "Select State");
    } else {
        $(`#${stateSelector}`).prop("disabled", true);
    }
}

var enableDisableCities = function (selector, model) {
    var stateSelector = selector != undefined ? `${selector} #StateId` : "StateId";
    var citySelector = selector != undefined ? `${selector} #CityId` : "CityId";
    var selectedState = $(`#${stateSelector}`).val();
    if (selectedState > 0) {
        $(`#${citySelector}`).prop("disabled", false);

        //initalizing city
        CitySelect2Initializer(model, citySelector, "/Region/CityDropdown", "Select City");
    } else {
        $(`#${citySelector}`).prop("disabled", true);
    }
}


var countrySelect2Initializer = function (dataBodyId, dropdownId, Url, placeHolder) {
    $('#' + dropdownId).select2({
        placeholder: placeHolder,
        dropdownParent: dataBodyId ? $('#' + dataBodyId) : "",
        ajax: {
            url: Url,
            delay: 250,
            dataType: 'json',
            placeholder: placeHolder ? placeHolder : '-- Select --',
            data: function (params) {
                var query = {
                    Keyword: params.term,
                }
                return query
            },
            processResults: function (data) {
                if (data.length > 0) {
                    const newFirstElement = { id: 0, text: "Select Country" }
                    data = [newFirstElement].concat(data)
                }
                return {
                    results: data
                }
            }
        }
    });
}

var CitySelect2Initializer = function (dataBodyId, dropdownId, Url, placeHolder) {
    var stateSelector = dataBodyId != undefined ? `${dataBodyId} #StateId` : "StateId";
    $('#' + dropdownId).select2({
        placeholder: placeHolder,
        dropdownParent: dataBodyId ? $('#' + dataBodyId) : "",
        ajax: {
            url: Url,
            delay: 250,
            dataType: 'json',
            placeholder: placeHolder ? placeHolder : '-- Select --',
            data: function (params) {
                var stateId = $(`#${stateSelector}`).val();
                var query = {
                    StateId: stateId,
                    Keyword: params.term,
                }
                return query
            },
            processResults: function (data) {
                return {
                    results: data
                }
            }
        }
    });
}

var RegionSelect2Initializer = function (dataBodyId, dropdownId, Url, placeHolder) {
    var countrySelector = dataBodyId != undefined ? `${dataBodyId} #CountryId` : "CountryId";
    $('#' + dropdownId).select2({
        placeholder: placeHolder,
        dropdownParent: dataBodyId ? $('#' + dataBodyId) : "",
        ajax: {
            url: Url,
            delay: 250,
            dataType: 'json',
            placeholder: placeHolder ? placeHolder : '-- Select --',
            data: function (params) {
                var countryId = $(`#${countrySelector}`).val();
                var query = {
                    countryId: countryId,
                    Keyword: params.term,
                }
                return query
            },
            processResults: function (data) {
                return {
                    results: data
                }
            }
        }
    });
}


var CityWithoutStateSelect2Initializer = function (dataBodyId, dropdownId, Url, placeHolder) {
    $('#' + dropdownId).select2({
        placeholder: placeHolder,
        dropdownParent: dataBodyId ? $('#' + dataBodyId) : "",
        ajax: {
            url: Url,
            delay: 250,
            dataType: 'json',
            placeholder: placeHolder ? placeHolder : '-- Select --',
            data: function (params) {
                var query = {
                    Keyword: params.term,
                }
                return query
            },
            processResults: function (data) {
                return {
                    results: data
                }
            }
        }
    });
}