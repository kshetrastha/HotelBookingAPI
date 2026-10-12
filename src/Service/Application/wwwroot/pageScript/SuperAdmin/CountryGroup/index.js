var CountryGroup = function () {

    getCountryGroupData = function () {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            url: '/SuperAdmin/CountryGroup/GetList',
            type: 'GET',
            data: { hotelId: hotelId },
            dataType: 'html',
            success: function (data) {
                $("#countryGroupContent").html(data);
            }
        });
    }

    this.init = function () {
        //getCountryGroupData();
    }
}
var openCreateModel = function () {
    var hotelId = $("#HotelId").val();

    ajaxCall({
        url: '/SuperAdmin/CountryGroup/Create',
        type: 'GET',
        data: { hotelId: hotelId },
        dataType: 'html',
        success: function (data) {
            $("body").append(data)
            openModal("add-CountryGroup");
            initilizeSelect2();
            $("#createCountryGroupButton").on("click", function () {
                if ($('#createCountryGroupFrom').valid()) {
                    $('#createCountryGroupFrom').trigger("submit");
                }
            });
            handleCreateSubmit();
        }
    });
}
var handleCreateSubmit = function () {
    $("#createCountryGroupFrom").on("submit", function (e) {
        e.preventDefault();
        var form = $("#createCountryGroupFrom")[0];
        $("#add-CountryGroup").modal('toggle');
        ajaxCall({
            type: form.method,
            url: "/SuperAdmin/CountryGroup/Create",
            data: $(form).serialize(),
            dataType: "json",
            success: function (data) {
                getCountryGroupData()
                showTopBarMessage(data.iconType, data.message);
            }
        });
    });
}
var editCounteyGroupDetail = function (id) {
    var hotelId = $("#HotelId").val();
    ajaxCall({
        type: "GET",
        url: "/SuperAdmin/CountryGroup/GetDetail",
        data: { GroupNameId: id, hotelId: hotelId },
        dataType: "html",
        success: function (data) {
            $("body").append(data);
            openModal("update-CountryGroup");
            initilizeSelect2();
            $("#updateCountryGroupButton").on("click", function () {
                if ($('#updateCountryGroupFrom').valid()) {
                    $('#updateCountryGroupFrom').trigger("submit");
                }
            });
            handleUpdateSubmit();
        }
    });
}
var handleUpdateSubmit = function () {
    $("#updateCountryGroupFrom").on("submit", function (e) {
        e.preventDefault();
        var form = $("#updateCountryGroupFrom")[0];
        $("#update-CountryGroup").modal('toggle');
        ajaxCall({
            type: form.method,
            url: "/SuperAdmin/CountryGroup/Update",
            data: $(form).serialize(),
            dataType: "json",
            success: function (data) {
                getCountryGroupData();
                showTopBarMessage(data.iconType, data.message);
            }
        });
    });
}
var initilizeSelect2 = function () {
    $('#CountryId').select2({
        multiple: true, // Enable multiple selection
        placeholder: "Select Countries", // Placeholder text
    });

}
