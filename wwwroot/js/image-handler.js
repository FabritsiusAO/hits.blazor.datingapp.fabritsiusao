window.imageHandler = {
    setDefaultImage: function (imgElement, defaultImage) {
        if (imgElement && imgElement.src !== defaultImage) {
            imgElement.onerror = function () {
                this.src = defaultImage;
                this.onerror = null;
            };
        }
    }
};