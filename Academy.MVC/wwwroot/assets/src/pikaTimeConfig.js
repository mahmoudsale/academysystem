$(document).ready(function () {
    // Time Picker Initialization
    $('.pickatime').pickatime({
        // Translations and clear button
        clear: 'Clear',

        // Formats
        format: 'HH:i',
        //formatLabel: function (time) {
        //    var hours = (time.pick - this.get('now').pick) / 60,
        //        label = hours < 0 ? ' !hours to now' : hours > 0 ? ' !hours from now' : 'now'
        //    return 'HH:i <sm!all>' + (hours ? Math.abs(hours) : '') + label + '</sm!all>'
        //},
        //formatLabel: undefined,
        hiddenPrefix: undefined,
        hiddenSuffix: '_submit',

        // Editable input
        editable: undefined,

        // Time intervals
        interval: 15,

        // Time limits
        min: undefined,
        max: undefined,

        // Root picker container
        container: undefined,

        // Hidden input container
        containerHidden: undefined,

        // Close on a user action
        closeOnSelect: true,
        closeOnClear: true,

        // Events
        onStart: undefined,
        onRender: undefined,
        onOpen: undefined,
        onClose: undefined,
        onSet: undefined,
        onStop: undefined,

        // Classes
        klass: {

            // The element states
            input: 'picker__input',
            active: 'picker__input--active',

            // The root picker and states *
            picker: 'picker picker--time',
            opened: 'picker--opened',
            focused: 'picker--focused',

            // The picker holder
            holder: 'picker__holder',

            // The picker frame, wrapper, and box
            frame: 'picker__frame',
            wrap: 'picker__wrap',
            box: 'picker__box',

            // List of times
            list: 'picker__list',
            listItem: 'picker__list-item',

            // Time states
            disabled: 'picker__list-item--disabled',
            selected: 'picker__list-item--selected',
            highlighted: 'picker__list-item--highlighted',
            viewset: 'picker__list-item--viewset',
            now: 'picker__list-item--now',

            // Clear button
            buttonClear: 'picker__button--clear',
        }
    });



});