var TourAndGuide = function () {
    bindAjaxCallToList = function () {
        $("#dataListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#dataListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Tour/Index",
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
        location.href = `/SuperAdmin/Tour/Create`;
    };

    openViewModel = function (id) {
        ajaxCall({
            url: '/SuperAdmin/Tour/ViewContent?Id='+id,
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $.fn.modal.Constructor.prototype.enforceFocus = function () { };
                $("body").append(data)
                openModalWithoutValidation("viewContentModel");

                $('#viewContentModel').on('hidden.bs.modal', function () {
                    $('#modalCss').remove();
                });
            }
        });
    }
    openEditModel = function (id) {
        ajaxCall({
            url: '/SuperAdmin/Tour/Edit?Id='+id,
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $.fn.modal.Constructor.prototype.enforceFocus = function () { };
                $("body").append(data)
                openModalWithoutValidation("openUpdateModel");
                $("#updateTourBtn").on("click", function () {
                    $('#updateTourForm').trigger("submit");
                });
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
    }

}