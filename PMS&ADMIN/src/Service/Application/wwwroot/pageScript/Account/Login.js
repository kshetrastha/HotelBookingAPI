var Login = function () {
    var formValidation = function () {
        $("#login-form").validate({
            rules: {
                UserName: {
                    required: true
                },
                Password: {
                    required: true
                }
            },
            messages: {
                UserName: {
                    required: "Please enter username"
                },
                Password: {
                    required: "Please enter password"
                }
            },
            errorElement: "span",
            errorClass: "text-danger field-validation-valid",
            errorPlacement: function (error, element) {
                error.insertAfter(element.parent("div"));
                error.after('<br>');
            }
        });
    }

    this.init = function () {
        formValidation();
        $("#loginSubmitButton").on("click", function () {
            if ($("#login-form").valid()) {
                $("#login-form").trigger("submit");
                //showloader();
            }
        })

    }
}