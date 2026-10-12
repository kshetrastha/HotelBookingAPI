class PopularLandmark {
    self;
    RefreshList = function () {
        var hotelId = $('#HotelId').val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/PopularLandMark/GetList",
            data: { hotelId: hotelId },
            dataType: "html",
            success: function (data) {
                $("#hotelConfigurationContent").html(data);
            }
        });
    }
    AddUpdateModel = function (Id, Name, Distance,markType) {
        var hotelId = $('#HotelId').val();
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/PopularLandMark/AddUpdateModel",
            data: { Id: Id, Name: Name, Distance: Distance, Type: markType,HotelDetailId: hotelId },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("addUpdateLandMarkModal");
                $("#addUpdateLandmarkButton").on("click", function () {
                    if ($('#addUpdateLandmarkFrom').valid()) {
                        $('#addUpdateLandmarkFrom').trigger("submit");
                    }
                });
                self.handleAddUpdateSubmit();
            }
        });
    }

    handleAddUpdateSubmit = function () {
        $("#addUpdateLandmarkFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#addUpdateLandmarkFrom")[0];
            $("#addUpdateLandMarkModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/PopularLandMark/AddUpdate",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                    self.RefreshList();
                }
            });
        });
    }
    constructor() {
        self = this;
    }
}