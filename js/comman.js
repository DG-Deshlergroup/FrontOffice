var isSearchedRecords = false;

(function() {
    'use strict';

    if (navigator.userAgent.match(/IEMobile\/10\.0/)) {
        var msViewportStyle = document.createElement('style')
        msViewportStyle.appendChild(
      document.createTextNode(
        '@-ms-viewport{width:auto!important}'
      )
    )
        document.querySelector('head').appendChild(msViewportStyle)
    }

    $("#menu-toggle").click(function(e) {
        e.preventDefault();
        $("#wrapper").toggleClass("toggled");
    });
})();

$(document).ready(function() {
    $(".btn-block .btn-btn, .btn-top, .bootstrap-tagsinput .remove").tooltip();
    //displayErrorCount();
});

//TODO: To resolve the issue when selecting the day(date) that already is selected, the field is populated with empty value.
$('.date-picker').on('show', function(e) {
    if (e.date) {
        $(this).data('stickyDate', e.date);
    }
    else {
        $(this).data('stickyDate', null);
    }
});

$('.date-picker').on('hide', function(e) {
    var stickyDate = $(this).data('stickyDate');

    if (!e.date && stickyDate) {
        $(this).datepicker('setDate', stickyDate);
        $(this).data('stickyDate', null);
    }
});

//To open the modal popup
function openModalPopup(param) {
    if (param == "1") {
        $("#mysecurityModal .modal-footer").html("");
        $(".pwd-txt").val("");
        $("#mysecurityModal").modal("show");  //This popup is for entering password
        displaySetPwds();
        return false;
    }
    else if (param == "2") {
        $("#mysetPwdModal .modal-footer").html("");
        $("#mysetPwdModal").modal("show");  //This popup is for saving new passwords into the table SFD41000
        return false;
    }
}

//TODO: get the list of passwords for authentication for varous tabs
function displaySetPwds() {
    $.ajax({
        type: "POST",
        url: "../WebDefault.aspx/GetSetPasswords",
        data: '',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function(data) {
            $('.dbsave').val(data.d.Setup_DB_Save);
            $('.process-inbound').val(data.d.Processing_Inbound);
            $('.process-outbound').val(data.d.Processing_Outbound);
            $('.doc-purge').val(data.d.DocMgr_Purge_Process);
            $('.comm-save').val(data.d.Comm_Save);
        },
        error: function(result) {
            alert("error");
        }
    });
}

//TODO: get the list of passwords for authentication for various tabs
function displayErrorCount() {
    $.ajax({
        type: "POST",
        url: "WebDefault.aspx/GetErrorCount",
        data: '',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function(data) {
            $('#lblErrorCount').text(data.d);
            $("#ctl00_lblErrorCount").text(data.d);  //This is for the content page 'webdefault.aspx' as home is content page 
        },
        error: function(result) {
            alert("error");
        }
    });
}

//Display error message if password entered is not correct
function displayPopupWithError() {
    $("#mysecurityModal").modal("show");
    $("#mysecurityModal").find(".modal-footer p").text("Please enter the correct password");
    return false;
}

//Check whether password field is empty or not on click of Ok button
function Validate() {
    if ($('.pwd-txt').val() == "") {
        $("#mysecurityModal .modal-footer").html("<p style='color:Red;'>Password field can't be empty</p>");
        return false;
    }
    else
        return true;
}

//This is used to focus to the first control of Modal Popup
$('#mysecurityModal,#mysetPwdModal').on('shown.bs.modal', function(e) {
    if ($(this).attr('id') == "mysecurityModal")
        $('.pwd-txt').focus();
    else
        $('.dbsave').focus();
})

function closeModalPopup(param) {
    if (param == "1") {
        $("#mysecurityModal").modal("hide");  //This popup is for entering password 
        return false;
    }
    else if (param == "2") {
        $("#mysetPwdModal").modal("hide");  //This popup is for saving new passwords into the table SFD41000
        return false;
    }
}

//This will check whether after entering password, user has hit enter button
$('.pwd-enter').keydown(function(e) {
    if (e.keyCode == 13) {
        e.preventDefault();
        if ($(this).val() == "") {
            $("#mysecurityCheckModal").modal("show");
            $("#mysecurityCheckModal .modal-footer").html("<p style='color:Red;'>Password field can't be empty</p>");
            e.preventDefault();
        }
        else {
            $(".btn-viewOk")[0].click();
        }
    }
    else if (e.keyCode != 13) {
        $("#mysecurityCheckModal").find(".modal-footer p").text("");
    }
});

//This is to validate the password on click of ok button
function ValidatePwd() {
    if ($(".txt-pwd,.pwd-enter").val() == "") {
        $("#mysecurityCheckModal .modal-footer").html("<p style='color:Red;'>Password field can't be empty</p>");
        return false;
    }
    else
        return true;
}

