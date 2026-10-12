/**
 * Hotel Scheduler - jQuery Plugin
 * A comprehensive hotel reservation system for room management
 */

(function ($) {
    // Plugin definition
    $.fn.hotelScheduler = function (options) {
        // Default configuration
        const defaults = {
            views: ["day", "week", "month"],
            defaultView: "week",
            // Custom form views for create and update operations
            formViews: {
                create: null, // Custom HTML function for create form
                update: null, // Custom HTML function for update form
            },
            startSelector: "",
            endSelector: "",
            roomSelector: "",
            statuses: [],
            // Custom callbacks for reservation operations (will be called when reservations are created/updated/deleted)
            onReservationCreate: null, // Function(reservationData) => {}
            onReservationUpdate: null, // Function(id, reservationData) => {}
            onReservationDelete: null, // Function(id) => {}
            onReservationChange: null, // Function(id) => {}
            // Default context menu actions - can be overridden by the user
            contextMenuActions: [
                {
                    id: "edit",
                    label: "Edit",
                    condition: () => true, // Always show
                    callback: function (reservation, scheduler, handlers) {
                        // Use the exact same pattern as handleReservationClick for consistency
                        console.log(
                            "Using Edit action from context menu, calling handleReservationClick"
                        );
                        handlers.handleContextMenuEdit();
                    },
                },
            ],
            rooms: null,
            reservations: null,
            categories: null,
        };

        // Allow outside access to default settings
        $.fn.hotelScheduler.defaults = defaults;

        // Deep merge of complex objects for proper handling of nested properties
        function deepMerge(target, source) {
            const output = Object.assign({}, target);

            // Handle arrays specially - don't merge, replace completely if source has array
            if (Array.isArray(source)) {
                return [...source]; // Clone the source array
            }

            if (isObject(target) && isObject(source)) {
                Object.keys(source).forEach((key) => {
                    if (isObject(source[key])) {
                        if (!(key in target)) {
                            Object.assign(output, { [key]: source[key] });
                        } else {
                            output[key] = deepMerge(target[key], source[key]);
                        }
                    } else {
                        Object.assign(output, { [key]: source[key] });
                    }
                });
            }

            return output;
        }

        // Helper for deep merge
        function isObject(item) {
            return item && typeof item === "object" && !Array.isArray(item);
        }

        // Merge default settings with user provided options using deep merge
        const settings = deepMerge(defaults, options || {});

        // Update the global defaults to include all custom settings for consistency
        // This ensures context menu has access to ALL configuration
        $.fn.hotelScheduler.defaults = deepMerge(
            $.fn.hotelScheduler.defaults,
            options || {}
        );

        // Debug log settings to check if callbacks are properly provided
        console.log("Settings after merge:", {
            createCallback: typeof settings.onReservationCreate === "function",
            updateCallback: typeof settings.onReservationUpdate === "function",
            deleteCallback: typeof settings.onReservationDelete === "function",
            customActionsProvided:
                options && Array.isArray(options?.contextMenuActions),
        });

        // Process context menu actions from HTML options
        if (
            options &&
            options.contextMenuActions &&
            Array.isArray(options.contextMenuActions)
        ) {
            console.log(
                "Custom context menu actions found:",
                options.contextMenuActions.length
            );

            // Always get the default edit action only
            const defaultEditAction = defaults.contextMenuActions.find(
                (action) => action.id === "edit"
            );

            // Check if there's an edit action in custom actions
            const hasCustomEditAction = options.contextMenuActions.some(
                (action) => action.id === "edit"
            );

            // If there's a custom edit action, we need to update it to use our unified approach
            if (hasCustomEditAction) {
                // Find the custom edit action
                const updatedCustomActions = options.contextMenuActions.map(
                    (action) => {
                        if (action.id === "edit") {
                            // Replace its callback with our standardized one that uses handleReservationClick
                            return {
                                ...action,
                                callback: defaultEditAction.callback, // Use our standardized callback
                            };
                        }
                        return action;
                    }
                );

                // Use only the custom actions (with fixed edit action)
                settings.contextMenuActions = updatedCustomActions;

                // Also update the global defaults
                $.fn.hotelScheduler.defaults.contextMenuActions = updatedCustomActions;

                console.log("Using custom actions with standardized Edit action");
            } else {
                // Otherwise, add our default edit action to the custom ones
                settings.contextMenuActions = [
                    defaultEditAction,
                    ...options.contextMenuActions,
                ];

                // Also update the global defaults
                $.fn.hotelScheduler.defaults.contextMenuActions = [
                    defaultEditAction,
                    ...options.contextMenuActions,
                ];

                console.log("Using default Edit action with custom actions from HTML");
            }

            // Log the configuration with callbacks for debugging
            console.log(
                "Context menu actions set:",
                settings.contextMenuActions.map((action) => {
                    return {
                        id: action.id,
                        label: action.label,
                        hasCallback: typeof action.callback === "function",
                    };
                })
            );
        } else {
            console.log("No custom context menu actions found, using defaults");
        }

        // Ensure we have valid data
        if (!settings.rooms) {
            console.error("Hotel Scheduler: No data provided.");
            return this;
        }

        return this.each(function () {
            const $container = $(this);

            // Do not initialize the same element twice
            if ($container.data("hotelScheduler-initialized")) {
                return;
            }

            // Mark as initialized
            $container.data("hotelScheduler-initialized", true);

            //resize management
            let resizing = {
                isActive: false,
                reservationId: null,
                type: null,
                startX: 0,
                originalDate: null,
            };

            // State management
            const state = {
                rooms: [],
                categories: [],
                reservations: [],
                selectedRooms: [],
                selectedCategories: [],
                currentDate: new Date(),
                view: settings.defaultView,
                monthViewRoom: null,
                contextMenu: {
                    isOpen: false,
                    position: { x: 0, y: 0 },
                    reservation: null,
                },
                modal: {
                    isOpen: false,
                    isNew: true,
                    currentReservation: null,
                },
                // Drag and drop state
                dragging: false,
                dragData: null,
            };

            // DOM Elements
            const elements = {
                scheduler: $("#scheduler"),
                schedulerHeader: $("#scheduler-header"),
                schedulerToolbar: $("#scheduler-toolbar"),
                schedulerSidebar: $("#scheduler-sidebar"),
                schedulerGrid: $("#scheduler-grid"),
                reservationModal: $("#reservation-modal"),
                contextMenu: $("#context-menu"),
            };

            // Data Access Functions
            const dataStore = {
                // Get all rooms
                getRooms() {
                    return settings.rooms;
                },

                // Get all categories
                getCategories() {
                    return settings.categories;
                },

                // Get all reservations
                getReservations() {
                    return settings.reservations;
                },

                // Create a new reservation
                async createReservation(reservationData) {
                    // Generate a new ID
                    const newId =
                        Math.max(0, ...settings.reservations.map((r) => r.id)) + 1;

                    // Create new reservation with ID and timestamp
                    const newReservation = {
                        ...reservationData,
                        id: newId,
                        createdAt: new Date().toISOString().split("T")[0],
                    };

                    // Call custom onCreate handler if provided
                    if (
                        typeof $.fn.hotelScheduler.defaults.onReservationCreate ===
                        "function"
                    ) {
                        try {
                            $.fn.hotelScheduler.defaults.onReservationCreate(newReservation);
                        } catch (error) {
                            console.error("Error in onReservationCreate callback:", error);
                        }
                    }

                    // Add to data
                    settings.reservations.push(newReservation);
                    await handlers.refreshReservationsFromCallback();
                    return newReservation;
                },

                // Update an existing reservation
                async updateReservation(id, reservationData) {
                    // Find the reservation index
                    const index = settings.reservations.findIndex((r) => r.id == id);

                    if (index == -1) {
                        throw new Error(`Reservation with ID ${id} not found`);
                    }

                    // Update the reservation
                    const updatedReservation = {
                        ...settings.reservations[index],
                        ...reservationData,
                    };

                    // Call custom onUpdate handler if provided
                    if (
                        typeof $.fn.hotelScheduler.defaults.onReservationUpdate ===
                        "function"
                    ) {
                        try {
                            $.fn.hotelScheduler.defaults.onReservationUpdate(
                                id,
                                updatedReservation
                            );
                        } catch (error) {
                            console.error("Error in onReservationUpdate callback:", error);
                        }
                    }

                    // Replace in the array
                    settings.reservations[index] = updatedReservation;
                    await handlers.refreshReservationsFromCallback();
                    return updatedReservation;
                },

                // Delete a reservation
                async deleteReservation(id) {
                    // Find the reservation index
                    const index = settings.reservations.findIndex((r) => r.id === id);

                    if (index == -1) {
                        throw new Error(`Reservation with ID ${id} not found`);
                    }

                    // Call custom onDelete handler if provided
                    if (
                        typeof $.fn.hotelScheduler.defaults.onReservationDelete ===
                        "function"
                    ) {
                        try {
                            $.fn.hotelScheduler.defaults.onReservationDelete(id);
                        } catch (error) {
                            console.error("Error in onReservationDelete callback:", error);
                        }
                    }

                    // Remove from array
                    settings.reservations.splice(index, 1);
                    await handlers.refreshReservationsFromCallback();

                    return { success: true };
                },
            };

            // Utility Functions
            const utils = {
                // Format date as YYYY-MM-DD
                formatDate(date) {
                    const year = date.getFullYear();
                    const month = String(date.getMonth() + 1).padStart(2, "0");
                    const day = String(date.getDate()).padStart(2, "0");
                    return `${year}-${month}-${day}`;
                },

                // Parse YYYY-MM-DD to Date object
                parseDate(dateString) {
                    if (!dateString) return new Date();
                    return new Date(dateString);
                },

                // Format time as HH:MM
                formatTime(hour, minute = 0) {
                    return `${String(hour).padStart(2, "0")}:${String(minute).padStart(
                        2,
                        "0"
                    )}`;
                },

                // Get array of dates for current view (day, week, month, custom)
                getDaysInView(date, view) {
                    const result = [];
                    const currentDate = new Date(date);

                    if (view === "day") {
                        result.push(new Date(currentDate));
                    } else if (view === "week") {
                        // Get start of week (Sunday)
                        const dayOfWeek = currentDate.getDay();
                        const diff = currentDate.getDate() - dayOfWeek;
                        const startOfWeek = new Date(currentDate);
                        startOfWeek.setDate(diff);

                        // Add 7 days to the array
                        for (let i = 0; i < 7; i++) {
                            const day = new Date(startOfWeek);
                            day.setDate(startOfWeek.getDate() + i);
                            result.push(day);
                        }
                    } else if (view === "month") {
                        // Get first day of month
                        const firstDayOfMonth = new Date(
                            currentDate.getFullYear(),
                            currentDate.getMonth(),
                            1
                        );

                        // Get last day of month
                        const lastDayOfMonth = new Date(
                            currentDate.getFullYear(),
                            currentDate.getMonth() + 1,
                            0
                        );

                        // Add all days of current month
                        for (let i = 1; i <= lastDayOfMonth.getDate(); i++) {
                            const day = new Date(
                                currentDate.getFullYear(),
                                currentDate.getMonth(),
                                i
                            );
                            result.push(day);
                        }
                    } else if (view === "custom") {
                        // Use the custom view configuration
                        const customDays = settings.customView.days || 3; // Default to 3 days if not set

                        // Start from current date and add the specified number of days
                        for (let i = 0; i < customDays; i++) {
                            const day = new Date(currentDate);
                            day.setDate(currentDate.getDate() + i);
                            result.push(day);
                        }
                    }

                    return result;
                },

                // Format date range for display in header
                formatDateRange(start, end, view) {
                    const options = { year: "numeric", month: "short", day: "numeric" };

                    if (view === "day") {
                        return start.toLocaleDateString(undefined, options);
                    }

                    if (
                        start.getMonth() === end.getMonth() &&
                        start.getFullYear() === end.getFullYear()
                    ) {
                        return `${start.toLocaleDateString(undefined, {
                            day: "numeric",
                        })} - ${end.toLocaleDateString(undefined, options)}`;
                    }

                    return `${start.toLocaleDateString(
                        undefined,
                        options
                    )} - ${end.toLocaleDateString(undefined, options)}`;
                },

                // Check if a date is a weekend (Saturday or Sunday)
                isWeekend(date) {
                    const day = date.getDay();
                    return day === 0 || day === 6; // 0 is Sunday, 6 is Saturday
                },

                // Check if a date is today
                isToday(date) {
                    const today = new Date();
                    return (
                        date.getDate() === today.getDate() &&
                        date.getMonth() === today.getMonth() &&
                        date.getFullYear() === today.getFullYear()
                    );
                },

                // Check if a reservation is active on a specific day
                isReservationActiveOnDay(reservation, day) {
                    const checkInDate = new Date(reservation.checkInDate);
                    checkInDate.setHours(0, 0, 0, 0);

                    const checkOutDate = new Date(reservation.checkOutDate);
                    checkOutDate.setHours(0, 0, 0, 0);

                    const currentDay = new Date(day);
                    currentDay.setHours(0, 0, 0, 0);

                    return currentDay >= checkInDate && currentDay < checkOutDate;
                },

                // Calculate duration of stay in days
                getDurationInDays(checkInDate, checkOutDate) {
                    const start = new Date(checkInDate);
                    const end = new Date(checkOutDate);
                    const diffTime = Math.abs(end - start);
                    return Math.ceil(diffTime / (1000 * 60 * 60 * 24));
                },

                // Get color for reservation status
                getStatusColor(status) {
                    const statusObj = $.fn.hotelScheduler.defaults.statuses.find(
                        (s) => s.value === status.toLowerCase()
                    );
                    return statusObj ? statusObj.color : "#6b7280"; // Default gray
                },

                // Get background color for reservation based on category
                getCategoryColor(categoryId) {
                    const category = state.categories.find((c) => c.id === categoryId);
                    return category ? category.color : "#3b82f6"; // Default blue
                },

                // Generate lighter version of a color for background
                lightenColor(color, percent) {
                    const num = parseInt(color.replace("#", ""), 16);
                    const amt = Math.round(2.55 * percent);
                    const R = (num >> 16) + amt;
                    const G = ((num >> 8) & 0x00ff) + amt;
                    const B = (num & 0x0000ff) + amt;

                    return (
                        "#" +
                        (
                            0x1000000 +
                            (R < 255 ? (R < 1 ? 0 : R) : 255) * 0x10000 +
                            (G < 255 ? (G < 1 ? 0 : G) : 255) * 0x100 +
                            (B < 255 ? (B < 1 ? 0 : B) : 255)
                        )
                            .toString(16)
                            .slice(1)
                    );
                },

                // Darken color for borders
                darkenColor(color, percent) {
                    return this.lightenColor(color, -percent);
                },
            };

            // Rendering Functions
            const renderer = {
                // Render the entire scheduler
                renderScheduler() {
                    this.renderHeader();
                    this.renderToolbar();
                    this.renderSidebar();
                    this.renderGrid();
                    this.renderReservationModal();
                    this.renderContextMenu();
                },

                // Render the scheduler header
                renderHeader() {
                    const html = `
  <div class="scheduler-header">
    <h1 class="scheduler-title">Hotel Scheduler</h1>
    <div class="action-buttons">
      <button id="btn-new-reservation" class="button button-primary">
        New Reservation
      </button>
    </div>
  </div>
`;

                    elements.schedulerHeader.html(html);

                    // Attach event listeners
                    $("#btn-new-reservation").on("click", function () {
                        handlers.handleNewReservation();
                    });

                    $("#btn-save-changes").on("click", function () {
                        handlers.handleSaveChanges();
                    });
                },

                // Render the scheduler toolbar
                renderToolbar() {
                    const days = utils.getDaysInView(state.currentDate, state.view);
                    const startDate = days[0];
                    const endDate = days[days.length - 1];
                    const dateRangeText = utils.formatDateRange(
                        startDate,
                        endDate,
                        state.view
                    );

                    const html = `
  <div class="scheduler-toolbar">
    <div class="toolbar-section">
      <button id="btn-prev" class="toolbar-button icon-button">
        <span class="material-icons">	< </span>
      </button>
      <button id="btn-next" class="toolbar-button icon-button">
        <span class="material-icons">	> </span>
      </button>
      <button id="btn-today" class="toolbar-button">
        Today
      </button>
      <span id="date-range" class="toolbar-title">${dateRangeText}</span>
    </div>

    <div class="toolbar-section">
      ${settings.views
                            .map(
                                (view) => `
          <button 
            id="btn-view-${view}" 
            class="toolbar-button ${view === state.view ? "toolbar-button-active" : ""
                                    }">
            ${view.charAt(0).toUpperCase() + view.slice(1)}
          </button>
        `
                            )
                            .join("")}
    </div>
  </div>
`;

                    elements.schedulerToolbar.html(html);

                    // Attach event listeners
                    $("#btn-prev").on("click", function () {
                        handlers.handlePreviousPeriod();
                    });

                    $("#btn-next").on("click", function () {
                        handlers.handleNextPeriod();
                    });

                    $("#btn-today").on("click", function () {
                        handlers.handleToday();
                    });

                    settings.views.forEach((view) => {
                        $(`#btn-view-${view}`).on("click", function () {
                            handlers.handleViewChange(view);
                        });
                    });
                },

                // Render the scheduler sidebar
                renderSidebar() {
                    // Get unique room types
                    const roomTypes = [
                        ...new Set(state.rooms.map((room) => room.roomType)),
                    ];

                    const html = `
    <div class="sidebar-container">
      <div class="sidebar-section">
        <h3 class="sidebar-heading">Room Types</h3>
        <div class="checkbox-group">
          ${roomTypes
                            .map((type) => {
                                return `
                <label class="checkbox-item">
                  <input 
                    type="checkbox" 
                    class="room-type-checkbox"
                    value="${type}"
                    ${state.selectedRoomTypes?.includes(type) ? "checked" : ""}
                  />
                  ${type}
                </label>
              `;
                            })
                            .join("")}
        </div>
      </div>

      <div class="sidebar-section">
        <h3 class="sidebar-heading">Guest Categories</h3>
        <div class="checkbox-group">
          ${state.categories
                            .map((category) => {
                                return `
                <label class="checkbox-item">
                  <input 
                    type="checkbox" 
                    class="category-checkbox"
                    value="${category.id}"
                    ${state.selectedCategories.includes(category.id)
                                        ? "checked"
                                        : ""
                                    }
                  />
                  <span class="checkbox-color" style="background-color: ${category.color
                                    };"></span>
                  ${category.name}
                </label>
              `;
                            })
                            .join("")}
        </div>
      </div>
    </div>
  `;

                    elements.schedulerSidebar.html(html);

                    // Room type checkbox handler
                    $(".room-type-checkbox").on("change", function () {
                        const checkedTypes = $(".room-type-checkbox:checked")
                            .map(function () {
                                return $(this).val();
                            })
                            .get();

                        state.selectedRoomTypes = checkedTypes;

                        // Filter rooms to only selected types
                        state.selectedRooms = state.rooms
                            .filter((r) => checkedTypes.includes(r.roomType))
                            .map((r) => r.id);

                        renderer.renderGrid();
                    });

                    // Category checkbox handler
                    $(".category-checkbox").on("change", function () {
                        const checkedCategories = $(".category-checkbox:checked")
                            .map(function () {
                                return $(this).val();
                            })
                            .get();

                        state.selectedCategories = checkedCategories;
                        renderer.renderGrid();
                    });
                },

                // Render the scheduler grid - unified method for all view types
                renderGrid() {
                    // Clear any existing reservations first to prevent old ones from showing
                    $(".reservation").remove();

                    const displayDays = utils.getDaysInView(
                        state.currentDate,
                        state.view
                    );

                    const htmlContent = `
   <div class="grid-container">
      <table class="scheduler-table">
                <thead>
                  <tr>
            <th class="room-header">Rooms</th>
                    ${displayDays
                            .map((day) => {
                                const isToday = utils.isToday(day);
                                const isWeekend = utils.isWeekend(day);
                                return `
                  <th class="day-header ${isToday ? "is-today" : ""} ${isWeekend ? "is-weekend" : ""
                                    }">
                    <div class="day-name">${day.toLocaleDateString(undefined, {
                                        weekday: "short",
                                    })}</div>
                    <div class="day-number">${day.getDate()}</div>
                  </th>
                `;
                            })
                            .join("")}
                  </tr>
                </thead>
                <tbody>
                  ${(() => {
                            // Group rooms by type
                            const groupedRooms = {};
                            state.selectedRooms.forEach((roomId) => {
                                const room = state.rooms.find((r) => r.id == roomId);
                                if (room) {
                                    if (!groupedRooms[room.roomType])
                                        groupedRooms[room.roomType] = [];
                                    groupedRooms[room.roomType].push(room);
                                }
                            });

                            // Render group headers and rooms
                            return Object.entries(groupedRooms)
                                .map(([roomType, rooms], groupIndex) => {
                                    const groupId = `group-${groupIndex}`;

                                    const headerRow = ` <tr class="room-group-header" data-group="${groupId}">
                        <td colspan="${displayDays.length + 1}">
                        <span class="group-toggle-icon">&#9660;</span> ${roomType}
                        </td>
                        </tr>`;

                                    const roomRows = rooms
                                        .map((room) => {
                                            return `
                        <tr class="room-row group-room ${groupId}" data-room-id="${room.id
                                                }">
                          <td class="room-info">
                            <div class="room-number">${room.roomNumber}</div>
                            <div class="room-type">${room.roomType}</div>
                          </td>
                          ${displayDays
                                                    .map((day) => {
                                                        const isToday = utils.isToday(day);
                                                        const isWeekend = utils.isWeekend(day);
                                                        return `
                                <td class="day-cell ${isToday ? "is-today" : ""
                                                            } ${isWeekend ? "is-weekend" : ""}" 
                                    data-date="${utils.formatDate(day)}"
                                    data-room-id="${room.id}">
                                </td>
                              `;
                                                    })
                                                    .join("")}
                        </tr>
                      `;
                                        })
                                        .join("");

                                    return headerRow + roomRows;
                                })
                                .join("");
                        })()}
                </tbody>
              </table>
            </div>
          `;

                    elements.schedulerGrid.html(htmlContent);

                    // Toggle group visibility
                    $(".room-group-header").on("click", function () {
                        const groupId = $(this).data("group");
                        $(`.${groupId}`).toggle();
                        const icon = $(this).find(".group-toggle-icon");
                        icon.html(
                            icon.html() === "▼" || icon.html() === "&#9660;"
                                ? "&#9654;"
                                : "&#9660;"
                        );
                    });

                    // Reservation click/drag setup
                    $(".day-cell").on("click", function () {
                        const roomId = parseInt($(this).data("room-id"), 10);
                        const date = $(this).data("date");
                        handlers.handleTimeSlotClick(utils.parseDate(date), roomId);
                    });

                    $(".day-cell").each(function () {
                        const $cell = $(this);
                        $cell.on("dragover", function (e) {
                            e.preventDefault();
                            $(this).addClass("drag-over");
                        });
                        $cell.on("dragleave", function () {
                            $(this).removeClass("drag-over");
                        });
                        $cell.on("drop", function (e) {
                            e.preventDefault();
                            $(this).removeClass("drag-over");
                            state.dragging = false;
                            const reservationId = parseInt(
                                e.originalEvent.dataTransfer.getData("text/plain"),
                                10
                            );
                            const targetRoomId = parseInt($(this).data("room-id"), 10);
                            const targetDate = $(this).data("date");

                            // Find the dragged reservation
                            const reservation = state.reservations.find(
                                (r) => r.id === reservationId
                            );
                            if (!reservation || !state.dragData) return;

                            // Calculate new dates
                            const duration = state.dragData.duration;
                            const newCheckInDate = targetDate;

                            // Create new checkout date based on the original duration
                            const newCheckOutDateObj = new Date(newCheckInDate);
                            newCheckOutDateObj.setDate(
                                newCheckOutDateObj.getDate() + duration
                            );
                            const newCheckOutDate = utils.formatDate(newCheckOutDateObj);

                            // Prevent no-change drag
                            if (
                                state.dragData.originalRoomId == targetRoomId &&
                                state.dragData.originalCheckInDate == newCheckInDate
                            )
                                return;

                            // Overlap check
                            const hasOverlap = state.reservations.some(
                                (r) =>
                                    r.id !== reservationId &&
                                    r.roomId == targetRoomId &&
                                    new Date(r.checkInDate) < newCheckOutDateObj &&
                                    new Date(r.checkOutDate) > new Date(newCheckInDate)
                            );
                            if (hasOverlap)
                                return alert("Room already booked for selected dates.");

                            if (
                                !confirm(
                                    `Move reservation for ${reservation.guestName} to room ${targetRoomId} from ${newCheckInDate} to ${newCheckOutDate}?`
                                )
                            ) {
                                return;
                            }

                            try {
                                // Update the reservation with new room and dates
                                dataStore.updateReservation(reservationId, {
                                    roomId: targetRoomId,
                                    checkInDate: newCheckInDate,
                                    checkOutDate: newCheckOutDate,
                                });

                                // Refresh state and redraw grid
                                state.reservations = dataStore.getReservations();

                                // Clear all reservations from the DOM
                                $(".reservation-wrapper").remove();

                                // Re-render the
                                renderer.renderReservationsOnGrid(displayDays);

                                // Show confirmation
                                alert(
                                    `Reservation for ${reservation.guestName} has been moved successfully.`
                                );
                            } catch (error) {
                                console.error(
                                    "Error updating reservation during drag & drop:",
                                    error
                                );
                                alert(`Error moving reservation: ${error.message}`);
                            }
                        });
                    });

                    // Render reservations again after grid setup
                    this.renderReservationsOnGrid(displayDays);
                },

                // Render reservations on the grid
                renderReservationsOnGrid(displayDays) {
                    console.log("Rendering reservations on grid...");

                    $(".reservation-wrapper").remove();
                    // const filteredReservations = state.reservations;
                    const filteredReservations = state.reservations.filter(
                        (r) =>
                            state.selectedCategories.length == 0 ||
                            state.selectedCategories.includes(r.categoryId)
                    );
                    filteredReservations.forEach((reservation) => {
                        const $roomRow = $(
                            `.room-row[data-room-id="${reservation.roomId}"]`
                        );
                        if (!$roomRow.length) return;

                        const checkInDate = new Date(reservation.checkInDate);
                        checkInDate.setHours(0, 0, 0, 0);
                        const checkOutDate = new Date(reservation.checkOutDate);
                        checkOutDate.setHours(0, 0, 0, 0);

                        const firstDay = new Date(displayDays[0]);
                        const lastDay = new Date(displayDays[displayDays.length - 1]);
                        if (checkOutDate <= firstDay || checkInDate > lastDay) return;

                        let startDayIndex = displayDays.findIndex(
                            (day) =>
                                new Date(day).toDateString() === checkInDate.toDateString()
                        );
                        if (startDayIndex == -1) startDayIndex = 0;

                        let visibleDays = 0;
                        for (let i = startDayIndex; i < displayDays.length; i++) {
                            const day = new Date(displayDays[i]);
                            if (day < checkOutDate) visibleDays++;
                        }
                        visibleDays = Math.max(visibleDays, 1);

                        const categoryColor = utils.getCategoryColor(
                            reservation.categoryId
                        );
                        const statusColor = utils.getStatusColor(reservation.status);
                        const bgColor = utils.lightenColor(categoryColor, 50);

                        const $firstDayCell = $roomRow.find(".day-cell").eq(startDayIndex);
                        if (!$firstDayCell.length) return;

                        const cellWidth = $firstDayCell.outerWidth() || 35;
                        const totalWidth = cellWidth * visibleDays - 4;

                        const $wrapper = $('<div class="reservation-wrapper"></div>').css({
                            position: "absolute",
                            top: "1px",
                            left: "0",
                            right: "0",
                            bottom: "1px",
                            "z-index": "5",
                            width: "100%",
                            height: "calc(100% - 2px)",
                        });

                        const $reservation = $(`
              <div 
                class="reservation hover:shadow-sm cursor-move relative"
                style="
                  position: absolute;
                  top: 0;
                  left: 0;
                  height: 100%;
                  background-color: ${bgColor};
                  border-left: 3px solid ${statusColor};
                  z-index: 10;
                  width: ${totalWidth}px;
                "
                data-reservation-id="${reservation.id}"
                draggable="true"
              >
        <div class="resize-handle right-handle"></div>
        
                     <div class="reservation-content">
          <div class="reservation-name">${reservation.guestName}</div>
          <div class="reservation-meta">
          <div class="d-flex-scheduler">
            <span class="dot" style="background-color: ${statusColor};"></span>
            <span>${reservation.status}</span>
            </div>
                      <div class="d-flex-scheduler">

            <span>&nbsp;•&nbsp;</span>
            <span>${utils.getDurationInDays(
                            reservation.checkInDate,
                            reservation.checkOutDate
                        )} nights</span>
          </div>
          
        </div>
      </div>
            `);

                        $wrapper.append($reservation);
                        $firstDayCell.append($wrapper);

                        // Click handlers
                        $reservation.on("click", function (e) {
                            e.stopPropagation();
                            if (state.dragging) return;

                            const reservationId = parseInt(
                                $(this).data("reservation-id"),
                                10
                            );
                            const resObj = state.reservations.find(
                                (r) => r.id == reservationId
                            );
                            if (resObj) handlers.handleReservationClick(resObj);
                        });

                        $reservation.on("contextmenu", function (e) {
                            e.preventDefault();
                            e.stopPropagation();
                            const reservationId = parseInt(
                                $(this).data("reservation-id"),
                                10
                            );
                            const resObj = state.reservations.find(
                                (r) => r.id == reservationId
                            );
                            if (resObj) handlers.handleReservationContextMenu(resObj, e);
                        });

                        // 🧠 Drag to Move
                        $reservation.on("dragstart", function (e) {
                            if (resizing.isActive) {
                                e.preventDefault();
                                return;
                            }

                            state.dragging = true;
                            const resId = parseInt($(this).data("reservation-id"), 10);
                            const resObj = state.reservations.find((r) => r.id == resId);
                            if (!resObj) return;

                            e.originalEvent.dataTransfer.setData("text/plain", resId);
                            $(this).addClass("opacity-50");

                            state.dragData = {
                                reservationId: resId,
                                originalRoomId: resObj.roomId,
                                originalCheckInDate: resObj.checkInDate,
                                originalCheckOutDate: resObj.checkOutDate,
                                duration: utils.getDurationInDays(
                                    resObj.checkInDate,
                                    resObj.checkOutDate
                                ),
                            };
                        });

                        $reservation.on("dragend", function () {
                            setTimeout(() => {
                                state.dragging = false;
                            }, 100); // delay ensures click doesn't happen during drop
                            $(this).removeClass("opacity-50");
                        });

                        $reservation.find(".right-handle").on("mousedown", function (e) {
                            e.stopPropagation();
                            handlers.startResizing(reservation.id, "end", e);
                        });
                    });
                },

                // Render reservation modal
                renderReservationModal() {
                    if (!state.modal.isOpen) {
                        elements.reservationModal.empty();
                        return;
                    }

                    const reservation = state.modal.currentReservation || {};
                    const isNew = state.modal.isNew;

                    // Check if we should use a custom form view
                    const customFormRenderer = isNew
                        ? $.fn.hotelScheduler.defaults.formViews?.create
                        : $.fn.hotelScheduler.defaults.formViews?.update;

                    // If a custom form renderer is provided, use it
                    if (typeof customFormRenderer === "function") {
                        try {
                            // Prepare data to pass to the custom form renderer
                            const formData = {
                                reservation, // Current reservation data
                                isNew, // Whether this is a new reservation
                                rooms: state.rooms,
                                categories: state.categories,
                                statuses: $.fn.hotelScheduler.defaults.statuses,
                                utils, // Utility functions
                                // Core operations that the form might need to use
                                operations: {
                                    save: handlers.handleSaveReservation,
                                    cancel: handlers.handleCloseModal,
                                    delete: handlers.handleDeleteReservation,
                                    calculateTotal: handlers.handleCalculateTotalAmount,
                                },
                                // Plugin reference for advanced operations
                                scheduler: this,
                            };

                            // Call the custom form renderer with the prepared data
                            const customHtml = customFormRenderer(formData);

                            // Render the custom form HTML
                            elements.reservationModal.html(customHtml);

                            // We still need to attach event handlers - the custom form should include
                            // elements with these classes for the handlers to work
                            elements.reservationModal
                                .find(".close-modal, .cancel-modal")
                                .on("click", handlers.handleCloseModal);
                            elements.reservationModal
                                .find("#reservation-form")
                                .on("submit", handlers.handleSaveReservation);
                            elements.reservationModal
                                .find("#delete-reservation")
                                .on("click", handlers.handleDeleteReservation);
                            elements.reservationModal
                                .find(".calculate-amount")
                                .on("click", handlers.handleCalculateTotalAmount);

                            console.log(
                                `Using custom ${isNew ? "create" : "update"} form view`
                            );
                            return;
                        } catch (error) {
                            // If the custom renderer fails, log the error and fall back to default form
                            console.error(
                                `Error rendering custom ${isNew ? "create" : "update"} form:`,
                                error
                            );
                        }
                    }

                    elements.reservationModal.html(html);

                    // Attach event listeners
                    $(".close-modal, #cancel-modal").on("click", function () {
                        handlers.handleCloseModal();
                    });

                    $("#save-reservation").on("click", function () {
                        handlers.handleSaveReservation();
                    });

                    $("#delete-reservation").on("click", function () {
                        handlers.handleDeleteReservation();
                    });

                    // Calculate total amount when dates or room changes
                    $(`${$.fn.hotelScheduler.defaults.startSelector} ${$.fn.hotelScheduler.defaults.endSelector}
            ${$.fn.hotelScheduler.defaults.roomSelector}`).on(
                        "change",
                        function () {
                            handlers.handleCalculateTotalAmount();
                        }
                    );

                    // Initial calculation if values are present
                    if (
                        reservation.roomId &&
                        reservation.checkInDate &&
                        reservation.checkOutDate
                    )
                        handlers.handleCalculateTotalAmount();
                },

                // Render context menu with more detailed information
                renderContextMenu() {
                    if (!state.contextMenu.isOpen) {
                        elements.contextMenu.empty();
                        return;
                    }

                    const reservation = state.contextMenu.reservation;
                    if (!reservation) return;

                    // Find room information
                    const room =
                        state.rooms.find((r) => r.id == reservation.roomId) || {};
                    // Find category information
                    const category =
                        state.categories.find((c) => c.id == reservation.categoryId) || {};

                    const duration = utils.getDurationInDays(
                        reservation.checkInDate,
                        reservation.checkOutDate
                    );
                    const position = state.contextMenu.position;

                    // Determine width and position of context menu to ensure it's visible
                    let menuPosX = position.x;
                    let menuPosY = position.y;

                    // Get browser viewport dimensions
                    const viewportWidth =
                        window.innerWidth || document.documentElement.clientWidth;
                    const viewportHeight =
                        window.innerHeight || document.documentElement.clientHeight;

                    // Minimum width of our context menu
                    const menuWidth = 280;
                    const menuHeight = 350; // Approximate height

                    // Check if menu would go off right edge of screen
                    if (menuPosX + menuWidth > viewportWidth) {
                        menuPosX = viewportWidth - menuWidth - 10; // 10px padding
                    }

                    // Check if menu would go off bottom of screen
                    if (menuPosY + menuHeight > viewportHeight) {
                        menuPosY = viewportHeight - menuHeight - 10; // 10px padding
                    }

                    // Get actions from the updated global defaults that include all custom settings
                    // This takes advantage of the fact that we've already updated $.fn.hotelScheduler.defaults
                    // with the properly merged context menu actions

                    // Get default edit action from global defaults
                    const defaultEditAction =
                        $.fn.hotelScheduler.defaults.contextMenuActions.find(
                            (action) => action.id === "edit"
                        );

                    // Get any custom actions from the global defaults
                    const customActions =
                        $.fn.hotelScheduler.defaults.contextMenuActions.filter(
                            (action) =>
                                action.id !== "edit" &&
                                !defaults.contextMenuActions.some(
                                    (defaultAction) =>
                                        defaultAction.id === action.id &&
                                        defaultAction.id !== "edit"
                                )
                        );

                    // Combine default edit action with custom actions
                    // This ensures we ONLY have the edit action plus any custom actions
                    const combinedActions = defaultEditAction
                        ? [defaultEditAction, ...customActions]
                        : customActions;

                    // Get filtered actions based on current reservation
                    const actionsToShow = combinedActions
                        .filter((action) => {
                            if (typeof action.condition === "function") {
                                return action.condition(reservation);
                            }
                            return action.condition === undefined || !!action.condition;
                        })
                        .map((action, index) => {
                            const className = action.className
                                ? `context-menu-item ${action.className}`
                                : "context-menu-item";

                            return `
      <button class="${className}" id="context-${action.id}" 
              data-callback-index="${index}"> ${action.label}
      </button>
    `;
                        })
                        .join("");

                    const html = `
                        <div class="context-menu" 
                            style="top: ${menuPosY}px; left: ${menuPosX}px; min-width: ${menuWidth}px;">
                          <div class="context-menu-header">
                            ${reservation.guestName}
                          </div>

                          <div class="context-menu-details">
                            <div class="details-row">
                              <span>Room:</span>
                              <span class="value">${room.roomNumber} (${room.roomType
                        })</span>
                            </div>
                            <div class="details-row">
                              <span>Dates:</span>
                              <span class="value">${new Date(
                            reservation.checkInDate
                        ).toLocaleDateString()} - ${new Date(
                            reservation.checkOutDate
                        ).toLocaleDateString()}</span>
                            </div>
                            <div class="details-row">
                              <span>Duration:</span>
                              <span class="value">${duration} nights</span>
                            </div>
                            <div class="details-row">
                              <span>Status:</span>
                              <span class="value capitalize">${reservation.status
                        }</span>
                            </div>
                            <div class="details-row">
                              <span>Category:</span>
                              <span class="value">${category.name || "N/A"
                        }</span>
                            </div>
                          </div>

                          <div class="context-menu-items">
                            ${actionsToShow}
                          </div>
                        </div>
                      `;

                    elements.contextMenu.html(html);

                    // IMPORTANT: Completely remove ALL previous click handlers
                    elements.contextMenu.find(".context-menu-item").off();

                    // Now directly bind new handlers to each button
                    // Use id attribute instead of data-attribute to match actions
                    elements.contextMenu.find('[id^="context-"]').each(function () {
                        const $button = $(this);
                        const actionId = $button.attr("id").replace("context-", "");

                        console.log("Setting up handler for button:", actionId);

                        // Find the matching action by ID from our combinedActions
                        // This ensures we're using the same set of actions for display and handlers
                        const action = combinedActions.find((a) => a.id === actionId);

                        if (!action) {
                            console.warn("No matching action found for:", actionId);
                            return;
                        }

                        // Use one() to ensure handler runs exactly once
                        $button.one("click.contextMenuAction", function (e) {
                            e.preventDefault();
                            e.stopPropagation();

                            console.log("Button clicked:", actionId);

                            // Check if we have a callback function or an action string
                            if (typeof action.callback === "function") {
                                try {
                                    console.log("Executing callback for action by ID:", actionId);
                                    action.callback(reservation, publicApi, handlers);
                                } catch (error) {
                                    console.error("Error executing callback:", error);
                                    alert("Error: " + error.message);
                                }
                            } else if (
                                typeof action.action === "string" &&
                                typeof handlers[action.action] === "function"
                            ) {
                                try {
                                    console.log(
                                        "Executing action handler for action by ID:",
                                        actionId
                                    );
                                    handlers[action.action](reservation);
                                } catch (error) {
                                    console.error("Error executing action handler:", error);
                                    alert("Error: " + error.message);
                                }
                            } else {
                                console.warn(
                                    "No callback or valid action handler for action:",
                                    actionId
                                );
                            }

                            // Always hide the context menu after action
                            handlers.handleHideContextMenu();
                        });
                    });
                },
            };

            // Event Handlers
            const handlers = {
                async refreshReservationsFromCallback() {
                    if (typeof settings.onReservationChange === "function") {
                        try {
                            const newReservations = await settings.onReservationChange();
                            if (Array.isArray(newReservations)) {
                                state.reservations = newReservations;
                                renderer.renderGrid();
                            } else {
                                console.warn("onReservationChange did not return an array.");
                            }
                        } catch (err) {
                            state.reservations = reservations;
                            renderer.renderGrid();
                            console.error("Failed to refresh reservations:", err);
                        }
                    } else {
                        state.reservations = reservations;
                        renderer.renderGrid();
                    }
                },
                // Previous period button click
                handlePreviousPeriod() {
                    const date = new Date(state.currentDate);

                    if (state.view === "day") {
                        date.setDate(date.getDate() - 1);
                    } else if (state.view === "week") {
                        date.setDate(date.getDate() - 7);
                    } else if (state.view === "month") {
                        date.setMonth(date.getMonth() - 1);
                    }

                    state.currentDate = date;
                    renderer.renderToolbar();
                    renderer.renderGrid();
                },

                // Next period button click
                handleNextPeriod() {
                    const date = new Date(state.currentDate);

                    if (state.view === "day") {
                        date.setDate(date.getDate() + 1);
                    } else if (state.view === "week") {
                        date.setDate(date.getDate() + 7);
                    } else if (state.view === "month") {
                        date.setMonth(date.getMonth() + 1);
                    }

                    state.currentDate = date;
                    renderer.renderToolbar();
                    renderer.renderGrid();
                },

                // Today button click
                handleToday() {
                    state.currentDate = new Date();
                    renderer.renderToolbar();
                    renderer.renderGrid();
                },

                // View change button click
                handleViewChange(view) {
                    state.view = view;

                    // If switching to custom view, check for settings changes
                    if (view === "custom") {
                        console.log("Switching to custom view:", settings.customView);

                        // Show a message if no custom renderer is provided
                        if (typeof settings.customView.renderer !== "function") {
                            console.warn(
                                "No custom renderer provided. Will use standard grid layout."
                            );
                        }
                    }

                    renderer.renderToolbar();
                    renderer.renderGrid();
                },

                // Room checkbox toggle
                handleRoomToggle(roomId, isChecked) {
                    // First, remove all existing reservations to prevent old ones from showing
                    $(".reservation").remove();

                    if (isChecked) {
                        if (!state.selectedRooms.includes(roomId)) {
                            state.selectedRooms.push(roomId);
                        }
                    } else {
                        state.selectedRooms = state.selectedRooms.filter(
                            (id) => id !== roomId
                        );
                    }

                    // Completely render the grid again
                    renderer.renderGrid();
                },

                // Category checkbox toggle
                handleCategoryToggle(categoryId, isChecked) {
                    // First, remove all existing reservations to prevent old ones from showing
                    $(".reservation").remove();

                    if (isChecked) {
                        if (!state.selectedCategories.includes(categoryId)) {
                            state.selectedCategories.push(categoryId);
                        }
                    } else {
                        state.selectedCategories = state.selectedCategories.filter(
                            (id) => id !== categoryId
                        );
                    }

                    // Completely render the grid again
                    renderer.renderGrid();
                },

                // Time slot click (create new reservation)
                handleTimeSlotClick(day, roomId) {
                    // Calculate check-out date (next day)
                    const checkInDate = new Date(day);
                    const checkOutDate = new Date(checkInDate);
                    checkOutDate.setDate(checkOutDate.getDate() + 1);

                    // Create a new reservation template
                    const newReservation = {
                        roomId: roomId,
                        checkInDate: utils.formatDate(checkInDate),
                        checkOutDate: utils.formatDate(checkOutDate),
                        status: "pending",
                    };

                    // Open the modal
                    state.modal.isOpen = true;
                    state.modal.isNew = true;
                    state.modal.currentReservation = newReservation;

                    renderer.renderReservationModal();
                },

                // Reservation click (edit)
                handleReservationClick(reservation) {
                    // Fallback to default modal behavior
                    console.log(
                        "Using default edit modal for reservation:",
                        reservation.id
                    );

                    state.modal.isOpen = true;
                    state.modal.isNew = false;
                    state.modal.currentReservation = { ...reservation };
                    renderer.renderReservationModal();
                },

                // Reservation context menu
                handleReservationContextMenu(reservation, event) {
                    event.preventDefault();

                    // Close any open context menu first
                    if (state.contextMenu.isOpen) {
                        state.contextMenu.isOpen = false;
                        renderer.renderContextMenu();
                    }

                    // Open new context menu
                    state.contextMenu.isOpen = true;
                    state.contextMenu.position = { x: event.pageX, y: event.pageY };
                    state.contextMenu.reservation = reservation;

                    renderer.renderContextMenu();

                    // Close on click outside
                    $(document).one("click", function (e) {
                        if (!$(e.target).closest(".context-menu").length) {
                            handlers.handleHideContextMenu();
                        }
                    });
                },

                // New reservation button click
                handleNewReservation() {
                    // Fallback to default behavior
                    console.log("Using default creation modal");

                    // Set default values
                    const today = new Date(); // Use sample data date
                    const tomorrow = new Date();
                    tomorrow.setDate(today.getDate() + 1);

                    const newReservation = {
                        checkInDate: utils.formatDate(today),
                        checkOutDate: utils.formatDate(tomorrow),
                        status: "pending",
                        numberOfGuests: 1,
                    };

                    // If only one room is selected, use that
                    if (state.selectedRooms.length === 1) {
                        newReservation.roomId = state.selectedRooms[0];
                    }

                    // If only one category is selected, use that
                    if (state.selectedCategories.length === 1) {
                        newReservation.categoryId = state.selectedCategories[0];
                    }

                    // Open the modal
                    state.modal.isOpen = true;
                    state.modal.isNew = true;
                    state.modal.currentReservation = newReservation;

                    renderer.renderReservationModal();
                },

                // Save reservation button click
                handleSaveReservation() {
                    try {
                        const modelData = {};

                        // Dynamically collect all inputs, selects, and textareas inside the form
                        $($.fn.hotelScheduler.defaults.formId)
                            .find("input, select, textarea")
                            .each(function () {
                                const input = $(this);
                                const name = input.attr("name");
                                if (!name) return; // Skip if no name attribute

                                let value = input.val();

                                // Type conversion based on input type or custom data attributes
                                if (input.attr("type") === "number") {
                                    value = parseFloat(value);
                                } else if (input.attr("type") === "checkbox") {
                                    value = input.is(":checked");
                                } else if (input.attr("data-type") === "int") {
                                    value = parseInt(value, 10);
                                } else if (input.attr("data-type") === "float") {
                                    value = parseFloat(value);
                                }
                                modelData[name] = value;
                            });

                        // Collect form data
                        const formData = {
                            checkInDate: $($.fn.hotelScheduler.defaults.startSelector).val(),
                            checkOutDate: $($.fn.hotelScheduler.defaults.endSelector).val(),
                            roomId: $($.fn.hotelScheduler.defaults.roomSelector).val(),
                        };

                        // Check for date validity
                        const checkInDate = new Date(formData.checkInDate);
                        const checkOutDate = new Date(formData.checkOutDate);

                        if (checkOutDate <= checkInDate) {
                            alert("Check-out date must be after check-in date.");
                            return;
                        }

                        // Check for reservation overlaps
                        const overlappingReservation = state.reservations.find(
                            (existingRes) => {
                                // Skip current reservation when updating
                                if (
                                    !state.modal.isNew &&
                                    existingRes.id === state.modal.currentReservation.id
                                ) {
                                    return false;
                                }

                                // Only check reservations in the selected room
                                if (existingRes.roomId !== formData.roomId) {
                                    return false;
                                }

                                // Parse dates
                                const existingCheckIn = new Date(existingRes.checkInDate);
                                const existingCheckOut = new Date(existingRes.checkOutDate);

                                // Check for overlap:
                                // New check-in is before existing check-out AND
                                // New check-out is after existing check-in
                                return (
                                    checkInDate < existingCheckOut &&
                                    checkOutDate > existingCheckIn
                                );
                            }
                        );

                        if (overlappingReservation) {
                            alert(
                                `Cannot save reservation - Room ${formData.roomId} already has a booking during these dates (${overlappingReservation.guestName}, ${overlappingReservation.checkInDate} to ${overlappingReservation.checkOutDate}).`
                            );
                            return;
                        }

                        // Add debugging to check callback presence
                        console.log("Callback present:", {
                            create:
                                typeof $.fn.hotelScheduler.defaults.onReservationCreate ===
                                "function",
                            update:
                                typeof $.fn.hotelScheduler.defaults.onReservationUpdate ===
                                "function",
                        });

                        // Create or update reservation
                        let message = "";
                        if (state.modal.isNew) {
                            const newReservation = dataStore.createReservation(modelData);
                            console.log("Created reservation:", newReservation);
                            message =
                                "New reservation for " +
                                formData.roomId +
                                " has been created successfully.";
                        } else {
                            const updatedReservation = dataStore.updateReservation(
                                state.modal.currentReservation.id,
                                modelData
                            );
                            console.log("Updated reservation:", updatedReservation);
                            message =
                                "Reservation for " +
                                formData.roomId +
                                " has been updated successfully.";
                        }

                        // Close modal
                        state.modal.isOpen = false;
                        renderer.renderReservationModal();

                        // Clear all reservations from the DOM
                        $(".reservation").remove();

                        // Refresh grid
                        renderer.renderGrid();

                        // Show confirmation
                        alert(message);
                    } catch (error) {
                        alert(`Error: ${error.message}`);
                    }
                },

                // Delete reservation button click
                handleDeleteReservation() {
                    if (!state.modal.currentReservation) return;

                    if (confirm("Are you sure you want to delete this reservation?")) {
                        try {
                            // Add debugging to check delete callback presence
                            console.log(
                                "Delete callback present:",
                                typeof settings.onReservationDelete === "function"
                            );

                            const deletedId = state.modal.currentReservation.id;
                            console.log("Deleting reservation with ID:", deletedId);

                            // Delete the reservation
                            dataStore.deleteReservation(deletedId);

                            // Close modal
                            state.modal.isOpen = false;
                            renderer.renderReservationModal();

                            // Clear all reservations from the DOM
                            $(".reservation").remove();

                            // Refresh grid
                            renderer.renderGrid();

                            console.log("Deleted reservation with ID:", deletedId);
                        } catch (error) {
                            alert("Error: " + error.message);
                        }
                    }
                },

                // Close modal button click
                handleCloseModal() {
                    state.modal.isOpen = false;
                    renderer.renderReservationModal();
                },

                // Hide context menu
                handleHideContextMenu() {
                    state.contextMenu.isOpen = false;
                    renderer.renderContextMenu();
                },

                // Context menu edit option
                handleContextMenuEdit() {
                    const reservation = state.contextMenu.reservation;
                    if (!reservation) return;

                    // Just use the same click handler for consistency
                    console.log(
                        "Context menu edit: using handleReservationClick for consistency"
                    );

                    // First hide the context menu
                    handlers.handleHideContextMenu();

                    // Then call the regular click handler
                    handlers.handleReservationClick(reservation);
                },

                // Context menu check in option
                handleContextMenuCheckIn() {
                    const reservation = state.contextMenu.reservation;
                    if (!reservation) return;

                    if (confirm(`Check in reservation for ${reservation.guestName}?`)) {
                        try {
                            dataStore.updateReservation(reservation.id, {
                                status: "checked_in",
                            });
                            handlers.handleHideContextMenu();

                            // Clear all reservations from the DOM
                            $(".reservation").remove();

                            // Refresh grid
                            renderer.renderGrid();

                            // Show confirmation
                            alert(
                                `${reservation.guestName} has been checked in successfully.`
                            );
                        } catch (error) {
                            alert(`Error: ${error.message}`);
                        }
                    }
                },

                // Context menu check out option
                handleContextMenuCheckOut() {
                    const reservation = state.contextMenu.reservation;
                    if (!reservation) return;

                    if (confirm(`Check out reservation for ${reservation.guestName}?`)) {
                        try {
                            dataStore.updateReservation(reservation.id, {
                                status: "checked_out",
                            });
                            handlers.handleHideContextMenu();

                            // Clear all reservations from the DOM
                            $(".reservation").remove();

                            // Refresh grid
                            renderer.renderGrid();

                            // Show confirmation
                            alert(
                                `${reservation.guestName} has been checked out successfully.`
                            );
                        } catch (error) {
                            alert(`Error: ${error.message}`);
                        }
                    }
                },

                // Context menu cancel option
                handleContextMenuCancel() {
                    const reservation = state.contextMenu.reservation;
                    if (!reservation) return;

                    if (confirm(`Cancel reservation for ${reservation.guestName}?`)) {
                        try {
                            dataStore.updateReservation(reservation.id, {
                                status: "cancelled",
                            });
                            handlers.handleHideContextMenu();

                            // Clear all reservations from the DOM
                            $(".reservation").remove();

                            // Refresh grid
                            renderer.renderGrid();

                            // Show confirmation
                            alert(
                                `Reservation for ${reservation.guestName} has been cancelled.`
                            );
                        } catch (error) {
                            alert(`Error: ${error.message}`);
                        }
                    }
                },

                // Context menu delete option
                handleContextMenuDelete() {
                    if (confirm("Are you sure you want to delete this reservation?")) {
                        try {
                            dataStore.deleteReservation(state.contextMenu.reservation.id);
                            handlers.handleHideContextMenu();

                            // Clear all reservations from the DOM
                            $(".reservation").remove();

                            // Refresh grid
                            renderer.renderGrid();
                        } catch (error) {
                            alert(`Error: ${error.message}`);
                        }
                    }
                },

                // Calculate total amount based on room price and nights
                handleCalculateTotalAmount() {
                    const roomId = parseInt($("#roomId").val(), 10);
                    const checkInDate = $("#checkInDate").val();
                    const checkOutDate = $("#checkOutDate").val();

                    if (!roomId || !checkInDate || !checkOutDate) return;

                    const room = state.rooms.find((r) => r.id == roomId);
                    if (!room) return;

                    const nights = utils.getDurationInDays(checkInDate, checkOutDate);
                    const totalAmount = room.pricePerNight * nights;

                    $("#totalAmount").val(totalAmount.toFixed(2));
                },

                startResizing(reservationId, type, e) {
                    resizing.isActive = true;
                    resizing.reservationId = reservationId;
                    resizing.type = type;
                    resizing.startX = e.pageX;

                    const reservation = state.reservations.find(
                        (r) => r.id == reservationId
                    );
                    resizing.originalDate = new Date(
                        type === "start"
                            ? reservation.checkInDate
                            : reservation.checkOutDate
                    );

                    $(document).on("mousemove", handlers.handleResizing);
                    $(document).on("mouseup", handlers.stopResizing);
                },

                handleResizing(e) {
                    if (!resizing.isActive) return;

                    const deltaX = e.pageX - resizing.startX;
                    const dayWidth = 60;
                    const dayChange = Math.round(deltaX / dayWidth);

                    const reservation = state.reservations.find(
                        (r) => r.id == resizing.reservationId
                    );
                    if (!reservation) return;

                    const originalStart = new Date(reservation.checkInDate);
                    const originalEnd = new Date(reservation.checkOutDate);

                    let newStart = new Date(originalStart);
                    let newEnd = new Date(originalEnd);

                    if (resizing.type === "start") {
                        newStart.setDate(resizing.originalDate.getDate() + dayChange);
                        if (newStart >= originalEnd) return;
                        reservation.checkInDate = utils.formatDate(newStart);
                    } else {
                        newEnd.setDate(resizing.originalDate.getDate() + dayChange);
                        if (newEnd <= originalStart) return;
                        reservation.checkOutDate = utils.formatDate(newEnd);
                    }

                    $(".reservation-wrapper").remove();
                    renderer.renderReservationsOnGrid(
                        utils.getDaysInView(state.currentDate, state.view)
                    );
                },

                stopResizing() {
                    resizing = {
                        isActive: false,
                        reservationId: null,
                        type: null,
                        startX: 0,
                        originalDate: null,
                    };
                    $(document).off("mousemove", handlers.handleResizing);
                    $(document).off("mouseup", handlers.stopResizing);
                },

                // Save changes button click
                handleSaveChanges() {
                    alert("All changes have been saved successfully!");
                },
            };

            // Public API methods
            const publicApi = {
                // Access to settings
                settings: settings,

                // Get rooms
                getAllRooms: function () {
                    return state.rooms;
                },

                // Get room by id
                getRoomById: function (roomId) {
                    return state.rooms.find((r) => r.id == roomId);
                },

                // Get categories
                getAllCategories: function () {
                    return state.categories;
                },

                // Get category by id
                getCategoryById: function (categoryId) {
                    return state.categories.find((c) => c.id == categoryId);
                },

                // Create a new reservation
                createReservation: function (reservationData) {
                    return dataStore.createReservation(reservationData);
                },

                // Update an existing reservation
                updateReservation: function (id, reservationData) {
                    return dataStore.updateReservation(id, reservationData);
                },

                // Delete a reservation
                deleteReservation: function (id) {
                    return dataStore.deleteReservation(id);
                },

                // Refresh grid
                refreshGrid: function () {
                    // Clear all reservations from the DOM
                    $(".reservation").remove();
                    // Refresh state
                    state.reservations = dataStore.getReservations();
                    // Render grid
                    renderer.renderGrid();
                },
                // Utility methods
                utils: utils,
            };

            // Make public API accessible from callbacks
            $.data($container[0], "hotelScheduler", publicApi);

            // Store the entire instance including handlers for context menu access
            $.data($container[0], "hotelSchedulerInstance", {
                handlers: handlers,
                publicApi: publicApi,
                settings: settings,
                state: state,
            });

            // Initialize the scheduler
            function initialize() {
                // Load data from settings
                state.rooms = dataStore.getRooms();
                state.categories = dataStore.getCategories();
                handlers
                    .refreshReservationsFromCallback()
                    .then(() => {
                        console.log("Reservations refreshed successfully.");
                    })
                    .catch((error) => {
                        console.error("Error refreshing reservations:", error);
                    });
                //state.reservations = dataStore.getReservations();

                // Set initial selections
                state.selectedRooms = state.rooms.map((room) => room.id);
                state.selectedCategories = state.categories.map(
                    (category) => category.id
                );

                // Render the scheduler
                renderer.renderScheduler();

                // Handle document clicks for context menu
                $(document).on("click", function (e) {
                    if (
                        state.contextMenu.isOpen &&
                        !$(e.target).closest(".context-menu").length
                    ) {
                        handlers.handleHideContextMenu();
                    }
                });
                console.log("Hotel Scheduler initialized successfully");
            }

            // Initialize
            initialize();

            // Return public API
            return publicApi;
        });
    };

})(jQuery);
