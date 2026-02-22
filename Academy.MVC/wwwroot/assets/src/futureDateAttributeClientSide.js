$(function () {

    // 1) Add custom validator
    $.validator.addMethod("futuredate", function (value, element) {
        if (!value) return true; // allow empty, required handles that

        // Read hidden Id field
        var idValue = parseInt($("[name='Id']").val() || "0");

        // Skip validation if Id != 0
        if (idValue !== 0) return true;

        var selected = new Date(value);
        var today = new Date();
        selected.setHours(0, 0, 0, 0);
        today.setHours(0, 0, 0, 0);

        return selected >= today;
    });

    // 2) Add unobtrusive adapter
    $.validator.unobtrusive.adapters.add("futuredate", [], function (options) {
        options.rules["futuredate"] = true;
        options.messages["futuredate"] = options.message;
    });

    // 3) Re-parse form so rule attaches correctly
    $.validator.unobtrusive.parse("form");
});
