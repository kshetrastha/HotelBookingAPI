var Detail = function () {
    var me = this;
    me.CurrentId = null;

    beautyOfMalaysiyaInit = function () {
        ajaxCall({
            type: 'GET',
            dataType: 'html',
            url: `/PopularDestination/DestRecommendation`,
            data: { Id: me.CurrentId },
            success: function (data) {
                $('#beautyOfMalaysiaDiv').html(data);
                sectionSlider();
            }
        });
    }

    this.init = function () {
        beautyOfMalaysiyaInit();
    }
}