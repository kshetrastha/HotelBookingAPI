(function ($) {
    $.fn.roomTypeScheduler = function (options) {
        const settings = $.extend(
            {
                roomTypes: [],
                fetchData: null,
                onCellClick: null,
                onRangeSelect: null,
            },
            options
        );

        const container = this;
        let currentMonth = new Date();
        let data = {
            allotments: [],
            statusDates: [],
        };

        function formatDate(date) {
            return date.toISOString().split("T")[0];
        }

        function renderLegend() {
            var LegendHtml = `<div class="legend-bar">`
            data.statusDates.forEach((rt) => {
                LegendHtml += `<div class="legend-item"><span class="legend-box" style="background:#ef4444;"></span>${rt.label} </div>`
            });
            LegendHtml += `</div>`
            return LegendHtml;
        }

        function renderToolbar() {
            const label = currentMonth.toLocaleDateString(undefined, { month: "long", year: "numeric" });

            return `<div class="scheduler-toolbar">
                        <button class="toolbar-button btn btn-primary" id="btn-prev-month">←</button>
                            <span class="toolbar-title">${label}</span>
                        <button class="toolbar-button btn btn-primary" id="btn-next-month">→</button>
                    </div>`;
        }

        async function loadDataForMonth(month) {
            const start = new Date(month.getFullYear(), month.getMonth(), 1);
            const end = new Date(month.getFullYear(), month.getMonth() + 1, 0);

            const startDate = formatDate(start);
            const endDate = formatDate(end);

            if (typeof settings.fetchData === "function") {
                try {
                    const result = await settings.fetchData(startDate, endDate);
                    data.allotments = result.allotments || [];
                    data.statusDates = result.statusDates || [];
                } catch (err) {
                    console.error("Failed to fetch data:", err);
                }
            }
        }

        function buildGrid() {
            const { roomTypes } = settings;
            const { allotments, statusDates } = data;
            const daysInMonth = new Date(
                currentMonth.getFullYear(),
                currentMonth.getMonth() + 1,
                0
            ).getDate();

            let html = renderToolbar() + renderLegend();
            html += `<table class="room-type-scheduler-table"><thead><tr><th class="diagonal-header">
                                    <div class="corner-text top-right">Date</div>
                                    <div class="corner-text bottom-left">Room<br>Type</div>
                                  </th>`;
            for (let d = 1; d <= daysInMonth; d++) {
                const date = new Date(
                    currentMonth.getFullYear(),
                    currentMonth.getMonth(),
                    d
                );
                const dayName = date.toLocaleDateString("en-US", { weekday: "short" });
                html += `<th>${d}</br> ${dayName}</th>`;
            }

            html += `</tr></thead><tbody>`;

            roomTypes.forEach((rt) => {
                html += `<tr><td class="room-type-label">${rt.name}</td>`;
                for (let d = 1; d <= daysInMonth; d++) {
                    const dateObj = new Date(
                        currentMonth.getFullYear(),
                        currentMonth.getMonth(),
                        d
                    );
                    const dateStr = formatDate(dateObj);

                    const match = allotments.find(
                        (a) =>
                            a.roomTypeId.toLowerCase() === rt.id.toLowerCase() &&
                            a.date == dateStr
                    );
                    const value = match?.available ?? "-";

                    const status = statusDates.find(
                        (s) =>
                            s.roomTypeId.toLowerCase() === rt.id.toLowerCase() &&
                            s.date == dateStr
                    );
                    const isBlocked = status || value === 0 || value === "-" || value === null;
                    const dataVal = status ? status.label : value;

                    html += `<td class="allotment-cell ${isBlocked ? "blocked" : ""}" data-room-type="${rt.id}" data-alloment-id="${match ? match.id : ''}" data-date="${dateStr}" 
                        style="${status ? `background-color: ${status.color}; color: #fff; font-weight: 500; text-align: center;` : ""}">
                        <div>${dataVal}</div>`;
                    if (!isBlocked && match.allotments)
                        html += `<hr style = "margin: 0px 0;"> <div>${match.allotments}</div>`
                    html += `</td>`;
                }
                html += `</tr > `;
            });

            html += `</tbody ></table > `;
            container.html(html);
            attachHandlers();
        }

        function attachHandlers() {
            let dragStart = null;
            let dragEnd = null;

            $(".allotment-cell").on("click", function () {
                if ($(this).hasClass("blocked")) return;

                const roomTypeId = $(this).data("room-type");
                const allotmentId = $(this).data("alloment-id");
                const date = $(this).data("date");

                if (typeof settings.onCellClick === "function") {
                    settings.onCellClick(roomTypeId, date, allotmentId);
                }
            });

            $(".allotment-cell").on("mousedown", function (e) {
                if ($(this).hasClass("blocked")) return;
                dragStart = $(this).data("date");
                dragEnd = dragStart;
                $(".allotment-cell").removeClass("selected-range");
                $(this).addClass("selected-range");
                e.preventDefault();
            });

            $(".allotment-cell").on("mouseover", function () {
                if (!dragStart || $(this).hasClass("blocked")) return;
                dragEnd = $(this).data("date");
                const roomType = $(this).data("room-type");

                const start = new Date(dragStart);
                const end = new Date(dragEnd);

                $(".allotment-cell").removeClass("selected-range");

                $(".allotment-cell").each(function () {
                    const $cell = $(this);
                    const cellDate = new Date($cell.data("date"));
                    if ($cell.data("room-type") === roomType && !$(this).hasClass("blocked")
                        && ((cellDate >= start && cellDate <= end) || (cellDate >= end && cellDate <= start))) {
                        $cell.addClass("selected-range");
                    }
                });
            });

            $(document).on("mouseup", function () {
                if (dragStart && dragEnd) {
                    const selectedCells = $(".selected-range");
                    const dates = selectedCells.map(function () {
                        return $(this).data("date");
                    }).get().sort();
                    const allotmentIds = selectedCells.map(function () {
                        return $(this).data("alloment-id");
                    }).get().sort();

                    const roomType = selectedCells.first().data("room-type");

                    if (dates.length > 0 && typeof settings.onRangeSelect === "function") {
                        settings.onRangeSelect({
                            roomTypeId: roomType,
                            startDate: dates[0],
                            endDate: dates[dates.length - 1],
                            dates,
                            allotmentIds,
                        });
                    }
                }

                dragStart = null;
                dragEnd = null;
            });

            $("#btn-prev-month").on("click", async () => {
                currentMonth.setMonth(currentMonth.getMonth() - 1);
                await loadDataForMonth(currentMonth);
                buildGrid();
            });

            $("#btn-next-month").on("click", async () => {
                currentMonth.setMonth(currentMonth.getMonth() + 1);
                await loadDataForMonth(currentMonth);
                buildGrid();
            });
        }

        (async function () {
            await loadDataForMonth(currentMonth);
            buildGrid();
        })();

        return this;
    };
})(jQuery);
