var UserBooking = function () {
    var po = null;
    bindAjaxCallToList = function () {
        $("#bookingListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#bookingListForm")[0];
            ajaxCall({
                type: form.method,
                url: form.action,
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#bookingListDiv").html(data);
                }
            });
        });
    }

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#bookingListForm").trigger("submit");
        };
        po.init("#bookedListConatiner", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
        InitSingleDatePicker("#StartDate");
        InitSingleDatePicker("#EndDate");
    }

}