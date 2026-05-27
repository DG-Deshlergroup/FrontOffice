<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CommonModal.ascx.cs" Inherits="Edi_CommonModal" %>
<style type="text/css">
.thank-you-pop{
	width:100%; 	
	text-align:center;
}
.thank-you-pop img{
	width:76px;
	height:auto;
	margin:0 auto;
	display:block;
	margin-bottom:25px;
}
.modalCss
{   z-index: 1051 !important;
}
.modalContent
{
    width:350px;
}
</style>
  <!-- Success Message Modal -->
     <div id="successModal" class="modal fade" tabindex="-1" role="dialog">
            <div class="modal-dialog modal-dialog-centered" role="document">
                <div class="modal-content modalContent">
                    <div class="modal-header">  
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" style="margin-left:10px;">   
                    Success                     
                    </h4> 
                    </div>
                    <div class="modal-body" style="text-align:center;">
                    	<div class="thank-you-pop">							
							<img src="../images/Green-Round-Tick.png" alt=""/>
							<label id="lblMessage" style="text-align:center;font-size:larger"></label>						
 						</div>                        
                    </div>
                </div>
            </div>
        </div>   
     <!-- Error Message Modal -->
     <div id="errorModal" class="modal fade" tabindex="-1" role="dialog">
            <div class="modal-dialog modal-dialog-centered" role="document">
                <div class="modal-content modalContent">
                    <div class="modal-header"> 
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title"  style="margin-left:10px;">
                    Error                       
                    </h4> 
                    </div>
                    <div class="modal-body" style="text-align:center;">
                        <div class="thank-you-pop">                            
                            <img src="../images/alert.png" alt=""/>
                            <label id="lblErrorMessage" style="text-align:center;font-size:larger;"></label>
                        </div>
                        
                    </div>
                    <div class="modal-footer">
                        <div class="row">
                            <div class="col-sm-12">
                                <button type="button" class="btn btn-primary btn-ok" data-dismiss="modal" aria-label="Close">OK</button>
                            </div>
                        </div>
                        
                    </div>
                </div>
            </div>
        </div>
     <!-- Error Message Modal -->
     <div class="modal fade modalCss" id="ConfirmAlertModal" tabindex="-1" role="dialog" aria-labelledby="Confirmation" aria-hidden="true" data-backdrop="static"> 
        <div class="modal-dialog" role="document">
            <div class="modal-content modalContent">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="ConfirmAlertModalHeaderLabel" style="margin-left:10px;">                        
                    </h4>                   
                </div>
                <div class="modal-body">
                    <div class="thank-you-pop">                            
                        <img src="../images/alert.png" alt=""/>
                        <label id="ConfirmAlertModalLabel" style="text-align:center;font-size:larger;"></label>
                    </div>                    
                </div>
                <div class="modal-footer p-2">
                    <button type="button" class="btn btn-primary cn_btn" id="btnYesConfitm">Yes</button>
                    <button type="button" class="btn btn-secondary cn_btn" id="btnNotConfitm">No</button>
                </div>
            </div>
        </div>
    </div>
