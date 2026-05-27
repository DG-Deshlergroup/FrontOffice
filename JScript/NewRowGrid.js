// arguments: text field name that calls event, name of grid that hold this field 
function OnFocusGrid(currentName) {
    var myinput = document.getElementsByTagName("input");
    var row = "", saverow = "";
    var countcell = 0, cellsperrow = 0, currentItem = 0;
    var empty = true, currentrowflag = false, currentrowempty = false;
    var lastrowempty = false;
    var splitCurrentName = currentName.split(":");
    for (var i = 0; i < myinput.length; i++) {
        var ctrl = myinput.item(i);
        var splitname = ctrl.name.split(":");
        if (splitname[0] == splitCurrentName[0]) {
            countcell++;
            row = splitname[1].substring(4);
            if (row != saverow && saverow != "") {
                if (cellsperrow == 0)
                    cellsperrow = countcell - 1;

                if (currentrowflag) {
                    currentrowempty = empty;
                    saverow = "";
                    break;
                }
                lastrowempty = empty;
                empty = true;
            }
            if (ctrl.name == currentName) {
                currentItem = i;
                currentrowflag = true;
            }
            saverow = row;
            if (ctrl.value != null) {
                var s = ctrl.value.split(" ");
                for (var j = 0; j < s.length; j++) {
                    if (s[j] != "" || s[j] != 0)
                        empty = false;
                }
            }
            else
                empty = true;
        }
    }
    if (saverow != "") {
        if (cellsperrow == 0)
            cellsperrow = countcell;
        if (currentrowflag)
            currentrowempty = empty;
    }
    if (lastrowempty && currentrowempty)
        myinput.item(currentItem - cellsperrow).focus();
}
// arguments: text field name that calls event, name of grid that hold this field, minimum number of rows inside datagrid 			
// function use hidden field InsertRows to pass back current field number
function OnBlurGrid(currentName, minrows) {
    var myinput = document.getElementsByTagName("input");
    var countrow = 0, countcell = 0, totalrows = 0;
    var row = "", saverow = "", currentCell = "";
    var empty = true, currentrowflag = false, currentrowempty = false;
    var splitCurrentName = currentName.split(":");
    for (var i = 0; i < myinput.length; i++) {
        var ctrl = myinput.item(i);
        var splitname = ctrl.name.split(":");
        if (splitname[0] == splitCurrentName[0]) {
            countcell++;
            row = splitname[1].substring(4);
            if (row != saverow && saverow != "") {
                totalrows++;
                if (currentrowflag) {
                    if ((countcell - currentCell) > 1)
                        currentrowempty = empty;
                    else
                        currentrowempty = false;
                    currentrowflag = false;
                }
                if (empty)
                    countrow++;
                empty = true;
            }
            if (ctrl.name == currentName) {
                currentCell = countcell;
                currentrowflag = true;
            }
            saverow = row;
            if (ctrl.value != null) {
                var s = ctrl.value.split(" ");
                for (var j = 0; j < s.length; j++) {
                    if (s[j] != "" || s[j] != 0)
                        empty = false;
                }
            }
            else
                empty = true;
        }
    }
    if (saverow != "") {
        totalrows++;
        if (currentrowflag)
            currentrowempty = false;

        if (empty)
            countrow++;
    }
    if (countrow == 0) {
        document.all.InsertRows.value = currentCell;
        document.forms[0].submit();
    } else {
        if (countrow > 1 && totalrows > minrows) {
            if (!currentrowempty) {
                document.all.InsertRows.value = currentCell;
                document.forms[0].submit();
            }
        }
    }

}	
