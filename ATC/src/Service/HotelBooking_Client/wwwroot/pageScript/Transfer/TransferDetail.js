var TransferDetail = function () {
    var me = this;
    me.PricingType = $('#PricingType').val();
    me.adult = '';
    me.child = '';
    me.PerAdult = '';
    me.perChild = '';
    me.totalAmount = '';
    me.vehicleCount = '';
    handleSubmit = function () {
        $('#bookNowButton').on('click', function () {
            var id = $('#TransferDetailId').val();
            var from = $('#From').val();
            var fromName = $('#FromName').val();
            var to = $('#To').val();
            var toName = $('#ToName').val();
            var checkInDate = $('#CheckInDate').val();
            var checkInTime = $('#CheckInTime').val();
            var vehicleTypeId = $('#perServiceVehicleType').val();  
            var priceTypeId = getPriceType(me.PricingType);

            window.location.href = `/Transfer/CheckOut?TransferDetailId=${id}&PricingType=${me.PricingType}&PerAdult=${me.PerAdult}&perChild=${me.perChild}
            &from=${from}&CheckInDate=${checkInDate}&adult=${me.adult}&child=${me.child}&to=${to}&fromName=${fromName}&toName=${toName}&CheckInTime=${checkInTime}
            &VehicleTypeId=${vehicleTypeId}&PriceTypeId=${priceTypeId}&TotalAmount=${me.totalAmount}&VehicleCount=${me.vehicleCount}`;
        });
    }

    pricePerPax = function (PricingType, selector) {
        if (PricingType === '1') {
            return parseFloat($('.sic-block').find(selector).text());
        } else if (PricingType === '2') {
            return parseFloat($('.range-block').find(selector).text());
        } else if (PricingType === '3') {
            return parseFloat($('#perServiceVehicleType option:selected').data('price'));
        }
    }

    getPriceType = function (PricingType) {
        if (me.PricingType === '1') {
            return $('#SICPriceId').val();
        } else if (me.PricingType === '2') {
            return $('#PriceRangeId').val();
        } else if (me.PricingType === '3') {
            return $('#perServiceVehicleType option:selected').data('perserviceid');
        }
    }

    calculateTotalChild = function (PricingType) {
        if (PricingType === '1') {
            return getPaxCount('.sic-block', '.js-counter[data-value-change=".js-count-child"]');
        } else if (PricingType === '2') {
            return getPaxCount('.range-block', '.js-counter[data-value-change=".js-count-child"]');
        } else if (PricingType === '3') {
            return 0;
        }
    }

    calculateTotalAdult = function (PricingType) {
        if (PricingType === '1') {
            return getPaxCount('.sic-block', '.js-counter[data-value-change=".js-count-adult"]');
        } else if (PricingType === '2') {
            return getPaxCount('.range-block', '.js-counter[data-value-change=".js-count-adult"]');
        } else if (PricingType === '3') {
            return getPaxCount('.vehicle-block', '.js-counter[data-value-change=".js-count-adult"]');
        }
    }

    getPaxCount = function (scope, selector) {
        return parseInt($(scope).find(selector).first().find('.js-count').text());
    }

    resetCounters = function (scope) {
        $(scope).find('.js-count').text('0');
    }

    updatePrice = function (price) {
        me.totalAmount = price;
        $('.totalPriceSpan').text(`MYR ${price}`)
    }

    handleClick = function ($clicked, type) {
        if (type === 'sic') {
            resetCounters('.range-block');
            resetCounters('.vehicle-block');
        } else if (type === 'range') {
            resetCounters('.sic-block');
            resetCounters('.vehicle-block');
        } else if (type === 'vehicle') {
            resetCounters('.sic-block');
            resetCounters('.range-block');
        }
    }

    handleRangeBlockChange = function (btn) {
        const $btn = btn;
        const rangeBlock = $('.range-block');
        var id = $('#TransferDetailId').val();
        const adultCount = parseInt(rangeBlock.find('.js-counter[data-value-change=".js-count-adult"]').first().find('.js-count').text()) || 0;
        const childCount = parseInt(rangeBlock.find('.js-counter[data-value-change=".js-count-child"]').first().find('.js-count').text()) || 0;
        ajaxCall({
            method: "POST",
            dataType: "json",
            url: '/Transfer/Price',
            data: { Id: id, CheckInDate: $('#CheckInDate').val(), Adult: adultCount, Child: childCount },
            success: function (response) {
                if (response != null) {
                    $('.range-block .PerAdultPrice').text(response.perAdult);
                    $('.range-block .PerChildPrice').text(response.perChild1);
                } else {
                    resetCounter($btn);
                    showErrorMessage("Cannot add more pax");
                }
                updateTotalAmount();
            }
        })
    }

    resetCounter = function (btn) {
        const $btn = $(btn);
        const $counter = $btn.closest('.js-counter');
        const $count = $counter.find('.js-count');
        let current = parseInt($count.text()) || 0;
        if ($btn.hasClass('js-up')) {
            current--;
        } else if ($btn.hasClass('js-down')) {
            current++;
        }
        $count.text(current);
        return current;
    }

    updateCounter = function (btn) {
        const $btn = $(btn);
        const $counter = $btn.closest('.js-counter');
        const $count = $counter.find('.js-count');
        const maxAdt = parseInt($('#MaxAdt').val());
        const maxChld = parseInt($('#MaxChld').val());
        const maxCount = $count.hasClass('adult') ? maxAdt : $count.hasClass('child') ? maxChld : (maxAdt + maxChld);

        let current = parseInt($count.text()) || 0;
        if ($btn.hasClass('js-up')) {
            if (current == maxCount)
                return showErrorMessage("Max pax reached.")
            current++;
        } else if ($btn.hasClass('js-down')) {
            if (current == 0)
                return showErrorMessage("Pax cannot be negative.")
            current--;
        }
        $count.text(current);
        return current;
    }

    function setSelectedPriceType(type) {
        me.PricingType = type;
        $('#PricingType').val(type);
    }

    function setPerServiceVehicleCount(count) {
        me.vehicleCount = count;
        $('#perServiceVehicleCount').html(count);
    }

    updateTotalAmount = function () {
        me.adult = calculateTotalAdult(me.PricingType);
        me.child = calculateTotalChild(me.PricingType);
        me.PerAdult = pricePerPax(me.PricingType, '.PerAdultPrice');
        me.perChild = pricePerPax(me.PricingType, '.PerChildPrice');
        var totalAmount = 0;
        if (me.PricingType === '1') {
            totalAmount = (me.adult * me.PerAdult) + (me.child * me.perChild);
        } else if (me.PricingType === '2') {
            totalAmount = (me.adult * me.PerAdult) + (me.child * me.perChild);
        } else if (me.PricingType === '3') {
            var maxpax = parseFloat($('#perServiceVehicleType option:selected').data('maxpax'));
            var count = Math.ceil(me.adult / maxpax);
            setPerServiceVehicleCount(count);
            totalAmount = count * me.PerAdult;
        }
        updatePrice(totalAmount);
    }

    this.init = function () {
        handleSubmit();
        updateTotalAmount();
        $('#CheckInDate').daterangepicker({
            singleDatePicker: true,
            startDate: moment(me.start),
            opens: 'right'
        });
        // Detect clicks in sic block
        $('.sic-block .js-up, .sic-block .js-down').on('click', function () {
            handleClick($(this), 'sic');
            setSelectedPriceType('1');
            updateCounter(this);
            updateTotalAmount();
        });

        // Detect clicks in Range block
        $('.range-block .js-up, .range-block .js-down').on('click', function () {
            handleClick($(this), 'range');
            updateCounter(this);
            handleRangeBlockChange(this);
            setSelectedPriceType('2');
        });

        // Detect clicks in Vehicle block
        $('.vehicle-block .js-up, .vehicle-block .js-down').on('click', function () {
            handleClick($(this), 'vehicle');
            updateCounter(this);
            setSelectedPriceType('3');
            updateTotalAmount();
        });
    }
}