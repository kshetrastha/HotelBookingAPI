var HotelTransaction = function () {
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
                url: "/SuperAdmin/Transactions/Hotel",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#dataListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    updateTransactionStatus = function (bookingNumber, status) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/Transactions/UpdateStatus",
            data: {
                bookingNumber: bookingNumber,
                status: status,
                isUserStatus: false
            },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("updateTransactionStatusModal");
                handleUpdateTransaction();
            }
        });
    }
    handleUpdateTransaction = function () {
        $("#updateStatusButton").on("click", function (e) {
            e.preventDefault();
            var form = $("#updateStausForm")[0];
            $("#updateTransactionStatusModal").modal('toggle');
            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/Transactions/UpdateStatusHandle",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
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
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");

        initializedatePicker("#dataListForm #startDate");
        initializedatePicker("#dataListForm #endDate");
    }
}
var initializedatePicker = function (id) {
    $(id).datepicker({
        format: 'mm/dd/yyyy',
        orientation: 'bottom',
    });
}
