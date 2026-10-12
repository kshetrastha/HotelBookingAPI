// pagescript/superadmin/tenant/create.js
var TenantSetting = function () {
    var me = this;

    me.init = function () {
        tenantSubmitHandler();
    };

    tenantSubmitHandler = function () {
        $('#submitTenantButton').on('click', function () {
            var form = $('#tenantForm');
            var formData = form.serializeArray();

            ajaxCall({
                url: '/SuperAdmin/Tenant/Create',
                type: 'POST',
                data: formData,
                dataType: 'json',
                success: function (data) {
                    removeExistingValidationError();

                    if (data.succeeded) {
                        showTopBarMessage(data.iconType, data.message);
                        setTimeout(function () {
                            window.location.href = "/superadmin/Tenant";
                        }, 3000);
                        return;
                    }

                    // Fluent validation errors from the API
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#tenantForm');
                        return;
                    }

                    showTopBarMessage(data.iconType, data.message);
                },
                error: function () {
                    showErrorMessage('Something went wrong.');
                }
            });
        });
    };
};