var roleUpdate = function () {
    resourceChange = function (checkbox) {
        $('[data-resource="' + checkbox.id + '"]').each(function (index, data) {
            if (!$(data).prop('disabled')) {
                $(data).prop('checked', checkbox.checked);
            }
        });
    }
    permissionSubmit = function () {
        $('#submitPermissionButton').on('click', function () {
            var permissionList = [];
            $('.permissionClassValues:checkbox:checked').each(function (index, data) {
                permissionList.push(data.id);
            });
            var roleId = $('#RoleId').val();
            ajaxCall({
                type: 'POST',
                url: "/SuperAdmin/Role/UpdatePermission",
                data: { RoleId: roleId, Permissions: permissionList },
                dataType: "json",
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                }
            })
        });
    }

    fetchPermissionChanges = function (roleId) {
        ajaxCall({
            type: 'GET',
            url: "/SuperAdmin/Role/Permission",
            data: { RoleId: roleId },
            dataType: "html",
            success: function (data) {
                $("#permissionContainer").html(data);
                fullPermissionCheckUncheck();

            }
        })
    }

    fullPermissionCheckUncheck = function () {
        $("#fullPermission").on('click', function () {
            $("#permissionForm .chk-col-light-blue").each(function () {
                if (!$(this).prop('disabled')) {
                    $(this).prop('checked', $("#fullPermission").prop('checked'));
                }
            });
        });
    }
    //checkFullAcess = function () {
    //    $(".permissionClassValues").on('click', function () {

    //    });
    //}
    roleDetailSubmit = function () {
        $('#updateRoleDetailForm').on('submit', function (e) {
            e.preventDefault();
            var form = $("#updateRoleDetailForm")[0];
            var roleId = $('#RoleId').val();
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/Role/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                    fetchPermissionChanges(roleId);
                }
            });
        });
    }

    this.init = function () {
        fullPermissionCheckUncheck();
        roleDetailSubmit();
        permissionSubmit();
    }
}