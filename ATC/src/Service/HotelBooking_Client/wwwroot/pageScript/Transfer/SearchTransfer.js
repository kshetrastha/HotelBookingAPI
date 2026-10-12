var fromAutoComplete;
var toAutoComplete;

var SearchTransfer = function () {
    var me = this;
    me.isBusy = false;
    me.isBusy = '';
    me.fromExecuteFirstTime = true;
    me.toExecuteFirstTime = true;
    // had to initialize two autoComplete as one dynamic form could not be made, in url it gets appended all the time
    autoCompleteTransferInitalizationFrom = function (selector) {
        fromAutoComplete = new autoComplete({
            selector: selector,
            data: {
                src: async (query) => {
                    try {
                        if (query !== undefined) {
                            const source = await fetch(`/Utilities/FromPlace?keyword=${query}`);
                            const data = await source.json();
                            return data;
                        }
                    } catch (error) {
                        return error;
                    }
                },
                keys: ["name"],
            },
            threshold: 0,
            searchEngine: function (a, b) {
                return b;
            },
            placeHolder: "From Location",
            resultsList: {
                tabSelect: true,
            },
            resultItem: {
                element: (item, data) => {
                    var icon = '<i class="fa-solid fa-location-dot" > </i>';
                    item.style = "display: flex; justify-content: space-between;";
                    item.innerHTML = `<span style="text-overflow: ellipsis; white-space: nowrap; overflow: hidden;">
                                        ${icon} ${data.match}</span>`;
                },
            },
            events: {
                input: {
                    focus: () => {
                        fromAutoComplete.start();
                    },
                    selection: (event) => {
                        const feedback = event.detail;
                        // Prepare User's Selected Value
                        const selection = feedback.selection.value[feedback.selection.key];
                        // Replace Input value with the selected value
                        fromAutoComplete.input.value = selection;
                        $("#fromlocationValidation").hide();
                    }
                }
            }
        });
        document.querySelector(selector).addEventListener("open", function (event) {
            if (fromAutoComplete.feedback.selection == undefined && me.fromExecuteFirstTime) {
                if (fromAutoComplete.data.store.length > 0) {
                    fromAutoComplete.select(0);
                }
            }
            me.fromExecuteFirstTime = false;
        });
    }

    autoCompleteTransferInitalizationTo = function (selector, fromSelector) {
        toAutoComplete = new autoComplete({
            selector: selector,
            data: {
                src: async (query) => {
                    try {
                        if (query !== undefined && !me.isBusy) {
                            let selectedFromId = "";
                            if (fromAutoComplete.feedback)
                                selectedFromId = fromAutoComplete.feedback.selection.value.id;
                            else
                                selectedFromId = $("#fromIdHidden").val();
                            if (!selectedFromId) {
                                $("#fromlocationValidation").show();
                                return;
                            } else {
                                $("#fromlocationValidation").hide();
                            }
                            const source = await fetch(`/Utilities/ToPlace?from=${selectedFromId}&keyword=${query}`);
                            const data = await source.json();
                            return data;
                        }
                    } catch (error) {
                        $("#fromlocationValidation").show();
                        return error;
                    }
                },
                keys: ["name"],
            },
            threshold: 0,
            searchEngine: function (a, b) {
                return b;
            },
            placeHolder: "To Location",
            resultsList: {
                tabSelect: true,
            },
            resultItem: {
                element: (item, data) => {
                    var icon = '<i class="fa-solid fa-location-dot" > </i>';
                    item.style = "display: flex; justify-content: space-between;";
                    item.innerHTML = `<span style="text-overflow: ellipsis; white-space: nowrap; overflow: hidden;">
                                        ${icon} ${data.match}</span>`;
                },
            },
            events: {
                input: {
                    focus: () => {
                        toAutoComplete.start();
                    },
                    selection: (event) => {
                        const feedback = event.detail;
                        // Prepare User's Selected Value
                        const selection = feedback.selection.value[feedback.selection.key];
                        // Replace Input value with the selected value
                        toAutoComplete.input.value = selection;
                        $("#tolocationValidation").hide();
                    },
                }
            }
        });

        document.querySelector(selector).addEventListener("open", function (event) {
            if (toAutoComplete.feedback.selection == undefined && me.toExecuteFirstTime) {
                if (toAutoComplete.data.store.length > 0) {
                    toAutoComplete.select(0);
                }
            }
            me.toExecuteFirstTime = false;
        });
    }

    submitSearchForm = function (pageNum, isAppend) {
        validateToLocation();
        validateFromLocation();
        var from = fromAutoComplete.feedback.selection.value.id;
        var fromName = fromAutoComplete.feedback.selection.value.name;
        var to = toAutoComplete.feedback.selection.value.id;
        var toName = toAutoComplete.feedback.selection.value.name;
        var checkInDate = $('#CheckInDate').val();
        var checkInTime = $('#CheckInTime').val();
        var adult = $('#AdultCount').html();
        var child = $('#ChildCount').html();

        var searchParams = {
            From: from,
            FromName: fromName,
            To: to,
            ToName: toName,
            CheckInDate: checkInDate,
            CheckInTime: checkInTime,
            Adult: adult,
            Child: child,
        }
        var url = '/Transfer/Index';
        var method = "GET";
        if (isAppend) {
            url = '/Transfer/GetMoreData';
            method = "POST"
        }
        infiniteAjaxCall({
            method: method,
            dataType: "html",
            url: url,
            data: searchParams,
            success: function (response) {
                $('#PageNum').val(pageNum);
                me.isBusy = false;
                if (isAppend) {
                    $('#dataOnlyListDiv').append(response);
                } else {
                    $('#dataListDiv').html(response);
                }
            }
        });
    }

    initializeDataFirst = function (selector) {
        const inputField = document.querySelector(selector);
        if (inputField) {
            inputField.focus();
        }
    }

    searchSubmitHandler = function () {
        $("#searchTransferForm").on('submit', function (e) {
            e.preventDefault();
            validateToLocation();
            validateFromLocation();
            var from = fromAutoComplete.feedback.selection.value.id;
            var fromName = fromAutoComplete.feedback.selection.value.name;
            var to = toAutoComplete.feedback.selection.value.id;
            var toName = toAutoComplete.feedback.selection.value.name;
            var checkInDate = $('#CheckInDate').val();
            var adult = $('#AdultCount').html();
            var child = $('#ChildCount').html();
            var checkInTime = $('#CheckInTime').val();

            window.location.href = `/Transfer/Index?from=${from}&CheckInDate=${checkInDate}&adult=${adult}&child=${child}&to=${to}&CheckInTime=${checkInTime}&fromName=${fromName}&toName=${toName}`;
        });
    }

    infiniteScrollInit = function () {
        $(window).scroll(function (e) {
            e.preventDefault();
            if ($(window).scrollTop() >= $(document).height() - $(window).height() - 500) {
                var totalDataCount = parseInt($('#TotalRows').val())
                var pageNum = parseInt($('#PageNum').val())
                var dataInView = pageNum * 6;
                if (totalDataCount > dataInView && !me.isBusy) {
                    me.isBusy = true;
                    submitSearchForm(pageNum + 1, true);
                }
                return;
            }
        });
    }

    validateFromLocation = function () {
        if (!fromAutoComplete.feedback || !fromAutoComplete.feedback.selection) {
            $("#fromlocationValidation").show();
        }
    }
    validateToLocation = function () {
        if (!toAutoComplete.feedback || !toAutoComplete.feedback.selection) {
            $("#tolocationValidation").show();
        }
    }
    this.init = function () {
        var selectedVal = $("#fromIdHidden").val()
        autoCompleteTransferInitalizationFrom("#searchTransferForm #From");
        if (selectedVal)
            initializeDataFirst("#searchTransferForm #From");
        $('#CheckInDate').daterangepicker({
            singleDatePicker: true,
            startDate: moment(me.start),
            opens: 'right'
        });
        searchSubmitHandler();

        autoCompleteTransferInitalizationTo("#searchTransferForm #To", ".transfer-search #From");
        if (selectedVal)
            initializeDataFirst("#searchTransferForm #To");
        else {
            me.fromExecuteFirstTime = false;
            me.toExecuteFirstTime = false;
        }
    }
}