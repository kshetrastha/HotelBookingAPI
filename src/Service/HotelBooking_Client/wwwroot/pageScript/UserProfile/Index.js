var UserProfile = function () {
    handleProfileUpdate = function () {
        $('#saveProfileDetail').on('click', function () {
            var form = $("#userProfileForm")[0];
            if ($(form).valid()) {
                ajaxCall({
                    type: form.method,
                    url: form.action,
                    data: $(form).serialize(),
                    dataType: "json",
                    success: function (data) {
                        if (data.succeeded) {
                            showSuccessMessage(data.message, function () {
                                location.reload;
                            });
                        } else {
                            showErrorMessage(data.message);
                        }
                    }
                });
            }
        });
    }
    this.init = function () {
        handleProfileUpdate();
    }
}