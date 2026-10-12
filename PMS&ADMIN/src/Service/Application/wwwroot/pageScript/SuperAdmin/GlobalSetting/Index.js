var GlobalSetting = function (){
    handleFormSubmit = function (settingType) {
        var form = $(`#globalSetting_${settingType}`)[0]
        ajaxCall({
            type: "POST",
            url: "/SuperAdmin/GlobalSetting/Create",
            data: $(form).serialize(),
            dataType: "json",
            success: function (data) {
                showTopBarMessage(data.iconType, data.message);
            }
        })
    }

    this.init = function () {

    }
}