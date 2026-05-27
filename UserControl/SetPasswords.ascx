<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SetPasswords.ascx.cs" Inherits="UserControl_SetPasswords" %>

<%--This Modal is for updating/Inserting the passwords --%>
<div class="modal-dialog modal-sm">
    <div class="modal-content">
        <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" title="Close" aria-label="Close">
                <span aria-hidden="true">&times;</span></button>
            <h4 class="modal-title">
                Set Passwords Popup
            </h4>
            <div class="show-hide">
            <img id="imgShowPassword" src="../images/show.png" alt="show Password" style="display:block;cursor:pointer;" title="Show Password"/>
            <img id="imgHidePassword" src="../images/hide.png" alt="hide Password" style="display:none;cursor:pointer;" title="Hide Password"/>
            </div>
        </div>
        <div class="modal-body">
            <div class="form-group form-group-new">
                <asp:Label ID="lblitem" runat="server" CssClass="item_text">Setup - Database  Save :</asp:Label>
                <asp:TextBox ID="txtdbSavePwd" runat="server" CssClass="form-control dbsave" TextMode="Password"></asp:TextBox>
            </div>
            <div class="clearfix">
            </div>
            <div class="form-group form-group-new">
                <asp:Label ID="Label1" runat="server" CssClass="item_text">Processing - Inbound :</asp:Label>
                <asp:TextBox ID="txtProcessInbndPwd" runat="server" CssClass="form-control process-inbound" TextMode="Password"></asp:TextBox>
            </div>
            <div class="clearfix">
            </div>
            <div class="form-group form-group-new">
                <asp:Label ID="Label2" runat="server" CssClass="item_text">Processing - Outbound :</asp:Label>
                <asp:TextBox ID="txtProcessOutbndPwd" runat="server" CssClass="form-control process-outbound" TextMode="Password"></asp:TextBox>
            </div>
            <div class="clearfix">
            </div>
            <div class="form-group form-group-new">
                <asp:Label ID="lblitemdesc" runat="server" CssClass="item_text">Document Manager - Purge Process :</asp:Label>
                <asp:TextBox ID="txtDocMgrPurgePwd" runat="server" CssClass="form-control doc-purge" TextMode="Password"></asp:TextBox>
            </div>
            <div class="clearfix">
            </div>
            <div class="form-group form-group-new">
                <asp:Label ID="lblcustomer_id" runat="server" CssClass="item_text">Communications - Save :</asp:Label>
                <asp:TextBox ID="txtCommSavePwd" runat="server" CssClass="form-control comm-save" TextMode="Password"></asp:TextBox>
            </div>
            <div class="clearfix">
            </div>
            <div class="form-group form-group-new" style="display:none;">
                <asp:Label ID="Label3" runat="server" CssClass="item_text">Extra :</asp:Label>
                <asp:TextBox ID="txtExtra" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <div class="clearfix">
            </div>
            <div class="form-group form-group-new">
                <asp:Button ID="btnSetPwds" runat="server" CssClass="btn btn-primary"
                    Text="Save Passwords" OnClick="btnSetPasswords_Click" CausesValidation="false"/>
                <button type="button" class="btn btn-secondary" data-dismiss="modal">
                    Cancel</button>
            </div>
        </div>
        <div class="modal-footer">
        </div>
    </div>
</div>

<script type="text/javascript">

    $(document).ready(function() {

    $(".show-hide img").tooltip({ container: 'body' });
    
        $("#imgShowPassword").click(function() {
            $("#imgShowPassword").css("display", "none");
            $("#imgHidePassword").css("display", "block");

            $('#<% =txtdbSavePwd.ClientID %>').attr('type', 'text');
            $('#<% =txtProcessInbndPwd.ClientID %>').attr('type', 'text');
            $('#<% =txtProcessOutbndPwd.ClientID %>').attr('type', 'text');
            $('#<% =txtDocMgrPurgePwd.ClientID %>').attr('type', 'text');
            $('#<% =txtCommSavePwd.ClientID %>').attr('type', 'text');
            $('#<% =txtExtra.ClientID %>').attr('type', 'text');
        })

        $("#imgHidePassword").click(function() {
            $("#imgHidePassword").css("display", "none");
            $("#imgShowPassword").css("display", "block");

            $('#<% =txtdbSavePwd.ClientID %>').attr('type', 'password');
            $('#<% =txtProcessInbndPwd.ClientID %>').attr('type', 'password');
            $('#<% =txtProcessOutbndPwd.ClientID %>').attr('type', 'password');
            $('#<% =txtDocMgrPurgePwd.ClientID %>').attr('type', 'password');
            $('#<% =txtCommSavePwd.ClientID %>').attr('type', 'password');
            $('#<% =txtExtra.ClientID %>').attr('type', 'password');
        })
    })
</script>
