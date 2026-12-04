var autoCompleteJS;
var Dashboard = function () {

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
                maxResults: 15, // 👈 Add this (default is 5)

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
    }

    beautyOfMalaysiyaInit = function () {
        $.ajax({
            type: 'GET',
            dataType: 'html',
            url: `/PopularDestination/DestRecommendation`,
            success: function (data) {
                if (data) {
                    $('#beautyOfMalaysiaDiv').html(data);
                    $('#beautyOfMalaysiaDiv').addClass("layout-pt-md layout-pb-md");
                    sectionSlider();
                }
            }
        });
    }

    topDestinationInit = function () {
        $.ajax({
            type: 'GET',
            dataType: 'html',
            url: `/PopularDestination/TopDestination`,
            success: function (data) {
                if (data) {
                    $('#topDestinationSection').addClass("layout-pt-md layout-pb-md");
                    $('#topDestinationSection').html(data);
                }
            }
        });
    }

    blogListInit = function () {
        $.ajax({
            type: 'GET',
            dataType: 'html',
            url: `/Blog/GetPopular`,
            success: function (data) {
                $('#blogListDiv').html(data);
            }
        });
    }

    packageInit = function () {
        $.ajax({
            type: 'GET',
            dataType: 'html',
            url: `/Package/GetFeatured`,
            success: function (data) {
                $('#packageListDiv').html(data);
            }
        });
    }
   

    this.init = function () {
        $('#DateRange').daterangepicker({
            opens: 'left',
            startDate: moment(),
            endDate: moment().add(1, 'days'),
            minDate: moment(),
            maxDate: moment().add(365, 'days')
        });
       
        autoCompleteInitalization();
        $("#searchHotel").on("click", function () {

            if ($('#Nationality').val() == null) {
                return showErrorMessage("Please select Nationality")

            }
            if (autoCompleteJS.feedback && autoCompleteJS.feedback.selection && autoCompleteJS.feedback.selection.value.hotelId != null) {
                // Go to Detail Page
debugger
                var hotelId = autoCompleteJS.feedback.selection.value.hotelId;
                var searchKey = autoCompleteJS.feedback.selection.value.name;
                var dateRange = $('#DateRange').val();
                var room = $('#RoomCount').html();
                var nationality = $('#Nationality').val();
                var counterData = {
                    hotelId: hotelId,
                    searchKey: searchKey,
                    DateRange: dateRange,
                    IsAddToHistory: true,
                    Nationality: nationality

                };
                var pax = [];
                $('#paxListDiv .paxItem').each(function () {
                    var roomNum = $(this).find('#romNum').val(); // data-type="Adult" etc.
                    var adult = $(this).find('.adultCounter').html();
                    var child = $(this).find('.childCounter').html();
                    var childAge = $(this).find('.childAgeCounter').html();
                    var childAgeList = [];
                    $(this).find('#ChildAgeDiv-Room-' + roomNum + ' .gs-age-select').each(function () {
                        var childIndex = $(this).data('childindex');
                        var childAge = $(this).val();

                        childAgeList.push({
                            RoomNumber: roomNum,
                            ChildIndex: childIndex,
                            ChildAge: childAge
                        });
                    });

                    pax.push({
                        RoomNumber: roomNum,
                        Adult: parseInt(adult),
                        Child: parseInt(child),
                        ChildAges: childAgeList
                    });
                });
                pax.forEach(function (item, index) {
                    counterData[`PAX[${index}].RoomNumber`] = item.RoomNumber;
                    counterData[`PAX[${index}].Adult`] = item.Adult;
                    counterData[`PAX[${index}].Child`] = item.Child;

                    item.ChildAges.forEach(function (ageItem, ageIndex) {
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].RoomNumber`] = ageItem.RoomNumber;
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].ChildIndex`] = ageItem.ChildIndex;
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].ChildAge`] = ageItem.ChildAge;
                    });
                });
                var params = $.param(counterData);

                window.location.href = `/Hotel/Detail?${params}`;
            }
            else if (autoCompleteJS.feedback && autoCompleteJS.feedback.selection && autoCompleteJS.feedback.selection.value.tpHotelId != null) {

                // fro travelPrologue deails page

                var hotelId = autoCompleteJS.feedback.selection.value.tpHotelId;
                var searchKey = autoCompleteJS.feedback.selection.value.name;
                var dateRange = $('#DateRange').val();
                var room = $('#RoomCount').html();
                var nationality = $('#Nationality').val();
                var counterData = {
                    TpHotelId: hotelId,
                    ThirdParty : true,
                    searchKey: searchKey,
                    DateRange: dateRange,
                    IsAddToHistory: true,
                    Nationality: nationality

                };
                var pax = [];
                $('#paxListDiv .paxItem').each(function () {
                    var roomNum = $(this).find('#romNum').val(); // data-type="Adult" etc.
                    var adult = $(this).find('.adultCounter').html();
                    var child = $(this).find('.childCounter').html();
                    var childAgeList = [];

                    $(this).find('#ChildAgeDiv-Room-' + roomNum + ' .gs-age-select').each(function () {
                        var childIndex = $(this).data('childindex');
                        var childAge = $(this).val();

                        childAgeList.push({
                            RoomNumber: roomNum,
                            ChildIndex: childIndex,
                            ChildAge: childAge
                        });
                    });

                    pax.push({
                        RoomNumber: roomNum,
                        Adult: parseInt(adult),
                        Child: parseInt(child),
                        ChildAges: childAgeList
                    });
                });
                pax.forEach(function (item, index) {
                    counterData[`PAX[${index}].RoomNumber`] = item.RoomNumber;
                    counterData[`PAX[${index}].Adult`] = item.Adult;
                    counterData[`PAX[${index}].Child`] = item.Child;

                    item.ChildAges.forEach(function (ageItem, ageIndex) {
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].RoomNumber`] = ageItem.RoomNumber;
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].ChildIndex`] = ageItem.ChildIndex;
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].ChildAge`] = ageItem.ChildAge;
                    });
                });
                var params = $.param(counterData);

                window.location.href = `/Hotel/Detail?${params}`;
            }
            else if (autoCompleteJS.feedback.selection == undefined && autoCompleteJS.feedback.matches.length > 0) {
                var data = autoCompleteJS.feedback.matches.filter(match => match.value.cityName !== null);
                if (data.length > 0) {
                    var city = data[0].value.cityName
                    var searchKey = data[0].value.cityName;
                    var dateRange = $('#DateRange').val();
                    var adult = $('#AdultCount').html();
                    var child = $('#ChildCount').html();
                    var room = $('#RoomCount').html();
                    var nationality = $('#Nationality').val();

                    var counterData = {
                        city: city,
                        searchKey: searchKey,
                        DateRange: dateRange,
                        IsAddToHistory: true,
                        Nationality: nationality

                    };

                    var pax = [];

                    $('#paxListDiv .paxItem').each(function () {
                        var roomNum = $(this).find('#romNum').val(); // data-type="Adult" etc.
                        var adult = $(this).find('.adultCounter').html();
                        var child = $(this).find('.childCounter').html();
                        var childAgeList = [];
                        $(this).find('#ChildAgeDiv-Room-' + roomNum + ' .gs-age-select').each(function () {
                            var childIndex = $(this).data('childindex');
                            var childAge = $(this).val();

                            childAgeList.push({
                                RoomNumber: roomNum,
                                ChildIndex: childIndex,
                                ChildAge: childAge
                            });
                        });
                        pax.push({
                            RoomNumber: roomNum,
                            Adult: parseInt(adult),
                            Child: parseInt(child),
                            ChildAges: childAgeList
                        });
                    });
                    pax.forEach(function (item, index) {
                        counterData[`PAX[${index}].RoomNumber`] = item.RoomNumber;
                        counterData[`PAX[${index}].Adult`] = item.Adult;
                        counterData[`PAX[${index}].Child`] = item.Child;

                        item.ChildAges.forEach(function (ageItem, ageIndex) {
                            counterData[`PAX[${index}].ChildAges[${ageIndex}].RoomNumber`] = ageItem.RoomNumber;
                            counterData[`PAX[${index}].ChildAges[${ageIndex}].ChildIndex`] = ageItem.ChildIndex;
                            counterData[`PAX[${index}].ChildAges[${ageIndex}].ChildAge`] = ageItem.ChildAge;
                        });
                    });
                    var params = $.param(counterData);
                    window.location.href = `/Hotel/SearchHotel?${params}`;

                } else {
                    showErrorMessage("Please select Location or Hotel")
                }
            }            
            else if (autoCompleteJS.feedback.selection && autoCompleteJS.feedback.selection.value.cityName != null) {
                // Go to Search Page
                var city = autoCompleteJS.feedback.selection.value.cityName
                var searchKey = autoCompleteJS.feedback.selection.value.name;              
                var dateRange = $('#DateRange').val();
                var adult = $('#AdultCount').html();
                var child = $('#ChildCount').html();
                var room = $('#RoomCount').html();
                var nationality = $('#Nationality').val();

                var counterData = {
                    city: city,
                    searchKey: searchKey,
                    DateRange: dateRange,
                    Nationality: nationality

                };

                var pax = [];
                $('#paxListDiv .paxItem').each(function () {
                    var roomNum = $(this).find('#romNum').val(); // data-type="Adult" etc.
                    var adult = $(this).find('.adultCounter').html();
                    var child = $(this).find('.childCounter').html();
                    var childAgeList = [];
                    $(this).find('#ChildAgeDiv-Room-' + roomNum + ' .gs-age-select').each(function () {
                        var childIndex = $(this).data('childindex');
                        var childAge = $(this).val();

                        childAgeList.push({
                            RoomNumber: roomNum,
                            ChildIndex: childIndex,
                            ChildAge: childAge
                        });
                    });
                    pax.push({
                        RoomNumber: roomNum,
                        Adult: parseInt(adult),
                        Child: parseInt(child),
                        ChildAges: childAgeList

                    });
                });
                pax.forEach(function (item, index) {
                    counterData[`PAX[${index}].RoomNumber`] = item.RoomNumber;
                    counterData[`PAX[${index}].Adult`] = item.Adult;
                    counterData[`PAX[${index}].Child`] = item.Child;

                    item.ChildAges.forEach(function (ageItem, ageIndex) {
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].RoomNumber`] = ageItem.RoomNumber;
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].ChildIndex`] = ageItem.ChildIndex;
                        counterData[`PAX[${index}].ChildAges[${ageIndex}].ChildAge`] = ageItem.ChildAge;
                    });
                });
                var params = $.param(counterData);

                window.location.href = `/Hotel/SearchHotel?${params}`;
            } else {
                showErrorMessage("Please select Location or Hotel")
            }
        });
        topDestinationInit();
        beautyOfMalaysiyaInit();
        blogListInit();
        packageInit();
        roomCountChange();

      

    }
};

