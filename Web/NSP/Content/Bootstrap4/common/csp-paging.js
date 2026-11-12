(function () {
    function resolvePageFunction(element) {
        var functionName = element.getAttribute("data-csp-page-function");
        var pageFunction = functionName && window[functionName];
        return typeof pageFunction === "function" ? pageFunction : null;
    }

    document.addEventListener("click", function (event) {
        var pageLink = event.target.closest("a[data-csp-page-number]");
        if (pageLink) {
            event.preventDefault();
            var linkFunction = resolvePageFunction(pageLink);
            if (linkFunction) linkFunction(Number(pageLink.getAttribute("data-csp-page-number")));
            return;
        }

        var goButton = event.target.closest("[data-csp-page-go]");
        if (goButton) {
            event.preventDefault();
            var goFunction = resolvePageFunction(goButton);
            if (!goFunction) return;
            var input = document.getElementById(goButton.getAttribute("data-csp-page-input-id"));
            goFunction(input ? input.value : undefined);
        }
    });

    document.addEventListener("change", function (event) {
        var pageSize = event.target.closest("[data-csp-page-size]");
        if (!pageSize) return;
        var pageFunction = resolvePageFunction(pageSize);
        if (pageFunction) pageFunction(1);
    });

    document.addEventListener("input", function (event) {
        var pageInput = event.target.closest("[data-csp-page-input]");
        if (!pageInput) return;

        if (pageInput.getAttribute("data-csp-page-input") === "digits") {
            if (pageInput.value.length > pageInput.maxLength) {
                pageInput.value = pageInput.value.slice(0, pageInput.maxLength);
            }
            pageInput.value = pageInput.value.replace(/\D+/g, "");
            return;
        }

        if (pageInput.value.length > pageInput.maxLength) {
            pageInput.value = pageInput.value.slice(0, pageInput.maxLength);
        }
        pageInput.value = pageInput.value && Math.abs(pageInput.value) >= 0
            ? Math.abs(pageInput.value)
            : null;
    });
}());
