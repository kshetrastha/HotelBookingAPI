var GuideAndTips = function () {
    var me = this;
    me.isBusy = false;

    submitSearchForm = function (pageNum, isAppend) {
        var searchKey = '';
        var searchParams = {
            searchKey: searchKey,
            PageNum: pageNum,
        }
        infiniteAjaxCall({
            method: "POST",
            dataType: "html",
            url: '/Tour/Index',
            data: searchParams,
            success: function (response) {
                $('#PaginationSetting_PageNum').val(pageNum);
                me.isBusy = false;
                if (isAppend)
                    $('#dataListRow').append(response);
                else
                    $('#dataListRow').html(response);

            }
        });
    }

    infiniteScrollInit = function () {
        $(window).scroll(function (e) {
            e.preventDefault();
            if ($(window).scrollTop() >= $(document).height() - $(window).height() - 600) {
                var totalDataCount = parseInt($('#PaginationSetting_TotalRows').val())
                var pageNum = parseInt($('#PaginationSetting_PageNum').val())
                var dataInView = pageNum * 9;
                if (totalDataCount > dataInView && !me.isBusy) {
                    me.isBusy = true;
                    submitSearchForm(pageNum + 1, true);
                }
                return;
            }
        });
    }

    this.init = function () {
        infiniteScrollInit();
    }
}