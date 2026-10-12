//var autoCompleteTransferInitalization = function (autoCompleteSelector,selector, url, isTo) {
//    autoCompleteSelector = new autoComplete({
//        selector: selector,
//        data: {
//            src: async (query) => {
//                debugger
//                try {
//                    if (query !== undefined) {
//                        if (isTo) {
//                            var selectedFromId = $('#From').val();
//                            url = url + `?from=${selectedFromId}&keyword=${query}`;
//                        }
//                        const source = await fetch(url);
//                        const data = await source.json();
//                        return data;
//                    }
//                } catch (error) {
//                    return error;
//                }
//            },
//            keys: ["name"],
//        },
//        threshold: 0,
//        searchEngine: function (a, b) {
//            return b;
//        },
//        placeHolder: "Search Location",
//        resultsList: {
//            tabSelect: true,
//        },
//        resultItem: {
//            element: (item, data) => {
//                var icon = '<i class="fa-solid fa-location-dot" > </i>';
//                item.style = "display: flex; justify-content: space-between;";
//                item.innerHTML = `<span style="text-overflow: ellipsis; white-space: nowrap; overflow: hidden;">
//                                        ${icon} ${data.match}</span>`;
//            },
//        },
//        events: {
//            input: {
//                focus: () => {
//                    autoCompleteSelector.start();
//                }
//            }
//        }
//    });
//}

//var eventListenerAutoComplete = function (autoCompleteSelector) {
//    autoCompleteSelector.input.addEventListener("selection", function (event) {
//        const feedback = event.detail;
//        // Prepare User's Selected Value
//        const selection = feedback.selection.value[feedback.selection.key];
//        // Replace Input value with the selected value
//        autoCompleteSelector.input.value = selection;
//    });
//}
