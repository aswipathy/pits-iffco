(function () {
    var forms = document.querySelectorAll("form[data-confirm]");
    for (var i = 0; i < forms.length; i += 1) {
        forms[i].addEventListener("submit", function (event) {
            var message = event.currentTarget.getAttribute("data-confirm");
            if (message && !window.confirm(message)) {
                event.preventDefault();
            }
        });
    }
}());
