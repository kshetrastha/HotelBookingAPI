var Detail = function () {
    var me = this;
    me.start = '';

    detailHandler = function (Id) {
        var searchKey = $('#Keyword').val();
        var checkInDate = $('#CheckInDate').val();
        var adult = $('#AdultCount').html();
        var child = $('#ChildCount').html();
        var room = $('#RoomCount').html();
        window.location.href = `/Package/Detail?Id=${Id}&CheckInDate=${checkInDate}&adult=${adult}&child=${child}&room=${room}`;
    }

    recommendationListInit = function () {
        var checkInDate = $('#CheckInDate').val();
        var adult = $('#AdultCount').html();
        var child = $('#ChildCount').html();
        var room = $('#RoomCount').html();
        var destination = $('#Destination').val();
        var id = $('#Id').val();
        var searchParams = {
            CheckInDate: checkInDate,
            Adult: adult,
            Child: child,
            Room: room,
            Destination: destination,
            Id: id,
        }
        ajaxCall({
            method: 'GET',
            dataType: 'html',
            url: '/Package/RecommendationList',
            data: searchParams,
            success: function (response) {
                $('.recommendationList').html(response);
            }
        })
    }

    this.init = function () {
        $('#CheckInDate').daterangepicker({
            singleDatePicker: true,
            startDate: moment(me.start),
            opens: 'right'
        });

        $('#bookNowButton').on('click', function () {
            var packageId = $("#searchDetailForm #Id").val();
            var checkInDate = $('#searchDetailForm #CheckInDate').val();
            var adult = $('#searchDetailForm  #AdultCount').html();
            var child = $('#searchDetailForm #ChildCount').html();
            var room = $('#searchDetailForm #RoomCount').html();
            window.location.href = `/Package/Checkout?PackageId=${packageId}&CheckInDate=${checkInDate}&adult=${adult}&child=${child}&room=${room}`;
        });

        recommendationListInit();
    }
}