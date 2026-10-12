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
                url: "/SuperAdmin/Region/TPCountry",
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
            url: '/SuperAdmin/Region/EnableCountry',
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
                $('#IsAllCountry').on('change', function () {
                    if ($(this).val() == 'True') {
                        $('#CountryDrpDwn').hide();
                    }
                    else {
                        $('#CountryDrpDwn').show();
                    }
                })
                countrySelect2Initializer('addUpdateModal', 'CountryIds', "/Region/CountryDropdown", "Select Country");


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
                url: "/SuperAdmin/Region/EnableCountryForTp",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateCountry = function (id) {
        ajaxCall({
            type: "POST",
            url: "/SuperAdmin/Region/EnableCountryForTp",
            data: {
                CountryIds: id,
                IsEnable: false
            },
            dataType: "json",
            success: function (data) {
                po.refresh();
                showTopBarMessage(data.iconType, data.message);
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