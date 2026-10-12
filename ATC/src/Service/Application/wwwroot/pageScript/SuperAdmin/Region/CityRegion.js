var CityRegion = function () {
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
                url: "/SuperAdmin/Region/City",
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
            url: '/SuperAdmin/Region/EditCity',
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
                InitializeAddressScript("addUpdateModal", "addUpdateModal");
                handleCreateSubmit();
            }
        });
    }

    handleCreateSubmit = function () {
        reinitializeSelect2();
        $("#addUpdateFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#addUpdateFrom")[0];
            $("#addUpdateModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Region/SaveCity",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateCity = function (id, CityName, StateId, State, CountryId, Country) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/Region/EditCity",
            data: {
                Id: id,
                CityName: CityName,
                StateId: StateId,
                State: State,
                CountryId: CountryId,
                Country: Country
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

    var reinitializeSelect2 = function () {
        $('#addUpdateModal').on('hide.bs.modal', function (e) {
            InitializeAddressScript();
        })
    }

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        InitializeAddressScript();
        po.loadPage = function () {
            $("#dataListForm").trigger("submit");
        };
        po.init("#dataListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");

        //$("#dataListForm #CountryId").on("change", function () {
        //    po.search();
        //});
    }
}