var UserTransaction = function () {
    bindAjaxCallToList = function () {
        $("#dataListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })

        $("#dataListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#dataListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Transactions/User",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#dataListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    viewBookingDetail = function (bookingNumber, type) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/Transactions/UserBookingDetail",
            data: { BookingNumber: bookingNumber, Type: type },
            dataType: "html",
            success: function (data) {
                $("body").append(data)
                openModal("bookingDetailModel");
            }
        });
    }
    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
        AssignHotelAjaxOption("","HotelDetailsId")
        initializedatePicker("#dataListForm #StartDate");
        initializedatePicker("#dataListForm #EndDate");
    }
}
var initializedatePicker = function (id) {
    $(id).datepicker({
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
    });
}
