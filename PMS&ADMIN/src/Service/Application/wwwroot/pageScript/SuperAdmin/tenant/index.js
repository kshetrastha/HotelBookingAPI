// pagescript/superadmin/tenant/index.js
var tenantSetting = function () {
    var me = this;

    me.init = function () {
        bindToggleStatus();
    };

    bindToggleStatus = function () {
        // Delegate so it works after any partial re-render
        $(document).on('change', '.toggle-status', function () {
            var $checkbox = $(this);
            var id = $checkbox.data('id');
            var isActive = $checkbox.is(':checked');

            showConfirmationMessage('Are you sure you want to change status for this tenant?', false, function () {
                ajaxCall({
                    url: '/SuperAdmin/Tenant/ToggleStatus',
                    type: 'POST',
                    dataType: 'json',
                    data: {
                        Id: id,
                        IsActive: isActive
                    },
                    success: function (data) {
                        if (data.succeeded) {
                            showSuccessMessage(data.message, function () {
                                window.location.reload();
                            });
                        } else {
                            showErrorMessage(data.message);
                            // revert the checkbox visually since the change failed
                            $checkbox.prop('checked', !isActive);
                        }
                    },
                    error: function () {
                        showErrorMessage('Something went wrong.');
                        $checkbox.prop('checked', !isActive);
                    }
                });
            }, function () {
                // user cancelled confirmation -> revert checkbox
                $checkbox.prop('checked', !isActive);
            });
        });
    };
};