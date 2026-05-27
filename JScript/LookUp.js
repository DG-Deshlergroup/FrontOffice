var _selRow = null;
var _selCss = null;
function rowSelectionChange(cntr) {
    SelectRow(cntr);
    /*var ddl = document.getElementById("ddlLookUp");
    if (_selRow != null && _selRow.cells[0] != null)
    {
    var val = RemoveSpaces(_selRow.cells[0].innerHTML);
    for (var i=0; i < ddl.options.length; i++)
    {
    var opt = RemoveSpaces(ddl.options[i].value);
    if(opt == val)
    ddl.options[i].selected = true;
    }
    }*/
}
function SelectRow(row) {
    RemoveOldSelection();
    //if (_selRow != null)
    //	_selRow.className = _selCss;

    _selRow = row;
    //_selCss         = row.className;
    //row.className = "select";
    row.style = "background-color: lightgray;";
}
function RemoveOldSelection() {
    var table = document.getElementById("dgLookUp");
    for (var r = 1; r < table.rows.length; r++) {
        var row = table.rows[r];
      //  row.style = "";
        if (row.style == "background-color: lightgray;") {
            
            if (r % 2 == 0)
                row.className = "alter"
            else
                row.className = "item";
        }
    }
}
function ddlSelectionChange(cntr) {
    var i = cntr.selectedIndex;
    var opt = RemoveSpaces(cntr.options[i].value);
    var table = document.getElementById("dgLookUp");

    for (var r = 0; r < table.rows.length; r++) {
        var row = table.rows[r];
        var val = RemoveSpaces(row.cells[0].innerHTML);
        if (opt == val) {
            SelectRow(row);
            location.href = "#" + row.id;
            break;
        }
    }
}
function RemoveSpaces(str) {
    var retStr = "";
    if (str != null) {
        var strSplit = str.split(" ");
        for (var i = 0; i < strSplit.length; i++) {
            if (strSplit[i] != "")
                retStr += strSplit[i];
        }
    }
    return retStr;
}
function ResizeView()//?
{
    if (parseInt(window.dialogWidth) - 8 >= 0)
        document.getElementById("divGrid").style.width = parseInt(window.dialogWidth) - 8;
    if (parseInt(window.window.dialogHeight) - 55 >= 0)
        document.getElementById("divGrid").style.height = parseInt(window.window.dialogHeight) - 55;
}
function ResizeLookUp() {
    if (parseInt(window.dialogWidth) - 8 >= 0)
        document.getElementById("dgDiv").style.width = parseInt(window.dialogWidth) - 8;
}
function CloseLookUp(sid) {

    var val = null;
    var val1 = null;
    if (_selRow != null) {
        val1 = _selRow.cells[0].innerHTML;
        val = _selRow.cells[0].innerHTML;
        for (var i = 1; i < _selRow.cells.length; i++) {
            if (_selRow.cells[i].innerHTML != "&nbsp;")
                val = val + "|" + _selRow.cells[i].innerHTML;
            else
                val = val + "|";
        }
    }

    returnValue = val;

    //---START---------Addedd by Sayali S for displaying selected item in control from lookup

    var opener = top.window.opener;
    if (opener) {
        var oDom = opener.document;
        var elem = oDom.getElementById(sid);
        if (elem) {

            if (elem.tagName == "SELECT") {
                SetDropDown(elem, val1)
            }
            else
                elem.value = val1;
            if (opener.setVal) {
                opener.setVal(returnValue);
            }
            top.window.opener.__doPostBack("'" + sid + "'", "");
        }

        //---END---------Addedd by Sayali S for displaying selected item in control from lookup
    }

    top.window.close();

}

//---START---------Addedd by Sayali S for displaying selected item in dropdown control from lookup

function SetDropDown(ddl, val) {
    val = RemoveSpaces(val)
    for (var i = 0; i < ddl.options.length; i++) {

        if (RemoveSpaces(ddl.options[i].value) == val) {
            ddl.selectedIndex = i;
        }
    }

}

function RemoveSpaces(str) {
    var retStr = "";
    if (str != null) {
        var strSplit = str.split(" ");
        for (var i = 0; i < strSplit.length; i++) {
            if (strSplit[i] != "")
                retStr += strSplit[i];
        }
    }
    return retStr;
}

//---END---------Addedd by Sayali S for displaying selected item in dropdown control from lookup