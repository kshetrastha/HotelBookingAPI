var DynamicPage = function () {
    viewDescription = function (settingType) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/DynamicPage/Detail",
            data: { settingType: settingType },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("pageDetailViewModel");
                $('#pageDetailViewModel').on('hidden.bs.modal', function () {
                    $('#modalCss').remove();
                });
            }
        })
    }

    updateDescription = function (settingType) {
        ajaxCall({
            type: "GET",
            url: "/SuperAdmin/DynamicPage/Update",
            data: { settingType: settingType },
            dataType: "html",
            success: function (data) {
                $("body").append(data);
                openModal("dynamicFormModal");
                $("#dynamicFormModalButton").on("click", function () {
                    if ($('#dynamicFormModalFrom').valid()) {
                        $('#dynamicFormModalFrom').trigger("submit");
                    }
                });
                initHtmlEditor('#Description');
                handleUpdateSubmit();
            }
        })
    }
    handleUpdateSubmit = function () {
        $("#dynamicFormModalFrom").on("submit", function (e) {
            e.preventDefault();
            var form = $("#dynamicFormModalFrom")[0];
            $("#dynamicFormModal").modal('toggle');
            ajaxCall({
                type: form.method,
                url: "/SuperAdmin/DynamicPage/Update",
                data: $(form).serialize(),
                dataType: "json",
                success: function (data) {
                    showTopBarMessage(data.iconType, data.message);
                }
            });
        });
    }
    this.init = function () {

    }
}