var HotelCommission = function () {
    handleFormSubmit = function (settingType) {
        var form = $(`#HotelCommission_${settingType}`)[0]
        ajaxCall({
            type: "POST",
            url: "/SuperAdmin/HotelCommission/Create",
            data: $(form).serialize(),
            dataType: "json",
            success: function (data) {
                showTopBarMessage(data.iconType, data.message);
            }
        })
    }

    submitSearchForm = function () {
        var keyword = $('#Keyword').val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelCommission/Search",
            data: { Keyword: keyword },
            dataType: "html",
            success: function (data) {
                $('#dataListDiv').html(data);
            }
        })
    }

    this.init = function () {
        $('#btn-search').on('click', function () {
            submitSearchForm();
        });
    }
}