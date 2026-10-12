var SignUp = function () {
    var me = this;
    submitHandler = function () {
        $("#signInButton").on("click", function (e) {
            e.preventDefault();
            var form = $("#signUpForm")[0];
            if (!$(form).valid())
                return
            ajaxCall({
                type: form.method,
                url: form.action,
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        showSuccessMessage("Registration successful!", function () {
                            window.location.href = "/Account/Login"
                        });
                    } else {
                        showErrorMessage(data.message);
                    }
                }
            });
        })
    };
    this.init = function () {
        submitHandler();
    }
}