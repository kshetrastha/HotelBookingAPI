document.querySelectorAll(".dropzone").forEach(function (dropzoneElement, index) {
    // Get the preview list container
    var dropzonePreviewNode = dropzoneElement.parentNode.querySelector("#dropzone-preview-list");

    // Clear the ID to avoid conflicts
    dropzonePreviewNode.id = "";

    // Get and store the preview template
    var previewTemplate = dropzonePreviewNode.parentNode.innerHTML;
    dropzonePreviewNode.parentNode.removeChild(dropzonePreviewNode);

    // Create a unique container for previews
    var previewContainerId = "dropzone-preview-" + index;
    var previewContainer = document.createElement("ul");
    previewContainer.className = "list-unstyled mb-0";
    previewContainer.id = previewContainerId;
    dropzoneElement.parentNode.appendChild(previewContainer);

    // Initialize Dropzone for each form
    new Dropzone(dropzoneElement, {
        url: "https://httpbin.org/post",
        method: "post",
        previewTemplate: previewTemplate,
        previewsContainer: "#" + previewContainerId,
    });
});