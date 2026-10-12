var HotelPhotos = function () {
    me = this;
    me.ImageUpload = null;
    me.fileTypeId = null;
    me.Id = null;
    me.forHotelRoomPhoto = false;
    me.forHotelPhoto = false;

    //reload partial view.
    var PartialViewReload = function () {
        ajaxCall({
            url: '/SuperAdmin/Hotel/GetImageById',
            type: 'POST',
            data: {
                Id: me.Id,
                CategoryId: me.fileTypeId
            },
            dataType: 'html',
            success: function (response) {
                if (me.forRoomPhoto) {
                    $('#roomPhotoContainer').html(response);
                }
                else {
                    $('#hotelCategoryImageList').html(response);
                }
            },

        });

    }
    //image upload
    var ImageUpload = function (from, Id, fileTypeId, dropZoneContainer) {
        var formData = new FormData();
        me.fileTypeId = fileTypeId;
        me.Id = Id;
        var checkedIds = [];
        $('input[name="DeleteImage"]:checked').each(function () {
            checkedIds.push($(this).val());
        });

        if (checkedIds.length > 0) {
            for (var d = 0; d < checkedIds.length; d++) {
                formData.append("DeletedFile", checkedIds[d]);
            }
        }
        formData.append('Id', Id);
        formData.append('FileTypeId', fileTypeId);
        var myDropzone = Dropzone.forElement(dropZoneContainer);
        var queuedFiles = myDropzone.getQueuedFiles();

        if (queuedFiles.length > 0) {
            for (var i = 0; i < queuedFiles.length; i++) {
                formData.append("Files", queuedFiles[i]);
            }
        }
        ajaxCall({
            url: '/SuperAdmin/Hotel/UploadImage',
            type: 'POST',
            processData: false,
            contentType: false,
            data: formData,
            success: function (response) {
                showTopBarMessage(response.iconType, response.message);
                PartialViewReload();
                myDropzone.removeAllFiles();
            },
        });
    }
    // Initialize partial view for room photo.
    var hotelRoomPhotoInit = function (hotelId) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/HotelRoom/GetAllRoomPhoto",
            data: { hotelId: hotelId },
            dataType: "html",
            success: function (response) {
                $.fn.modal.Constructor.prototype.enforceFocus = function () { };
                $("#hotelRoomPhotoContent").html(response);
                loadDropzoneWithCropper('hoteRoomImageContainer', 'Files', me.ImageUpload);
                $("#roomImageUpload").on("click", function (e) {
                    e.preventDefault();
                    var roomTypeId = $('#RoomTypeId').val();
                    var fileTypeId = $('#RoomPhotoId').val();
                    var form = $("#hotelRoomPhotoForm");
                    me.forRoomPhoto = true;
                    ImageUpload(form, roomTypeId, fileTypeId, "#hoteRoomImageContainer",true)
                });
                $(".hotelRoomTypeList, .hotelRoomPhotoList").on('change', function () {
                    OnChangeFunction();
                });
            }
        });
    }
    var OnChangeFunction = function () {
        var roomTypeId = $('#RoomTypeId').val();
        var fileTypeId = $('#RoomPhotoId').val();
        me.forHotelPhoto = false;
        GetImageFunction(roomTypeId, fileTypeId);
    }
    // get image by PhotoCategoryId and PhotoTypeId.
    var GetImageFunction = function (Id, CategoryId) {
        ajaxCall({
            url: '/SuperAdmin/Hotel/GetImageById',
            type: 'POST',
            dataType: 'HTML',
            data: {
                Id: Id, // Id of Photo type.
                CategoryId: CategoryId  // Id of photo category.
            },
            success: function (response) {
                if (me.forHotelPhoto) {
                    $('#hotelCategoryImageList').html(response);
                }
                else {
                    $('#roomPhotoContainer').html(response);
                }
            },

        });
    }
    this.init = function () {
        loadDropzoneWithCropper('hotelImageContainer', 'Files', me.ImageUpload)
        $("#saveImageUpload").on("click", function (e) {
            e.preventDefault();
            var form = $("#hotelPhotoForm");
            var hotelId = form.find('input[name="HotelId"]').val();
            var fileTypeId = $('#FileTypeId').val();
            me.forRoomPhoto = false;
            ImageUpload(form, hotelId, fileTypeId, "#hotelImageContainer",false);
        });
        $(".hotelPhotoList").on('change', function () {
            var selectedId = $(this).val();
            var from = $("#hotelPhotoForm");
            var hotelId = $(from).find('input[name="HotelId"]').val();
            me.forHotelPhoto = true;
            GetImageFunction(hotelId, selectedId);

        });
        $("#roomPhoto-tab").on("click", function () {
            var hotelId = $("#HotelId").val();
            hotelRoomPhotoInit(hotelId);
        });

    }
}


