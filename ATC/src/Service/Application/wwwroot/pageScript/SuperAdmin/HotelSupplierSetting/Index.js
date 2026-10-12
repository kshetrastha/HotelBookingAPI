var hotelSupplierSetting = function () {
    var me = this;

    handleHotelSubmit = function () {

        $('#saveButton').on('click', function () {

            var fileInput = $('#HotelFile')[0];

            // Get form values
            var hotelName = $('#HotelName').val();
            var tpHotelId = $('#TpHotelId').val();
            var hotelBedId = $('#HotelBedId').val();

            // Validation:
            // Either excel file OR single hotel entry should exist
            var hasFile = fileInput.files.length > 0;
            var hasSingleHotel =
                hotelName.trim() !== '' ||
                tpHotelId.trim() !== '' ||
                hotelBedId.trim() !== '';

            if (!hasFile && !hasSingleHotel) {
                showErrorMessage('Please upload an excel file or enter hotel details.');
                return;
            }

            var formData = new FormData();

            // Excel file
            if (hasFile) {
                formData.append('HotelFile', fileInput.files[0]);
            }

            // Main Id
            formData.append('HotelSupplierSettingsId', $('#HotelSupplierSettingsId').val());

            // Single hotel fields
            formData.append('InternalHotels[0].HotelName', hotelName);
            formData.append('InternalHotels[0].TpHotelId', tpHotelId);
            formData.append('InternalHotels[0].HotelBedId', hotelBedId);

            ajaxCall({
                url: '/SuperAdmin/HotelSupplierSetting/AddHotels',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,

                success: function (data) {

                    if (data.succeeded) {

                        showTopBarMessage(data.iconType, data.message);

                        setTimeout(function () {
                            window.location.href = "/superadmin/HotelSupplierSetting";
                        }, 3000);

                        return;
                    }

                    // Fluent validation errors
                    if (data.isSucceed != undefined && !data.isSucceed) {

                        showFluentValidationMessage(
                            data.validationErrors,
                            '#hotelSupplierForm'
                        );

                        return;
                    }

                    showTopBarMessage(data.iconType, data.message);
                },

                error: function (xhr, status, error) {
                    showErrorMessage('Something went wrong.');
                }
            });
        });


    }

    me.init = function () {
        $('.AddInternalHotel').on('click', function () {
            var Id = $(this).data('id');
            ajaxCall({
                url: '/SuperAdmin/HotelSupplierSetting/AddHotels?id=' + Id,
                type: 'GET',
                dataType: 'html',
                success: function (data) {
                    $("body").append(data)
                    openModal("updateModel");

                    handleHotelSubmit();
                }
            });

        });
        $('.viewHotelList').on('click', function () {
            var Id = $(this).data('id');
            ajaxCall({
                url: '/SuperAdmin/HotelSupplierSetting/ViewHotels?id=' + Id,
                type: 'GET',
                dataType: 'html',
                success: function (data) {
                    $("body").append(data)
                    openModal("viewHotelModal");



                }
            });

        });
    }
}


var ToggleStatus = function (Id, IsActive) {


    showConfirmationMessage('Are you sure to Change status for this Hotel', false, function () {
        ajaxCall({
            url: '/SuperAdmin/HotelSupplierSetting/ToggleStatus',
            type: 'POST',
            dataType: 'json',
            data: {
                Id: Id,
                IsActive: IsActive,
                IsDeleted: false
            },
            success: function (data) {
                if (data.succeeded) {
                    showSuccessMessage(data.message, function () {
                        window.location.reload();
                    })
                }

                else {
                    showErrorMessage(data.message)
                }


            }
        });

    })
}

var DeleteStatus = function (Id) {


    showConfirmationMessage('Are you sure to delete this Hotel', false, function () {
        ajaxCall({
            url: '/SuperAdmin/HotelSupplierSetting/ToggleStatus',
            type: 'POST',
            dataType: 'json',
            data: {
                Id: Id,
                IsActive: false,
                IsDeleted: true
            },
            success: function (data) {
                if (data.succeeded) {
                    showSuccessMessage(data.message, function () {
                        window.location.reload();
                    })
                }

                else {
                    showErrorMessage(data.message)
                }


            }
        });

    })
}