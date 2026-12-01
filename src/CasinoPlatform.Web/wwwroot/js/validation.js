// Klientská validace vlastních atributů (MaxDecimalPlaces, FutureDate)
(function ($) {
    if (!$ || !$.validator) return;

    // České výchozí hlášky jQuery Validate
    $.extend($.validator.messages, {
        required: "Toto pole je povinné.",
        number: "Zadejte platné číslo.",
        digits: "Zadejte pouze číslice.",
        email: "Zadejte platný e-mail.",
        min: $.validator.format("Zadejte hodnotu alespoň {0}."),
        max: $.validator.format("Zadejte hodnotu nejvýše {0}."),
        step: $.validator.format("Hodnota smí mít nejvýše 2 desetinná místa (krok {0})."),
        range: $.validator.format("Zadejte hodnotu mezi {0} a {1}.")
    });

    $.validator.addMethod("maxdecimals", function (value, element, places) {
        if (this.optional(element)) return true;
        var normalized = String(value).replace(",", ".");
        var parts = normalized.split(".");
        return parts.length < 2 || parts[1].length <= parseInt(places, 10);
    });
    $.validator.unobtrusive.adapters.addSingleVal("maxdecimals", "places");

    $.validator.addMethod("futuredate", function (value, element) {
        if (this.optional(element)) return true;
        var date = new Date(value);
        return !isNaN(date.getTime()) && date > new Date();
    });
    $.validator.unobtrusive.adapters.addBool("futuredate");
})(window.jQuery);
