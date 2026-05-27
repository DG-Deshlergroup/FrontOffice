var HotLookUp;
function ShowLookUp(loff, toff, ele) {
    var eSrc;

    if (typeof ele != 'undefined')
        eSrc = ele;
    else
        eSrc = event.srcElement;

    //var eSrc = event.srcElement;
    var lookup = findLookUp(eSrc);
    HotLookUp = lookup.id;
    var btnId = lookup.id.substring(5, lookup.id.length);
    var btn = document.getElementById(btnId);
    //var ol = findPosX(btn) + 0;
    //var ot = findPosY(btn) + 20;
    //var ol = btn.offsetTop+0;
    //var ot = btn.offsetLeft+19;
    if (eSrc != null && eSrc.id != "") {
        var ol = findX() - 3 - parseInt(loff);
        var ot = findY() + 16 - parseInt(toff);

        //var ol = parseInt(loff);
        //var ot = parseInt(toff);

        lookup.style.top = ot;
        lookup.style.left = ol;
    }
    lookup.style.display = "block";
}
function HideLookUp(ele) {
    HotLookUp = "";
    if (typeof ele != 'undefined')
        eSrc = ele;
    else
        eSrc = event.srcElement;

    //var eSrc   = event.srcElement;
    var lookup = findLookUp(eSrc)
    setTimeout("doHideLookUp('" + lookup.id + "');", 2000);
}
function doHideLookUp(lookupId) {
    if (HotLookUp == lookupId)
        return;
    eval(lookupId).style.display = 'none';
}
function findLookUp(eSrc) {
    var lookup = null;
    if (eSrc == null || eSrc.id == "") {
        lookup = eSrc.parentElement;
        while (lookup == null || lookup.id == "" || lookup.id.length < 5 || lookup.id.substring(0, 5) != "Popup")
            lookup = lookup.parentElement;
    }
    else
        lookup = eval("Popup" + eSrc.id);

    return lookup;
}
function LookUp(lookUpId, line, sql, cntId, lookupPostBack, height, width, top, left, appPath) {
    height = "600px";
    if (cntId == null || cntId == "") {
        window.alert("ControlId property doesn't exist");
        return;
    }

    lookupPageDetails(sql, cntId);

    var cnt = document.getElementById(cntId);



    // Use modal dialog for IE and window open for everything else      - Mark 12-16-14
    var ua = window.navigator.userAgent;
    //if ((ua.indexOf('MSIE ') > -1) || (ua.indexOf('Trident/') > -1)) //Commented by Sayali S 07-11-2016
    if (window.showModalDialog) {

        setTimeout(function() {
        var v = window.open(appPath + "/UserControl/weblookup.aspx", "", "dialogHeight:" + height + ";dialogWidth:" + width + ";dialogTop:" + top + ";dialogLeft:" + left + ";edge:Raised;center:Yes;status:no;resizable:yes;unadorned:yes;help:no;scroll:no;");
        }, 1000);


        //-----START-------Changes made by Sayali S 07-11-2016
        if (v != null) {
            var lookUpHdn = document.getElementById("_" + lookUpId + "ROW");
            lookUpHdn.value = line + "|" + v;
            //var vSplit = v.split("|");  //Commented by Sayali S 07-11-2016
            var vSplit = String(v).split("|")
            if (cnt.tagName == "SELECT") {

                SetDropDown(cnt, vSplit[0])
            }
            else {
                if (vSplit[0] == "[object Window]")
                { cnt.value == "" }
                else
                    cnt.value = vSplit[0];
            }
            if (lookupPostBack == "True") {
                __doPostBack("'" + cntId + "'", "");
            }
        }
    }
    //-----END-------Changes made by Sayali S 07-11-2016


    else {

        //var v = window.open(appPath + "/UserControl/WebLookUp.aspx?lookUpSql=" + sql + "&lookUpWidth=" + width + "&lookupcntID=" + cntId, "", "width=" + width + ",height=" + height + ",top=" + top + ",left=" + left + "scroll=yes,centerscreen=yes,resizable=yes,menubar=no");

        setTimeout(function() {
        var v = window.open(appPath + "/UserControl/weblookup.aspx", "", "height=550,width=850,top=" + top + ",left=" + left + "scroll=yes,centerscreen=yes,resizable=yes,menubar=no");
        }, 1000);

    }

}

function findPosX(obj) {
    var curleft = 0;
    if (obj.offsetParent) {
        while (obj.offsetParent) {
            curleft += obj.offsetLeft
            obj = obj.offsetParent;
        }
    }
    else if (obj.x)
        curleft += obj.x;
    return curleft;
}
function findPosY(obj) {
    var curtop = 0;
    if (obj.offsetParent) {
        while (obj.offsetParent) {
            curtop += obj.offsetTop
            obj = obj.offsetParent;
        }
    }
    else if (obj.y)
        curtop += obj.y;
    return curtop;
}
function findX() {
    //return event.clientX - event.offsetX;



    var e = window.event;
    var x = e.offsetX == undefined ? e.layerX : e.offsetX;
    return x;

    var y = e.offsetY == undefined ? e.layerY : e.offsetY;



}
function findY() {
    //return event.clientY - event.offsetY;


    var e = window.event;
    var y = e.offsetY == undefined ? e.layerY : e.offsetY;
    return y;
}

function lookupPageDetails(sql, controlId) {

    $.ajax({
        type: "POST",
        url: "../WebDefault.aspx/SetSessionForLookUp",
        data: '{sqlQuery:"' + sql + '",controlId:"' + controlId + '"}',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function(data) {
        },
        error: function(result) {
            alert("error");
        }
    });
}