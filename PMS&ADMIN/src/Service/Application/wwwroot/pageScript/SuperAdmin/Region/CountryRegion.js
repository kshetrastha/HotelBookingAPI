var CountryRegion = function () {
    var po = null;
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
                url: "/SuperAdmin/Region/Country",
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
        ajaxCall({
            url: '/SuperAdmin/Region/EditCountry',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("addUpdateModal");
                $("#createButton").on("click", function () {
                    if ($('#addUpdateFrom').valid()) {
                        $('#addUpdateFrom').trigger("submit");
                    }
                });
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#addUpdateFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#addUpdateFrom")[0];
            $("#addUpdateModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Region/SaveCountry",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateCountry = function (id, Name, Alpha2Code, Alpha3Code, DialCode, Currency) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/Region/EditCountry",
            data: {
                Id: id,
                Name: Name,
                Alpha2Code: Alpha2Code,
                Alpha3Code: Alpha3Code,
                DialCode: DialCode,
                Currency: Currency
            },
            dataType: "html",
            success: function (data) {
                $("body").append(data)
                openModal("addUpdateModal");
                $("#createButton").on("click", function () {
                    if ($('#addUpdateFrom').valid()) {
                        $('#addUpdateFrom').trigger("submit");
                    }
                });
                handleCreateSubmit();
            }
        });
    }

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function () {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}