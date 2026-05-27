<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EnterPassword.ascx.cs"
    Inherits="UserControl_EnterPassword" %>
<!-- Modal to enter the credentials-->
<div class="modal-dialog">
    <div class="modal-content">
        <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                <span aria-hidden="true">&times;</span></button>
            <h4 class="modal-title">
                Password Details
            </h4>
        </div>
        <div class="modal-body">
            <div class="row">
            <div class="col-sm-12">
                <div class="col-sm-3">
                    Enter Password<span class="asterisk">*</span></div>
                <div class="col-sm-5" style="position:relative;">
                    <asp:TextBox ID="txtViewPassword" runat="server" placeholder="Password" CssClass="form-control pwd-txt"
                        TextMode="Password"></asp:TextBox>
                        <span class="errormessage"></span>
                        <img class="show-hide show-password" src="<%= Page.ResolveUrl("~/images/show.png") %>" title="show password"/>
                </div>
                <div class="col-sm-4">
                    <a href="javascript:void(0);" onclick="ValidateAdminPwd();" class="btn btn-primary btn-ok">
                        OK</a>
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        Cancel</button>
                </div>
                </div>
            </div>
        </div>
        <div class="modal-footer">
        </div>
    </div>
</div>

<script type="text/javascript" src="<%= Page.ResolveUrl("~/js/jquery-2.2.3.min.js")%>"></script>

<script type="text/javascript">
    $(document).ready(function() {

        $(".modal-body .show-hide").tooltip({ container: 'body' });

        $(".show-password, .hide-password").click(function() {

            var titleMessage = "";
            var showImage = '<%= Page.ResolveUrl("~/images/show.png") %>';
            var hideImage = '<%= Page.ResolveUrl("~/images/hide.png") %>';
            if ($(this).hasClass("show-password")) {
                $(this).removeClass("show-password");
                $(this).addClass("hide-password");
                $(this).attr("src", hideImage);
                $('#<%= txtViewPassword.ClientID %>').attr("type", "text");
                titleMessage = "hide password";
            }
            else {
                $(this).removeClass("hide-password");
                $(this).addClass("show-password");
                $(this).attr("src", showImage);
                $('#<%= txtViewPassword.ClientID %>').attr("type", "password");
                titleMessage = "show password";
            }

            $(this).attr("data-original-title", titleMessage).tooltip();
        });
    });


    $('.pwd-txt').keydown(function(e) {
        if (e.keyCode == 13) {
            e.preventDefault();
            if ($(this).val() == "") {
                $("#mysecurityModal").modal("show");
                $(".modal-body .errormessage").html("Password is required");
                e.preventDefault();
            }
            else {
                ValidateAdminPwd();
            }
        }
    });

    //To validate the set Admin password
    function ValidateAdminPwd() {
        var authPassword = $('#<%= txtViewPassword.ClientID %>').val();
        
        if (authPassword != "") {
            
            $.ajax({
                type: "POST",
                url: "../WebDefault.aspx/ValidateAdminPassword",
                data: '{ViewPwdVal:"' + authPassword + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(data) {
                    if (data.d) {
                        //Both these functions are present in the common.js file
                        closeModalPopup("1");
                        openModalPopup("2");
                    }
                    else {
                        $(".modal-body .errormessage").html("Please enter correct password");
                        $('#<%= txtViewPassword.ClientID %>').focus();
                    }
                },
                error: function(result) {
                    alert("error");
                }
            });
        }
        else {
            $(".modal-body .errormessage").html("Password is required");
            $('#<%= txtViewPassword.ClientID %>').focus();
        }
    }
</script>

