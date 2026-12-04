var prologue = function () {


    this.init = function () {
        // for prologue api
        roomCountChange();
        $('#DateRange_prologue').daterangepicker({
            opens: 'left',
            startDate: moment(),
            endDate: moment().add(1, 'days'),
            minDate: moment(),
            maxDate: moment().add(365, 'days')
        });
        $('#country').on('change click', function () {
            if ($('#country').val() == null) {
                return
            }
            $.ajax({
                type: 'GET',
                dataType: 'json',
                url: `/TravelPrologue/GetCities?countryCode=` + $(this).val(),
                success: function (data) {
                    if (data) {
                        var $citySelect = $('#City');
                        // Clear existing options
                        $citySelect.empty();
                        // Add new options
                        $.each(data, function (index, item) {
                            $citySelect.append(
                                $('<option>', {
                                    value: item.cityId,
                                    text: item.cityName
                                })
                            );
                        });
                    }
                }
            });
        })
        $("#searchHotel_prologue").on("click", function () {
            // Go to Search Page
            var city = $('#City').val()
            var dateRange = $('#DateRange_prologue').val();
            var adult = $('#AdultCount').html();
            var child = $('#ChildCount').html();
            var room = $('#RoomCount').html();
            var counterData = {
                city: city,
                DateRange: dateRange,
                CityName: $('#City option:selected').text(),
                Country: $('#country option:selected').text()
            };

            var pax = [];
            $('#paxListDiv .paxItem').each(function () {
                debugger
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

            window.location.href = `/TravelPrologue/SearchHotel?${params}`;

        });
    };
    /// for prologue

};