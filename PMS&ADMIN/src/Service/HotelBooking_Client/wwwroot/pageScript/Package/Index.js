var SearchPackage = function () {
    var me = this;
    me.start = '';
    me.isBusy = false;

    searchSubmitHandler = function () {
        $("#dataListForm").on('submit', function (e) {
            e.preventDefault();
            submitSearchForm(1, false);
        });
    }

    detailHandler = function (Id) {
        var searchKey = $('#Keyword').val();
        var checkInDate = $('#CheckInDate').val();
        var adult = $('#AdultCount').html();
        var child = $('#ChildCount').html();
        var room = $('#RoomCount').html();
        window.location.href = `/Package/Detail?Id=${Id}&CheckInDate=${checkInDate}&adult=${adult}&child=${child}&room=${room}`;
    }

    submitSearchForm = function (pageNum, isAppend) {
        var searchKey = $('#Keyword').val();
        var checkInDate = $('#CheckInDate').val();
        var adult = $('#AdultCount').html();
        var child = $('#ChildCount').html();
        var room = $('#RoomCount').html();
        var searchParams = {
            Keyword: searchKey,
            CheckInDate: checkInDate,
            Adult: adult,
            Child: child,
            Room: room,
            PageNum: pageNum,
        }
        infiniteAjaxCall({
            method: "POST",
            dataType: "html",
            url: '/Package/Index',
            data: searchParams,
            success: function (response) {
                $('#PageNum').val(pageNum);
                me.isBusy = false;
                if (isAppend) {
                    $('#dataListDiv').append(response);
                } else {
                    $('#dataListDiv').html(response);
                }
            }
        })
    }

    infiniteScrollInit = function () {
        $(window).scroll(function (e) {
            e.preventDefault();
            if ($(window).scrollTop() >= $(document).height() - $(window).height() - 500) {
                var totalDataCount = parseInt($('#TotalRows').val())
                var pageNum = parseInt($('#PageNum').val())
                var dataInView = pageNum * 6;
                if (totalDataCount > dataInView && !me.isBusy) {
                    me.isBusy = true;
                    submitSearchForm(pageNum + 1, true);
                }
                return;
            }
        });
    }

    this.init = function () {
        $('#CheckInDate').daterangepicker({
            singleDatePicker: true,
            startDate: moment(me.start),
            opens: 'right'
        });
        infiniteScrollInit();
        searchSubmitHandler();
    }
};