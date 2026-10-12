var CreateUrl = "";
var Amenities = function () {
    var po = null;

    bindAjaxCallToList = function () {
        $("#amenitiesListForm").on("keydown", function (e) {
            if (e.key === 'Enter') {
                $("#PaginationSetting_PageNum").val(1);
            }
        })

        $("#amenitiesListForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#amenitiesListForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Amenities/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#amenitiesListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    openCreateModel = function () {
        ajaxCall({
            url: CreateUrl,
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("add-Amenities");
                $("#createAmenitiesButton").on("click", function () {
                    if ($('#createAmenitiesFrom').valid()) {
                        $('#createAmenitiesFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleCreateSubmit();
            }
        });
    }

    handleCreateSubmit = function () {
        $("#createAmenitiesFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createAmenitiesFrom")[0];
            $("#add-Amenities").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Amenities/CreateAmenities",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }


    updateAmenities = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/Amenities/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("update-Amenities");
                $("#updateAmenitiesButton").on("click", function () {
                    if ($('#updateAmenitiesFrom').valid()) {
                        $('#updateAmenitiesFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        });
    }

    handleUpdateSubmit = function () {
        $("#updateAmenitiesFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updateAmenitiesFrom")[0];
            $("#update-Amenities").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Amenities/UpdateAmenities",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    deleteConfirmation = function (id) {
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/Amenities/Delete', '#amenitiesListForm');
    };

    this.init = function () {
        bindAjaxCallToList();
        po = new paginationObject();
        po.loadPage = function (pi) {
            $("#amenitiesListForm").trigger("submit");
        };
        po.init("#amenitiesListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
    }
}
