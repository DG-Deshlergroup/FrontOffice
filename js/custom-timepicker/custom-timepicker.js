var isClear = true;
var elementId = "";

(function($) {

    $('.custom-timepicker').attr('autocomplete', 'off').keydown(function(e) {

        //This condition is added to check whether text selection is other control and set 'isClear' value 
        if (elementId == "") {
            elementId = $(this).attr("id");
            isClear = true;
        }
        else {
            if (elementId != $(this).attr("id")) {
                isClear = true;
            }
        }

        // Input Value var
        var inputValue = $(this).val();

        //This condition is used to clear the text field when changing existing value(time) from text field
        if ((e.keyCode > 47 && e.keyCode < 58 || (e.keyCode > 95 && e.keyCode < 106))) {
            if ((inputValue.length == 7 && e.keyCode != 8) || (inputValue.length == 8 && e.keyCode != 8)) {
                e.preventDefault();
                if (isClear) {
                    isClear = false;
                    $(this).val("");
                    if (e.keyCode == 48 || e.keyCode == 49) {
                        $(this).val(String.fromCharCode(e.keyCode));
                    }
                    else
                        $(this).val(0);
                }
            }
        }

        // Make sure keypress value is a Number
        if ((e.keyCode > 47 && e.keyCode < 58 && inputValue.length < 5) || (e.keyCode > 95 && e.keyCode < 106 && inputValue.length < 5) || e.keyCode == 8 || (e.keyCode >= 65 && e.keyCode <= 90 && inputValue.length > 4) || (e.keyCode == 38 && inputValue.length > 4 || e.keyCode == 40 && inputValue.length > 4)) {

            //Number code may change so assign again to default number
            if (e.keyCode == 96)
                e.keyCode = 48;
            else if (e.keyCode == 97)
                e.keyCode = 49;
            else if (e.keyCode == 98)
                e.keyCode = 50;
            else if (e.keyCode == 99)
                e.keyCode = 51;
            else if (e.keyCode == 100)
                e.keyCode = 52;
            else if (e.keyCode == 101)
                e.keyCode = 53;
            else if (e.keyCode == 102)
                e.keyCode = 54;
            else if (e.keyCode == 103)
                e.keyCode = 55;
            else if (e.keyCode == 104)
                e.keyCode = 56;
            else if (e.keyCode == 105)
                e.keyCode = 57;

            // Make sure first value is not greater than 2
            if (inputValue.length == 0) {

                if (e.keyCode > 49) {
                    e.preventDefault();
                    $(this).val("0" + String.fromCharCode(e.keyCode) + ':');
                }
            }

            // Make sure second value is not greater than 4
            else if (inputValue.length == 1 && e.keyCode != 8) {
                e.preventDefault();
                if ($(this).val() == "1") {
                    if (e.keyCode >= 48 && e.keyCode <= 50) {
                        $(this).val(inputValue + String.fromCharCode(e.keyCode) + ':');
                    }
                    else
                        return false;
                }
                else if (e.keyCode >= 48 && e.keyCode <= 57) {
                    $(this).val(inputValue + String.fromCharCode(e.keyCode) + ':');
                }
                else {
                    return false;
                }
            }

            else if (inputValue.length == 2 && e.keyCode != 8) {
                e.preventDefault();
                if (e.keyCode >= 48 && e.keyCode <= 53) {
                    $(this).val(inputValue + String.fromCharCode(e.keyCode));
                }
                else {
                    return false;
                }
            }

            // Make sure that third value is not greater than 5
            else if (inputValue.length == 3 && e.keyCode != 8) {
                e.preventDefault();
                if (e.keyCode >= 48 && e.keyCode <= 53) {
                    $(this).val(inputValue + String.fromCharCode(e.keyCode));
                }
                else {
                    return false;
                }
            }

            // Make sure that fourth value is not greater than 9
            else if (inputValue.length == 4 && e.keyCode != 8) {
                e.preventDefault();
                if (e.keyCode >= 48 && e.keyCode <= 57) {
                    $(this).val(inputValue + String.fromCharCode(e.keyCode));
                }
                else {
                    return false;
                }
            }

            // Make sure that fifth value is only 'A' or 'P' for 'AM' & 'PM' respectively and also check for 'UP' arrow & 'DOWN' arrow key
            else if (inputValue.length >= 5 && e.keyCode != 8) {
                e.preventDefault();
                if (e.keyCode == 65) {
                    inputValue = inputValue.slice(0, 5);
                    $(this).val(inputValue.trim() + ' ' + 'AM');
                }
                else if (e.keyCode == 80) {
                    inputValue = inputValue.slice(0, 5);
                    $(this).val(inputValue.trim() + ' ' + 'PM');
                }
                else if (e.keyCode == 38 || e.keyCode == 40) {
                    if (inputValue.match("AM")) {
                        inputValue = inputValue.slice(0, 5);
                        $(this).val(inputValue.trim() + ' ' + 'PM');
                    }
                    else if (inputValue.match("PM")) {
                        inputValue = inputValue.slice(0, 5);
                        $(this).val(inputValue.trim() + ' ' + 'AM');
                    }
                    else {
                        inputValue = inputValue.slice(0, 5);
                        $(this).val(inputValue.trim() + ' ' + 'AM');
                    }
                }
                else
                    return false;
            }

            else if (inputValue.length > 5 && e.keyCode != 8) {
                e.preventDefault();
                return false;
            }
        }

        // Prevent Alpha and Special Character inputs
        else {
            e.preventDefault();
            return false;
        }
    }); // End Timepicker KeyUp function

})(jQuery);
