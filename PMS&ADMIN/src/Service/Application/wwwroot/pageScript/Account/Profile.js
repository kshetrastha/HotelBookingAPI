var Profile = function () {
    this.init = function () {

    }
}

var submitProfile = function () {
    if ($("#userProfileForm").valid()) {
        $('#userProfileForm').trigger("submit");
    }
    else {
        return false;
    }
}

var changePassword = function () {
    if ($("#changePasswordForm").valid()) {
        $('#changePasswordForm').trigger("submit");
    }
    else {
        return false;
    }
}