function DisplayPopup(value) {
    if (value == "1")
        $("#mysecurityCheckModal").modal("show", { backdrop: 'static', keyboard: false });
    else if (value == "2") {
        $("#mysecurityCheckModal").modal("show", { backdrop: 'static', keyboard: false });
        $("#mysecurityCheckModal").find(".modal-footer p").text("Sorry invalid password!");
    }
}

//This will check whether after entering search keyword, user has hit enter button for search
$('.search-input, .search-input-heat').keydown(function(e) {
    if (e.keyCode == 13) {
        e.preventDefault();
        if ($(this).val() == "") {
            e.preventDefault();
        }
        else {
            $(".btn_search")[0].click();
        }
    }
});

function validateSearchField() {
    if ($("#txtsearch").val() == "") {
        return false;
    }
    else
        return true;
}

//TODO:Scroll to Top
$(window).scroll(function() {
    HideShowTopBtn();
});

$('.btn-top').click(function() {      // When arrow is clicked
    $("body,html").animate({
        scrollTop: 0                       // Scroll to top of body
    }, 100);
    return false;
});

function HideShowTopBtn() {
    if ($(window).scrollTop() >= 50) {        // If page is scrolled more than 50px
        $('.btn-top').fadeIn(200);    // Fade in the arrow
    } else {
        $('.btn-top').fadeOut(200);   // Else fade out the arrow
    }
}

$(function() {
    HideShowTopBtn();
})

function ShowLoader() {
    $('[data-toggle="tooltip"]').tooltip('hide');
    $('.loaderpopup').fadeIn(100);
}

function HideLoader() {
    $('.loaderpopup').fadeOut(100);
}

function BindGridHead(gridId, headId, searchNonSearch) {
    var rows = $('#' + gridId + ' tr').length;
    if (rows > 1) {
        /*Code to copy the gridview header with style*/
        var gridHeader = $('#' + gridId).clone(true);
        /*Code to remove first row which is header row*/
        $(gridHeader).find("tr:gt(0)").remove();
        if (searchNonSearch == "nonsearch") {
            $('#' + gridId + ' tr th, #' + gridId + ' tr td').each(function(i) {
                // Here Set width of each th/td from Datagrid/GridView to new table th/td
                $("th:nth-child(" + (i + 1) + "), td:nth-child(" + (i + 1) + ")", gridHeader).css('width', ($(this).outerWidth()).toString() + "px");
            });
        }
        else {
            $('.fixed-header #' + gridId + ' tr:visible td').each(function(i) {
                // Here Set width of each th/td from Datagrid/GridView to new table th/td
                $("th:nth-child(" + (i + 1) + ")", gridHeader).css('width', ($(this).outerWidth()).toString() + "px");
            });
            isSearchedRecords = true;
        }

        $("#" + headId).html(gridHeader);
        $('#' + headId).css('position', 'absolute');
        $('#' + headId).css('z-index', '9');
    }
};

function SearchGrid(txtSearch, grd) {
    if ($("[id *=" + txtSearch + " ]").val() != "") {
        $(".fixed-header [id *=" + grd + " ]").children
        ('tbody').children('tr').each(function() {
            $(this).show();
        });
        $(".fixed-header [id *=" + grd + " ]").children
        ('tbody').children('tr').each(function() {
            var match = false;
            $(this).children('td').each(function() {
                if ($(this).text().toUpperCase().indexOf($("[id *=" +
            txtSearch + " ]").val().toUpperCase()) > -1) {
                    match = true;
                    return false;
                }
            });
            if (match) {
                $(this).show();
                $(this).children('td').show();
            }
            else {
                $(this).hide();
                $(this).children('td').show();
            }
        });


        $(".fixed-header [id *=" + grd + " ]").children('tbody').
                children('tr').each(function(index) {
                    if (index == 0)
                        $(this).show();
                });
    }
    else {
        $(".fixed-header [id *=" + grd + " ]").children('tbody').
                children('tr').each(function() {
                    $(this).show();
                });
    }
}

function GetPageURL(Key, isIframe) {
    var dataUrl = "WebDefault.aspx/getReturnUrl";
    if (isIframe == true) {
        dataUrl = "../WebDefault.aspx/getReturnUrl";
    }
    return $.ajax({
        type: "POST",
        url: dataUrl,
        data: '{key: "' + Key + '" }',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        failure: function(response) {
        }
    });
}

function showMessage(Msg) {
    alert(Msg);
}

function showSuccessModal(message, type) {
    if (type == "True") {
        $("#successModal #lblMessage").text(message);
        $("#successModal").modal("show");
        setTimeout(function() {
            $("#successModal").modal("hide");
        }, 3000);
    }
    else {
        $("#errorModal #lblErrorMessage").text(message);
        $("#errorModal").modal("show");
    }
}