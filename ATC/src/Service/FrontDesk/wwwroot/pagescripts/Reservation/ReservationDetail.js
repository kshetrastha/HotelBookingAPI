var ReservationDetail = function () {
    var tableForms = [];

    formSubmitHandler = function () {
        $("#reservatioForm").on("submit", function (e) {
            e.preventDefault();
            tableForms.forEach(function (tf) {
                if (!tf.isTemplateRowEmptyForInput()) {
                    tf.addTemplateRowToBody();
                }
            });

            var formData = new FormData(this);

            ajaxCall({
                url: "/Dashboard/ReservationDetail",
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                dataType: "json",
                success: function (data) {
                    removeExistingValidationError();
                    if (data.isSucceed != undefined && !data.isSucceed) {
                        showFluentValidationMessage(data.validationErrors, '#reservatioForm');
                        return;
                    }
                    showSuccessMessage(data.message, function () {
                        location.href = '/Booking';
                    })
                }
            });        });
    }

    addUserRow = function (RoomIndex, RoomDetailIndex) {
        var wrapperSelector = `#roomIndex_${RoomIndex}${RoomDetailIndex}`;
        var UserIndex = $(`${wrapperSelector} .roomUserCountClass`).length;

        ajaxCall({
            url: '/Dashboard/UserReservationDetail',
            type: 'GET',
            data: {
                RoomIndex: RoomIndex,
                RoomDetailIndex: RoomDetailIndex,
                UserIndex: UserIndex,
            },
            dataType: 'json',
            success: function (data) {
                $(wrapperSelector).append(data.data);
                const $newTable = $(`#tblUserFile_${RoomIndex}${RoomDetailIndex}${UserIndex}`);
                initializeTableForm($newTable);
            }
        });
    }

    function initializeTableForm($table) {
        const tableId = "#" + $table.attr("id");
        const roomIndex = $table[0].dataset.roomindex;
        const roomDetailIndex = $table[0].dataset.roomdetailindex;
        const userIndex = $table[0].dataset.userindex;
        const propertyPath = `RoomList[${roomIndex}].BookedRoomDetail[${roomDetailIndex}].UserList[${userIndex}].DocumentList`;

        // Clean up old tf if exists
        tableForms = tableForms.filter(tf => {
            if (tf.propertyPath === propertyPath) {
                tf.destroy();
                return false;
            }
            return true;
        });

        const tf = new tableForm(tableId, propertyPath, "AC");
        tf.propertyPath = propertyPath;
        tf.init();
        tableForms.push(tf);
    }

    function escapeForRegex(str) {
        return str.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
    }

    function destroyTableWithPrefix(parentPrefix) {
        tableForms.forEach(tf => {
            if (tf.propertyPath.startsWith(parentPrefix)) {
                tf.destroy();
            }
        });

        tableForms = tableForms.filter(tf => !tf.propertyPath.startsWith(parentPrefix));
    }

    removeUserRow = function (userRowId, parentPrefix, roomIndex, roomDetailIndex) {
        $(`#${userRowId}`).remove();

        const escapedPrefix = escapeForRegex(parentPrefix);
        const regex = new RegExp(escapedPrefix + "\\[\\d+\\]\\.");
        const rows = $(`.roomUserCountClass[data-prefix='${parentPrefix}']`);

        // Destroy all forms in this group before reindexing
        destroyTableWithPrefix(parentPrefix);

        rows.each(function (newIndex) {
            const $row = $(this);

            const newCardId = `cardRow_${roomIndex}${roomDetailIndex}${newIndex}`;
            const newFormPath = `${parentPrefix}[${newIndex}].DocumentList`;

            $row.attr("id", newCardId);
            $row.attr("data-userindex", newIndex);

            $row.find(".delete-btn").attr("onclick", `removeUserRow('${newCardId}', '${parentPrefix}', '${roomIndex}', '${roomDetailIndex}')`);

            $row.find("input, select, textarea, span, div.templateDesign").each(function () {
                const $el = $(this);
                const name = $el.attr("name");
                if (name) {
                    $el.attr("name", name.replace(regex, `${parentPrefix}[${newIndex}].`));
                    $el.attr("id", $el.attr("name"));
                }

                const validation = $el.attr("data-valmsg-for");
                if (validation) {
                    $el.attr("data-valmsg-for", validation.replace(regex, `${parentPrefix}[${newIndex}].`));
                }
            });

            // Reindex each table and reinitialize
            $row.find(".customTableFormClass").each(function () {
                const $table = $(this);
                const newTableId = `tblUserFile_${roomIndex}${roomDetailIndex}${newIndex}`;

                $table.attr("id", newTableId);
                $table.attr("data-roomindex", roomIndex);
                $table.attr("data-roomdetailindex", roomDetailIndex);
                $table.attr("data-userindex", newIndex);

                initializeTableForm($table);
            });
        });
    }

    this.init = function () {
        $(".customTableFormClass").each(function () {
            initializeTableForm($(this));
        });
        formSubmitHandler();
    }
};
