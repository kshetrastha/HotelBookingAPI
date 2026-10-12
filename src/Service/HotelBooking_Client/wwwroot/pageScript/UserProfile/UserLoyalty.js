var UserLoyalty = function () {
    var po = null;
    bindAjaxCallToList = function () {
        $("#dataListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#dataListForm")[0];
            ajaxCall({
                type: form.method,
                url: form.action,
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#dataListDiv").html(data);
                }
            });
        });
    }

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListConatiner", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
        InitSingleDatePicker("#StartDate");
        InitSingleDatePicker("#EndDate");
    }

}