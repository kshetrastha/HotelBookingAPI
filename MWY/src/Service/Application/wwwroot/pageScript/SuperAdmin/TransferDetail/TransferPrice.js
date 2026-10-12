var TransferPrice = function () {
    var tfc = this;
    tfc.tf1 = null;
    createTransferPrice = function () {
        var id = $('#TransferDetailId').val();
        var saleStartDate = $('#updateDataForm #SaleStartDate').val();
        var saleEndDate = $('#updateDataForm #SaleEndDate').val();
        var travelStart = $('#updateDataForm #TravelStart').val();
        var travelEnd = $('#updateDataForm #TravelEnd').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/TransferDetail/CreatePrice',
            data: {
                Id: id,
                SaleStartDate: saleStartDate,
                SaleEndDate: saleEndDate,
                TravelStart: travelStart,
                TravelEnd: travelEnd
            },
            dataType: "html",
            success: function (data) {
                $('body').append(data);
                openModal("addTransferPrice");
                $("#createTransferPriceButton").on("click", function () {
                    $('#createTransferPriceForm').trigger("submit");
                });
                initializedatePicker("#createTransferPriceForm #SaleStartDate");
                initializedatePicker("#createTransferPriceForm #SaleEndDate");
                initializedatePicker("#createTransferPriceForm #TravelStart");
                initializedatePicker("#createTransferPriceForm #TravelEnd");
                tfc.tf1 = new tableForm("#addTransferPrice #tblPriceRange", "TransferPriceRange", "AC");
                tfc.tf1.init();
                createSubmitHandler();
            }
        });
    }

    initializeValue = function (id, inputClass) {
        var value = $(`#${id}`).is(":checked");
        $(`.${inputClass}`).val(value ? 'TRUE' : 'FALSE');
    }

    createSubmitHandler = function () {
        $('#createTransferPriceForm').on('submit', function (e) {
            e.preventDefault();
            if (!tfc.tf1.isTemplateRowEmptyForInput()) {
                tfc.tf1.addTemplateRowToBody();
            }
            initializeValue('perServicePriceQuot', 'PerServicePackageAndQuotation');
            initializeValue('SICServicePackage', 'SICServicePackageAndQuotation');
            initializeValue('PriceRangePackage', 'PriceRangePackageAndQuotation');
            var form = $("#createTransferPriceForm")[0];
            ajaxCall({
                type: 'POST',
                url: '/SuperAdmin/TransferDetail/CreatePrice',
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#addTransferPrice").modal('toggle');
                        fetchDataList();
                        showSuccessMessage(data.message);
                        return;
                    }
                    removeExistingValidationError();
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#createTransferPriceForm');
                        return;
                    }
                    showErrorMessage(data.message);
                }
            });
        });
    };

    updateTransferPrice = function (id) {
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/TransferDetail/UpdatePrice',
            data: {
                Id: id,
            },
            dataType: "html",
            success: function (data) {
                $('body').append(data);
                openModal("updateTransferPrice");
                $("#updateTransferPriceButton").on("click", function () {
                    $('#updateTransferPriceForm').trigger("submit");
                });
                initializedatePicker("#updateTransferPriceForm #SaleStartDate");
                initializedatePicker("#updateTransferPriceForm #SaleEndDate");
                initializedatePicker("#updateTransferPriceForm #TravelStart");
                initializedatePicker("#updateTransferPriceForm #TravelEnd");
                tfc.tf1 = new tableForm("#tblPriceRange", "TransferPriceRange", "AC");
                tfc.tf1.init();
                updateSubmitHandler();
            }
        });
    }

    updateSubmitHandler = function () {
        $('#updateTransferPriceForm').on('submit', function (e) {
            e.preventDefault();
            if (!tfc.tf1.isTemplateRowEmptyForInput()) {
                tfc.tf1.addTemplateRowToBody();
            }
            initializeValue('perServicePriceQuot', 'PerServicePackageAndQuotation');
            initializeValue('SICServicePackage', 'SICServicePackageAndQuotation');
            initializeValue('PriceRangePackage', 'PriceRangePackageAndQuotation');
            var form = $("#updateTransferPriceForm")[0];
            ajaxCall({
                type: 'POST',
                url: '/SuperAdmin/TransferDetail/UpdatePrice',
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    if (data.succeeded) {
                        $("#updateTransferPrice").modal('toggle');
                        fetchDataList();
                        showSuccessMessage(data.message);
                        return;
                    }
                    removeExistingValidationError();
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#updateTransferPriceForm');
                        return;
                    }
                    showErrorMessage(data.message);
                }
            });
        });
    };

    fetchDataList = function () {
        var id = $('#TransferDetailId').val();
        ajaxCall({
            type: 'GET',
            url: '/SuperAdmin/TransferDetail/Price',
            data: { Id: id },
            dataType: "html",
            success: function (data) {
                $('#priceSection').html(data);
            }
        });
    }

    changeCostPrice = function (vehicleId, vehicle) {
        const totalCost = parseInt($(vehicle).val());
        $('.vehicleTypeClass').each(function (index) {
            // 'this' refers to the current element in the loop
            const $dropdown = $(this);
            const selectedVehicle = $dropdown.val();
            if (selectedVehicle == vehicleId) {
                const $row = $dropdown.closest('tr');
                const minRange = $row.find('input[name*=".MinRange"]');

                const costPerPax = parseFloat((totalCost / parseInt($(minRange).val())).toFixed(2));
                if (costPerPax > 0) {
                    const costPerAdult = $row.find('input[name*=".CostPerAdult"]');
                    const costPerChild1 = $row.find('input[name*=".CostPerChild1"]');
                    const costPerChild2 = $row.find('input[name*=".CostPerChild2"]');

                    costPerAdult.val(costPerPax);
                    costPerChild1.val(costPerPax);
                    costPerChild2.val(costPerPax);
                }
            }
        });
    }

    changeSellingPrice = function (vehicleId, vehicle) {
        const totalCost = parseInt($(vehicle).val());
        $('.vehicleTypeClass').each(function (index) {
            // 'this' refers to the current element in the loop
            const $dropdown = $(this);
            const selectedVehicle = $dropdown.val();
            if (selectedVehicle == vehicleId) {
                const $row = $dropdown.closest('tr');
                const minRange = $row.find('input[name*=".MinRange"]');

                const costPerPax = parseFloat((totalCost / parseInt($(minRange).val())).toFixed(2));
                if (costPerPax > 0) {
                    const costPerAdult = $row.find('input[name*=".SellingPerAdult"]');
                    const costPerChild1 = $row.find('input[name*=".SellingPerChild1"]');
                    const costPerChild2 = $row.find('input[name*=".SellingPerChild2"]');

                    costPerAdult.val(costPerPax);
                    costPerChild1.val(costPerPax);
                    costPerChild2.val(costPerPax);
                }
            }
        });
    }

    this.init = function () {
        fetchDataList();
    }
}