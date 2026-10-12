var HotelContactPerson = function () {
    var po = null;

    contactPersonSubmitHandler = function () {
        $("#contactPersonForm").on("submit", function (e) {
            e.preventDefault();
            $("#PaginationSetting_PageSize").val(po.getSize());
            $("#PaginationSetting_PageNum").val(po.getNum());
            var form = $("#contactPersonForm")[0];
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/ContactPerson/GetList",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#contactPersonDataList").html(data);
                    feather.replace();
                }
            });
        })
    }

    openCreateModel = function () {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            url: "/SuperAdmin/ContactPerson/Create",
            type: 'GET',
            data: { hotelId: hotelId },
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModalWithoutValidation("add-Person");
                $("#createPersonButton").on("click", function () {
                    $('#createPersonFrom').trigger("submit");
                });
                handlePersonCreateSubmit();
            }
        });
    }

    handlePersonCreateSubmit = function () {
        $("#createPersonFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#createPersonFrom")[0];
            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/ContactPerson/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#add-Person").modal('toggle');
                        $('#contactPersonForm').trigger("submit");
                    }

                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#createPersonFrom');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    updateContactPerson = function (Id) {
        ajaxCall({
            url: "/SuperAdmin/ContactPerson/Update",
            type: 'GET',
            data: { ContactPersonId: Id },
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModalWithoutValidation("update-Person");
                $("#updatePersonButton").on("click", function () {
                    $('#updatePersonFrom').trigger("submit");
                });
                handlePersonUpdateSubmit();
            }
        });
    }

    handlePersonUpdateSubmit = function () {
        $("#updatePersonFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#updatePersonFrom")[0];
            ajaxCall({
                type: "POST",
                url: "/SuperAdmin/ContactPerson/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#update-Person").modal('toggle');
                        $('#contactPersonForm').trigger("submit");
                    }

                    removeExistingValidationError();

                    //validation Error from fluent Validation 
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#createPersonFrom');
                        return
                    }
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    deleteConfirmation = function (id) {
        showDeleteConfirmation({ Id: id }, '/SuperAdmin/ContactPerson/Delete', '#contactPersonForm');
    };

    this.init = function () {
        var hotelId = $("#HotelId").val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/ContactPerson/GetList",
            data: { hotelId: hotelId },
            dataType: "html",
            success: function (response) {
                $("#hotelContactContent").html(response);
                feather.replace();

                contactPersonSubmitHandler();

                po = new paginationObject();
                po.loadPage = function (pi) {
                    $("#contactPersonForm").trigger("submit");
                };
                po.init("#personListContainer", "#btn-search", "select[name='pageSize']", "", ".page-link", ".sorting", "", "");
            }
        });
    }
}