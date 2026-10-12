var HotelCalendar = function () {
    this.init = function () {
        $('.scheduler-container').hotelScheduler({
            rooms: rooms,
            reservations: reservations,
            categories: categories,
            defaultView: 'week',
            startSelector: '#checkInDate',
            endSelector: '#checkOutDate',
            roomSelector: '#roomId',
            formId: '#reservation-form',
            onReservationChange: null,
            statuses: [
                { value: "confirmed", label: "Confirmed", color: "#22c55e" },
                { value: "pending", label: "Pending", color: "#f59e0b" },
                { value: "checked_in", label: "Checked In", color: "#3b82f6" },
                { value: "checked_out", label: "Checked Out", color: "#6b7280" },
                { value: "cancelled", label: "Cancelled", color: "#ef4444" },
            ],
            formViews: {
                // Custom create reservation form
                create: function (data) {
                    console.log('Custom create form renderer called with:', data);
                    const { rooms, categories, statuses, utils } = data;

                    // Today and tomorrow for default dates
                    const today = new Date();
                    const tomorrow = new Date(today);
                    tomorrow.setDate(tomorrow.getDate() + 1);

                    return `
                      <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h2 class="modal-title">Create New Booking</h2>
              <button class="close-modal">X</button>
            </div>

            <div class="modal-body">
              <form id="reservation-form">
                <!-- Essential Info -->
                <div class="form-section section-primary">
                  <h3 class="section-title">Essential Information</h3>
                  <div class="form-grid">
                    <div class="form-group">
                      <label for="guestName" class="form-label">Guest Name*</label>
                      <input type="text" id="guestName" name="guestName" class="form-input" required>
                    </div>
                    <div class="form-group">
                      <label for="roomId" class="form-label">Room*</label>
                      <select id="roomId" name="roomId" class="form-input" required>
                        <option value="">Select a room</option>
                        ${rooms.map(room => `
                          <option value="${room.id}">
                            ${room.roomNumber} - ${room.roomType} ($${room.pricePerNight}/night)
                          </option>
                        `).join('')}
                      </select>
                    </div>
                    <div class="form-group">
                      <label for="checkInDate" class="form-label">Check-in Date*</label>
                      <input type="date" name="checkInDate" id="checkInDate" class="form-input" value="${utils.formatDate(today)}" required>
                    </div>
                    <div class="form-group">
                      <label for="checkOutDate" class="form-label">Check-out Date*</label>
                      <input type="date" name="checkOutDate" id="checkOutDate" class="form-input" value="${utils.formatDate(tomorrow)}" required>
                    </div>
                  </div>
                </div>

                <!-- Additional Info -->
                <div class="form-section">
                  <h3 class="section-title">Additional Details</h3>
                  <div class="form-grid">
                    <div class="form-group">
                      <label for="guestEmail" class="form-label">Guest Email</label>
                      <input type="email" name="guestEmail" id="guestEmail" class="form-input">
                    </div>
                    <div class="form-group">
                      <label for="guestPhone" class="form-label">Guest Phone</label>
                      <input type="tel" name="guestPhone" id="guestPhone" class="form-input">
                    </div>
                    <div class="form-group">
                      <label for="categoryId" class="form-label">Category</label>
                      <select name="categoryId" id="categoryId" class="form-input">
                        <option value="">Select a category</option>
                        ${categories.map(category => `
                          <option value="${category.id}">${category.name}</option>
                        `).join('')}
                      </select>
                    </div>
                    <div class="form-group">
                      <label for="status" class="form-label">Status</label>
                      <select name="status" class="form-input">
                        ${statuses.map(status => `
                          <option value="${status.value}" ${status.value === 'pending' ? 'selected' : ''}>
                            ${status.label}
                          </option>
                        `).join('')}
                      </select>
                    </div>
                    <div class="form-group">
                      <label for="numberOfGuests" class="form-label">Number of Guests</label>
                      <input type="number" name="numberOfGuests" id="numberOfGuests" class="form-input" min="1" value="2">
                    </div>
                    <div class="form-group">
                      <label for="totalAmount" class="form-label">Total Amount ($)</label>
                      <div class="form-input-with-icon">
                        <span class="icon-inline">$</span>
                        <input type="number" name="totalAmount" id="totalAmount" class="form-input" min="0" step="0.01" required>
                      </div>
                    </div>
                  </div>

                  <div class="form-group">
                    <label for="specialRequests" class="form-label">Special Requests</label>
                    <textarea id="specialRequests" name="specialRequests" class="form-input" rows="3"></textarea>
                  </div>
                </div>
              </form>
            </div>

            <div class="modal-footer">
              <div class="footer-actions">
                <button type="button" class="button button-outline cancel-modal">Cancel</button>
                <button type="submit" form="reservation-form" class="button button-primary save-reservation">
                  Create
                </button>
              </div>
            </div>
          </div>
        </div>`;
                },

                // Custom update reservation form
                update: function (data) {
                    console.log('Custom update form renderer called with:', data);
                    const { reservation, rooms, categories, statuses, utils } = data;

                    // Get room and category details for this reservation
                    const room = rooms.find(r => r.id == reservation.roomId) || {};
                    const category = categories.find(c => c.id == reservation.categoryId) || {};

                    return `
                      <div class="modal-overlay">
          <div class="modal-content modal-edit">
            <div class="modal-header modal-header-green">
              <h2 class="modal-title">Edit Reservation #${reservation.id}</h2>
              <button class="close-modal">
                X
              </button>
            </div>

            <div class="modal-body">
              <!-- Reservation summary -->
              <div class="summary-box">
                <div class="summary-header">
                  <div>
                    <h3 class="summary-title">${reservation.guestName}</h3>
                    <p class="summary-subtext">
                      Booking made on ${new Date(reservation.createdAt).toLocaleDateString()}
                    </p>
                  </div>
                  <div class="status-badge" style="
                    background-color: ${utils.lightenColor(utils.getStatusColor(reservation.status), 80)};
                    color: ${utils.darkenColor(utils.getStatusColor(reservation.status), 20)};
                  ">
                    ${statuses.find(s => s.value == reservation.status)?.label || reservation.status}
                  </div>
                </div>
              </div>

              <form id="reservation-form">
                <div class="form-section section-green">
                  <h3 class="section-title">Booking Details</h3>
                  <div class="form-grid">
                    <div class="form-group">
                      <label for="guestName" class="form-label">Guest Name*</label>
                      <input type="text" name="guestName" id="guestName" class="form-input" value="${reservation.guestName || ''}" required>
                    </div>

                    <div class="form-group">
                      <label for="roomId" class="form-label">Room*</label>
                      <select id="roomId" name="roomId" class="form-input" required>
                        <option value="">Select a room</option>
                        ${rooms.map(room => `
                          <option value="${room.id}" ${reservation.roomId == room.id ? 'selected' : ''}>
                            ${room.roomNumber} - ${room.roomType} ($${room.pricePerNight}/night)
                          </option>
                        `).join('')}
                      </select>
                    </div>

                    <div class="form-group">
                      <label for="checkInDate" class="form-label">Check-in Date*</label>
                      <input type="date" name="checkInDate" id="checkInDate" class="form-input" value="${reservation.checkInDate || ''}" required>
                    </div>

                    <div class="form-group">
                      <label for="checkOutDate" class="form-label">Check-out Date*</label>
                      <input type="date" name="checkOutDate" id="checkOutDate" class="form-input" value="${reservation.checkOutDate || ''}" required>
                    </div>
                  </div>
                </div>

                <div class="form-section">
                  <h3 class="section-title">Additional Details</h3>
                  <div class="form-grid">
                    <div class="form-group">
                      <label class="form-label" for="guestEmail">Guest Email</label>
                      <input type="email" name="guestEmail" id="guestEmail" class="form-input" value="${reservation.guestEmail || ''}">
                    </div>

                    <div class="form-group">
                      <label class="form-label" for="guestPhone">Guest Phone</label>
                      <input type="tel" name="guestPhone" id="guestPhone" class="form-input" value="${reservation.guestPhone || ''}">
                    </div>

                    <div class="form-group">
                      <label class="form-label" for="categoryId">Category</label>
                      <select id="categoryId" name="categoryId" class="form-input">
                        <option value="">Select a category</option>
                        ${categories.map(category => `
                          <option value="${category.id}" ${reservation.categoryId == category.id ? 'selected' : ''}>
                            ${category.name}
                          </option>
                        `).join('')}
                      </select>
                    </div>

                    <div class="form-group">
                      <label class="form-label" for="status">Status*</label>
                      <select name="status" class="form-input" required>
                        ${statuses.map(status => `
                          <option value="${status.value}" ${reservation.status == status.value ? 'selected' : ''}>
                            ${status.label}
                          </option>
                        `).join('')}
                      </select>
                    </div>

                    <div class="form-group">
                      <label class="form-label" for="numberOfGuests">Number of Guests*</label>
                      <input type="number" name="numberOfGuests" id="numberOfGuests" class="form-input" min="1" value="${reservation.numberOfGuests || 1}" required>
                    </div>

                    <div class="form-group">
                      <label class="form-label" for="totalAmount">Total Amount ($)*</label>
                      <div class="form-input-with-icon">
                        <span class="icon-inline">$</span>
                        <input type="number" name="totalAmount" id="totalAmount" class="form-input" min="0" step="0.01" value="${reservation.totalAmount || 0}" required>
                      </div>
                    </div>
                  </div>

                  <div class="form-group">
                    <label for="specialRequests" class="form-label">Special Requests</label>
                    <textarea id="specialRequests" name="specialRequests" class="form-input" rows="3">${reservation.specialRequests || ''}</textarea>
                  </div>
                </div>
              </form>
            </div>

            <div class="modal-footer">
              <div>
                <button id="delete-reservation" class="button button-danger">
                  Delete
                </button>
              </div>
              <div class="footer-actions">
                <button type="button" class="button button-outline cancel-modal">Cancel</button>
                <button type="submit" form="reservation-form" class="button button-green save-reservation">
                  Update
                </button>
              </div>
            </div>
          </div>
        </div>
                    `;
                }
            },

            // Custom callbacks for reservation operations
            onReservationCreate: function (newReservation) {
                console.log('Custom create function called:', newReservation);
                // Here you could send the data to a server API
                // fetch('/api/reservations', {
                //   method: 'POST',
                //   headers: { 'Content-Type': 'application/json' },
                //   body: JSON.stringify(newReservation)
                // });
            },
            onReservationUpdate: function (id, updatedReservation) {
                console.log('Custom update function called:', id, updatedReservation);
                // Here you could send the data to a server API
                // fetch(`/api/reservations/${id}`, {
                //   method: 'PUT',
                //   headers: { 'Content-Type': 'application/json' },
                //   body: JSON.stringify(updatedReservation)
                // });
            },
            onReservationDelete: function (id) {
                console.log('Custom delete function called:', id);
                // Here you could send the data to a server API
                // fetch(`/api/reservations/${id}`, {
                //   method: 'DELETE'
                // });
            },
            // Custom context menu actions - ALL defined with callback functions
            // We exclude the 'edit' action to let the plugin use its default one with the onCustomEdit handler
            contextMenuActions: [
                // Print functionality removed as requested
                {
                    id: 'check-in',
                    label: 'Check In Guest',
                    icon: 'login',
                    condition: (reservation) => reservation.status !== 'checked_in',
                    callback: function (reservation, scheduler) {
                        try {
                            scheduler.updateReservation(reservation.id, { status: 'checked_in' });
                            scheduler.refreshGrid();
                            alert(reservation.guestName + ' has been checked in.');
                        } catch (error) {
                            alert('Error checking in: ' + error.message);
                        }
                    }
                },
                {
                    id: 'check-out',
                    label: 'Check Out Guest',
                    condition: (reservation) => reservation.status === 'checked_in',
                    callback: function (reservation, scheduler) {
                        try {
                            scheduler.updateReservation(reservation.id, { status: 'checked_out' });
                            scheduler.refreshGrid();
                            alert(reservation.guestName + ' has been checked out.');
                        } catch (error) {
                            alert('Error checking out: ' + error.message);
                        }
                    }
                },
                {
                    id: 'cancel',
                    label: 'Cancel Booking',
                    condition: (reservation) => ['confirmed', 'pending'].includes(reservation.status),
                    callback: function (reservation, scheduler) {
                        try {
                            scheduler.updateReservation(reservation.id, { status: 'cancelled' });
                            scheduler.refreshGrid();
                            alert('Reservation for ' + reservation.guestName + ' has been cancelled.');
                        } catch (error) {
                            alert('Error cancelling reservation: ' + error.message);
                        }
                    }
                },
                {
                    id: 'extend',
                    label: 'Extend Stay',
                    condition: (reservation) => reservation.status !== 'cancelled' && reservation.status !== 'checked_out',
                    callback: function (reservation, scheduler) {
                        // Get current checkout date
                        const currentCheckOutDate = new Date(reservation.checkOutDate);

                        // Ask for number of days to extend
                        const daysToExtend = parseInt(prompt("How many days would you like to extend the stay?", "1"));

                        if (isNaN(daysToExtend) || daysToExtend <= 0) {
                            alert("Please enter a valid number of days.");
                            return;
                        }

                        // Calculate new checkout date
                        const newCheckOutDate = new Date(currentCheckOutDate);
                        newCheckOutDate.setDate(newCheckOutDate.getDate() + daysToExtend);

                        // Calculate new total amount
                        const room = scheduler.getRoomById(reservation.roomId);
                        const pricePerNight = room ? room.pricePerNight : 100; // Default if not found
                        const newTotalAmount = reservation.totalAmount + (pricePerNight * daysToExtend);

                        // Update reservation using scheduler's API
                        try {
                            scheduler.updateReservation(reservation.id, {
                                checkOutDate: scheduler.utils.formatDate(newCheckOutDate),
                                totalAmount: newTotalAmount
                            });

                            // Refresh grid automatically through the scheduler
                            scheduler.refreshGrid();

                            alert('Stay extended by ' + daysToExtend + ' day(s). New checkout date: ' + newCheckOutDate.toLocaleDateString());
                        } catch (error) {
                            console.error('Failed to extend stay:', error);
                            alert("Failed to extend stay. Please try again.");
                        }
                    }
                },
                {
                    id: 'delete',
                    label: 'Delete',
                    condition: () => true,
                    callback: function (reservation, scheduler) {
                        if (confirm('Are you sure you want to delete this reservation for ' + reservation.guestName + '?')) {
                            try {
                                scheduler.deleteReservation(reservation.id);
                                scheduler.refreshGrid();
                                alert('Reservation deleted successfully');
                            } catch (error) {
                                alert('Error deleting reservation: ' + error.message);
                            }
                        }
                    },
                    className: 'text-red-600'
                }
            ]
        });
    }
}