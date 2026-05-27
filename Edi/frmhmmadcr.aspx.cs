using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Configuration;
using System.Collections;
using System.ComponentModel;
using System.Web;
using System.Web.SessionState;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Text;
using FrontOffice.Components;
using FrontOffice;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using KeepAutomation.Barcode.Crystal;
using KeepAutomation.Barcode;


namespace FrontOffice.Edi
{
    public partial class frmhmmadcr : System.Web.UI.Page
    {
        private byte[] CreateBarcodeImage(string valueToEncode)
        {
            BarCode objBarcodePDF417 = new BarCode();
            objBarcodePDF417.Symbology = KeepAutomation.Barcode.Symbology.PDF417;

            objBarcodePDF417.PDF417RowCount = 3;
            objBarcodePDF417.PDF417ColumnCount = 5;
            // Set PDF 417 encoding valid input: All ASCII characters. Length: variable.
            //pdf417.CodeToEncode = "TAM4D110601002";
            objBarcodePDF417.CodeToEncode = valueToEncode;

           
            //Select a data format for PDF-417 according to your data:  
            //Auto: automatic data format selection according to your data
            //Text: each codeword represents one or two characters.
            //Byte: each group of 5 codewords represents 6 bytes.
            //Numeric: groups of up to 15 codewords represent as many as 44 decimal digits.
            objBarcodePDF417.PDF417DataMode = PDF417DataMode.Auto;
            // Set PDF 417 image size

            // Unit of measure, pixel, cm and inch supported.
            objBarcodePDF417.BarcodeUnit = BarcodeUnit.Pixel;
            // PDF 417 image resolution in dpi
            objBarcodePDF417.DPI = 72;
            // PDF 417 bar module width (X Dimension)
            objBarcodePDF417.X = 3;
            // PDF 417 bar width vs bar height
            objBarcodePDF417.PDF417XtoYRatio = 0.3f;

            // PDF 417 image left margin size, minimum value is 2X.
            objBarcodePDF417.LeftMargin = 6;
            objBarcodePDF417.RightMargin = 6;
            objBarcodePDF417.TopMargin = 6;
            objBarcodePDF417.BottomMargin = 6;
            // PDF417 image orientation, 90, 180, 270 degrees supported.
            objBarcodePDF417.Orientation = KeepAutomation.Barcode.Orientation.Degree0;

            // PDF417 image format, support png, jpeg, gif, tiff, bmp, etc.
            objBarcodePDF417.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;

            // PDF417 Error Correction Level, 0-8 supported..
            objBarcodePDF417.PDF417ECL = PDF417ECL.ECL_0;

            // Generate PDF 417 barcodes in image format BMP
            //pdf417.generateBarcodeToImageFile("D:\\Netwin\\Test_Application\\barcode-pdf417-csharp.bmp");

            //Create PDF-417 barcodes in Stream object
            //pdf417.generateBarcodeToStream(".NET System.IO.Stream Object");

            //Draw & Print PDF-417 barcodes to Graphics object
            //pdf417.generateBarcodeToGraphics(".NET System.Drawing.Graphics Object");

            //Generate PDF-417 barcodes & write to byte[]
            //byte[] barcodeInBytes = pdf417.generateBarcodeToByteArray();

            //Generate PDF-417 barcodes & encode to System.Drawing.Bitmap object
            Bitmap barcodeInBitmap = objBarcodePDF417.generateBarcodeToBitmap();

            Bitmap withoutWaterMarkImg = RemoveWaterMarkFromImage(barcodeInBitmap);

            byte[] barcodePDF417 = ImageToByteArray(withoutWaterMarkImg);

            return barcodePDF417;
        }

        public static byte[] ImageToByteArray(Bitmap img)
        {
            using (var stream = new MemoryStream())
            {
                img.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                return stream.ToArray();
            }
        }

        public static Bitmap RemoveWaterMarkFromImage(Bitmap objBitmap)
        {
            for (int i = 0; i < objBitmap.Width; i++)
            {
                for (int j = 0; j < objBitmap.Height; j++)
                {
                    if (objBitmap.GetPixel(i, j) != Color.FromArgb(255, 0, 0, 0) && objBitmap.GetPixel(i, j) != Color.FromArgb(255, 255, 255, 255))
                    {
                        if (i > 0 && j > 0)
                        {
                            Color newColor = objBitmap.GetPixel(i, j - 1);
                            objBitmap.SetPixel(i, j, newColor);
                        }
                    }
                }
            }

            return objBitmap;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            PrintHmmaDCR();
        }

        private void PrintHmmaDCR()
        {
            ReportDocument hmmaDcrReport = new ReportDocument();

            string reportPath = Server.MapPath("HmmaDCRRept.rpt");
            hmmaDcrReport.Load(reportPath);

            
            HmmaDCR dsDcr = new HmmaDCR();      // SAM 1/16/2020 - This class is auto-generated when the DataSet .xsd is created. 
                                                                // To edit it, right-click on the blue "HmmaDCR" name and click "Go to definition". It will open it.
                                                                // If you want to know where the file is, click the tab of the .cs class and click "Open Containing Folder".
            
            String connStr = ConfigurationManager.ConnectionStrings["RMIConnectionString"].ConnectionString;

            SqlDataAdapter da1 = new SqlDataAdapter("select * from EDI60120", connStr);
            SqlDataAdapter da2 = new SqlDataAdapter("select * from EDI60125", connStr);
            
            da1.Fill(dsDcr.EDI60120);
            da2.Fill(dsDcr.EDI60125);

            foreach (DataRow dr in dsDcr.Tables[0].Rows)
            {
                //pdf417.CodeToEncode = Convert.ToString(dr["Trans_Serial_No"]) + "";
                //byte[] imageData = pdf417.generateBarcodeToByteArray();

                string sid   = Vit.GetFieldValue(dr, "Shipper_Num");
                string shpto = Vit.GetFieldValue(dr, "Ship_TO");
                string supl  = Vit.GetFieldValue(dr, "Supl_Id");
                string dcrno = Vit.GetFieldValue(dr, "DCR_Number");

                DataRow[] dtrows = dsDcr.Tables[1].Select("Shipper_Num = '" + sid + "'");
                string dlvdt = Vit.GetFieldValue(dtrows[0], "Delivery_Date");

                string pdfData = "5J" + dcrno.Trim() + "D" + dlvdt.Trim() + "20L" + shpto.Trim() + "V" + supl.Trim();

                dr["Barcode"] = CreateBarcodeImage(pdfData);                // (Convert.ToString(dr["DCR_Number"])); ;
            }

            MemoryStream oStream = null;
            try
            {
                hmmaDcrReport.SetDataSource(dsDcr);

                oStream = (MemoryStream)hmmaDcrReport.ExportToStream(
                    CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            }
            catch (Exception e)
            {

            }
            finally
            {
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                if (oStream != null)
                    Response.BinaryWrite(oStream.ToArray());
                Response.End();
            }
        }

    }
}