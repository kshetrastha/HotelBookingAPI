var userIndex = function () {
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
                url: "/SuperAdmin/User/Index",
                data: $(form).serialize(),
                dataType: "html",
                success: function (data) {
                    $("#dataListDiv").html(data);
                    feather.replace();
                }
            });
        });
    }
    assignHotels = function (userId) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/User/AssignHotel",
            data: { userId: userId },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("AddUpdateHotelModal");
                $("#assignHotelButton").on("click", function () {
                    if ($('#assignHotelForm').valid()) {
                        $('#assignHotelForm').trigger("submit");
                    }
                });
                AssignHotelAjaxOption("AddUpdateHotelModal", "assignHotelForm #HotelId")
                handleAssignHotel();
            }
        });
    }
    handleAssignHotel = function () {
        $("#assignHotelForm").on('submit', function (e) {
            e.preventDefault();
            var form = $("#assignHotelForm")[0];
            $("#AddUpdateHotelModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/User/AssignHotel",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    assignRoles = function (userId) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/User/UserRole",
            data: { userId: userId },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("AddUpdateRolesModal");
                $("#assignRoleButton").on("click", function () {
                    if ($('#assignRoleForm').valid()) {
                        $('#assignRoleForm').trigger("submit");
                    }
                });
                handleAssignRoles();
            }
        });
    }

    handleAssignRoles = function () {
        $("#assignRoleForm").on('submit', function (e) {
            e.preventDefault();
            var form = $("#assignRoleForm")[0];
            $("#AddUpdateRolesModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/User/UserRole",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }

    openCreateModel = function () {
        ajaxCall({
            url: '/SuperAdmin/User/Create',
            type: 'GET',
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("AddUserModal");
                $("#createUserButton").on("click", function () {
                    if ($('#addUserForm').valid()) {
                        $('#addUserForm').trigger("submit");
                    }
                });
                handleCreateSubmit();
            }
        });
    }
    handleCreateSubmit = function () {
        $("#addUserForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#addUserForm")[0];
            $("#AddUserModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/User/Create",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }

            });
        });
    }

    updateUser = function (id) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/User/GetDetail",
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("UpdateUserModal");
                $("#updateUserButton").on("click", function () {
                    if ($('#UpdateUserForm').valid()) {
                        $('#UpdateUserForm').trigger("submit");
                    }
                });
                handleUpdateSubmit();
            }
        });
    }
    handleUpdateSubmit = function () {
        $("#UpdateUserForm").on("submit", function (e) {
            e.preventDefault();
            var form = $("#UpdateUserForm")[0];
            $("#UpdateUserModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/User/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    po.refresh();
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }


    lockedUnLockedUser = function (id, isLocked) {
        const message = isLocked == "True" ? "You want to lock this user." : "You want to unlock this user.";
        showConfirmationMessage(message, null, function () { lockedUnLockedUserHandler(id, isLocked); });
    }

    lockedUnLockedUserHandler = function (id, isLocked) {
        ajaxCall({
            type: "POST",
            url: "/SuperAdmin/User/LockedUser",
            data: { Id: id, IsLocked: isLocked },
            dataType: "JSON",
            success: function (data) {
                po.refresh();
                showTopBarMessage(data.iconType, data.message);

            }
        });
    }

    // chnage Password

    changePassword = function (id) {
        ajaxCall({
            url: '/SuperAdmin/User/ChangePassword',
            type: 'GET',
            data: { Id: id },
            dataType: 'html',
            success: function (data) {
                $("body").append(data)
                openModal("changePasswordModal");
                $("#changePasswordButton").on("click", function () {
                    if ($('#changePasswordForm').valid()) {
                        $('#changePasswordForm').trigger("submit");
                    }
                });
                changePasswordConfirmation()
            }
        });
    }

    changePasswordConfirmation = function () {
        $("#changePasswordForm").on("submit", function (e) {
            e.preventDefault();
            var message = "You want to change this password.";
            showConfirmationMessage(message, null, function () { changePasswordHandler(); });
        });
    }
    changePasswordHandler = function () {
        var form = $("#changePasswordForm")[0];
        ajaxCall({
            type: "POST",
            url: "/SuperAdmin/User/ChangePassword",
            data: $(form).serialize(),
            dataType: "JSON",
            success: function (data) {
                $("#changePasswordModal").modal('toggle');
                po.refresh();
                showTopBarMessage(data.iconType, data.message);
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