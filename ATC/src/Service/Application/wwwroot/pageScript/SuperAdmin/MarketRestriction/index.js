var MarketRestriction = function () {

    this.init = function () {
        $('#marketRestrictionForm').on('submit', function (e) {
            e.preventDefault();
            var form = $('#marketRestrictionForm')[0];
            ajaxCall({
                type: form.method,
                url: form.action,
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                }
            })
        })
    }
}