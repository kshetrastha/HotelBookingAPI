var autoCompleteJS;
var SearchHotel = function () {
    var me = this;
    me.isBusy = false;
    me.executeFirstTime = true;
    me.initialSearchKey = '';
    me.start = '';
    me.end = '';

    autoCompleteInitalization = function () {
        autoCompleteJS = new autoComplete({
            selector: "#SearchKey",
            data: {
                src: async (query) => {
                    try {
                        if (query != undefined) {
                            // Fetch Data from external Source
                            const source = await fetch(`/Utilities/AvailableLocation/?searchText=${query}`);
                            // Data should be an array of `Objects` or `Strings`
                            const data = await source.json();
                            return data;
                        }
                    } catch (error) {
                        return error;
                    }
                },
                keys: ["name"],
            },
            threshold: 0,
            searchEngine: function (a, b) {
                return b;
            },
            placeHolder: "Search Location or Hotel",
            resultsList: {
                tabSelect: true,
            },
            resultItem: {
                element: (item, data) => {
                    var icon = '<i class="fa-solid fa-hotel"> </i>';
                    if (data.value.cityName != null)
                        icon = '<i class="fa-solid fa-location-dot" > </i>';
                    if (data.value.isSearched)
                        icon = '<i class="fa-solid fa-clock-rotate-left" > </i>';
                    // Modify Results Item Style
                    item.style = "display: flex; justify-content: space-between;";

                    // Modify Results Item Content
                    item.innerHTML = `<span style="${data.value.isSearched ? 'color: #52188c;' : ''}text-overflow: ellipsis; white-space: nowrap; overflow: hidden;">
                                            ${icon} ${data.match}</span>`;
                },
            },
            events: {
                input: {
                    focus: () => {
                        autoCompleteJS.start();
                    }
                }
            }
        });

        autoCompleteJS.input.addEventListener("selection", function (event) {
            const feedback = event.detail;
            // Prepare User's Selected Value
            const selection = feedback.selection.value[feedback.selection.key];
            // Replace Input value with the selected value
            autoCompleteJS.input.value = selection;
        });
        document.querySelector("#SearchKey").addEventListener("open", function (event) {
            if (autoCompleteJS.feedback.selection == undefined && me.executeFirstTime) {
                autoCompleteJS.select(0);
                me.executeFirstTime = false;
            }
        });

    }

    searchSubmitHandler = function () {
        $("#searchHotel").on('click', function () {
            if (autoCompleteJS.feedback && autoCompleteJS.feedback.selection && autoCompleteJS.feedback.selection.value.hotelId != null) {
                // Go to Detail Page
                var hotelId = autoCompleteJS.feedback.selection.value.hotelId;
                var searchKey = autoCompleteJS.feedback.selection.value.name;
                var dateRange = $('#DateRange').val();
                var room = $('#RoomCount').html();
                var counterData = {
                    hotelId: hotelId,
                    searchKey: searchKey,
                    DateRange: dateRange,
                    IsAddToHistory: true
                };
                var pax = [];
                $('#paxListDiv .paxItem').each(function () {
                    var roomNum = $(this).find('#romNum').val(); // data-type="Adult" etc.
                    var adult = $(this).find('.adultCounter').html();
                    var child = $(this).find('.childCounter').html();

                    pax.push({
                        RoomNumber: roomNum,
                        Adult: parseInt(adult),
                        Child: parseInt(child)
                    });
                });
                pax.forEach(function (item, index) {
                    counterData[`PAX[${index}].RoomNumber`] = item.RoomNumber;
                    counterData[`PAX[${index}].Adult`] = item.Adult;
                    counterData[`PAX[${index}].Child`] = item.Child;
                });
                var params = $.param(counterData);

                window.location.href = `/Hotel/Detail?${params}`;
            } else if (autoCompleteJS.feedback.selection == undefined && autoCompleteJS.feedback.matches.length > 0) {
                var data = autoCompleteJS.feedback.matches.filter(match => match.value.cityName !== null);
                if (data.length > 0) {
                    var city = data[0].value.cityName
                    var searchKey = data[0].value.cityName;
                    var dateRange = $('#DateRange').val();
                    var adult = $('#AdultCount').html();
                    var child = $('#ChildCount').html();
                    var room = $('#RoomCount').html();
                    var counterData = {
                        city: city,
                        searchKey: searchKey,
                        DateRange: dateRange,
                        IsAddToHistory: true
                    };

                    var pax = [];
                    $('#paxListDiv .paxItem').each(function () {
                        var roomNum = $(this).find('#romNum').val(); // data-type="Adult" etc.
                        var adult = $(this).find('.adultCounter').html();
                        var child = $(this).find('.childCounter').html();

                        pax.push({
                            RoomNumber: roomNum,
                            Adult: parseInt(adult),
                            Child: parseInt(child)
                        });
                    });
                    pax.forEach(function (item, index) {
                        counterData[`PAX[${index}].RoomNumber`] = item.RoomNumber;
                        counterData[`PAX[${index}].Adult`] = item.Adult;
                        counterData[`PAX[${index}].Child`] = item.Child;
                    });
                    var params = $.param(counterData);
                    window.location.href = `/Hotel/SearchHotel?${params}`;

                } else {
                    showErrorMessage("Please select Location or Hotel")
                }
            } else if (autoCompleteJS.feedback.selection && autoCompleteJS.feedback.selection.value.cityName != null) {
                // Go to Search Page
                var city = autoCompleteJS.feedback.selection.value.cityName
                var searchKey = autoCompleteJS.feedback.selection.value.name;
                var dateRange = $('#DateRange').val();
                var adult = $('#AdultCount').html();
                var child = $('#ChildCount').html();
                var room = $('#RoomCount').html();
                var counterData = {
                    city: city,
                    searchKey: searchKey,
                    DateRange: dateRange,
                };

                var pax = [];
                $('#paxListDiv .paxItem').each(function () {
                    var roomNum = $(this).find('#romNum').val(); // data-type="Adult" etc.
                    var adult = $(this).find('.adultCounter').html();
                    var child = $(this).find('.childCounter').html();

                    pax.push({
                        RoomNumber: roomNum,
                        Adult: parseInt(adult),
                        Child: parseInt(child)
                    });
                });
                pax.forEach(function (item, index) {
                    counterData[`PAX[${index}].RoomNumber`] = item.RoomNumber;
                    counterData[`PAX[${index}].Adult`] = item.Adult;
                    counterData[`PAX[${index}].Child`] = item.Child;
                });
                var params = $.param(counterData);

                window.location.href = `/Hotel/SearchHotel?${params}`;
            } else {
                showErrorMessage("Please select Location or Hotel")
            }
        });
    }


    changeSortOrder = function () {
        submitSearchForm(1, false, true);
    }

    submitSearchForm = function (pageNum, isAppend, isShowFulLoader) {
        var city = autoCompleteJS.feedback.selection.value.cityName
        var searchKey = autoCompleteJS.feedback.selection.value.name;
        var dateRange = $('#DateRange').val();
        var adult = $('#AdultCount').html();
        var child = $('#ChildCount').html();
        var room = $('#RoomCount').html();
        var sortingId = $('#SortingId').val();
        var searchParams = {
            City: city,
            searchKey: searchKey,
            DateRange: dateRange,
            Adult: adult,
            Child: child,
            Room: room,
            PageNum: pageNum,
            SortingId: sortingId
        }
        var ajaxOptions = {
            method: "GET",
            dataType: "html",
            url: '/Hotel/GetMoreResult',
            data: searchParams,
            success: function (response) {
                $('#PageNum').val(pageNum);
                me.isBusy = false;
                if (isAppend) {
                    $('#hotelDataList').append(response);
                } else {
                    $('#hotelDataList').html(response);
                }
            }
        };
        if (isShowFulLoader)
            ajaxCall(ajaxOptions);
        else
            infiniteAjaxCall(ajaxOptions);
    }

    infiniteScrollInit = function () {
        $(window).scroll(function (e) {
            e.preventDefault();
            if ($(window).scrollTop() >= $(document).height() - $(window).height() - 600) {
                var totalDataCount = parseInt($('#TotalRow').val())
                var pageNum = parseInt($('#PageNum').val())
                var dataInView = pageNum * 10;
                if (totalDataCount > dataInView && !me.isBusy) {
                    me.isBusy = true;
                    submitSearchForm(pageNum + 1, true);
                }
                return;
            }
        });
    }


    this.init = function () {
        autoCompleteInitalization();
        if (me.initialSearchKey)
            autoCompleteJS.start(me.initialSearchKey);
        else
            me.executeFirstTime = false;
        $('#DateRange').daterangepicker({
            startDate: moment(me.start),
            endDate: moment(me.end),
            minDate: moment(),
            opens: 'left'
        });
        searchSubmitHandler();
        infiniteScrollInit();
        roomCountChange();
    }
};