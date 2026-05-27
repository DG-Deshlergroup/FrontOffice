using System;
using System.Text;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using FrontOffice.Components;

namespace FrontOffice.UserControl
{
    public partial class UserControl_lookup : System.Web.UI.Page
    {
        protected int dgRowCount = 0;
        protected static string lookupcntID = string.Empty;

        protected string SortColumn
        {
            get
            {
                object o = ViewState["SortColumn"];
                if (o != null)
                    return (string)o;
                else
                {
                    DataTable dt = dataTable;
                    return (dt.Columns.Count > 0) ? dt.Columns[0].ColumnName : "";
                }
            }
            set
            {
                ViewState["SortColumn"] = value;
            }
        }
        protected bool SortAscend
        {
            get
            {
                object o = ViewState["SortAscend"];
                if (o != null)
                    return (bool)o;
                else
                    return true;
            }
            set
            {
                ViewState["SortAscend"] = value;
            }
        }

        public DataTable dataTable
        {
            set { Session["LookUpTable"] = value; }
            get
            {
                if (Session["LookUpTable"] == null)
                    return GetData();
                else
                    return (DataTable)Session["LookUpTable"];
            }
        }

        public DataView dataView
        {
            get
            {
                DataTable dt = dataTable;
                DataView dv = null;
                if (dt != null)
                {
                    dv = new DataView(dt);
                    if (!(Convert.ToString(Session["rwselected"]) == "Yes"))
                    {
                        Session["rwselected"] = "";
                        if (SortAscend)
                            dv.Sort = SortColumn;
                        else
                            dv.Sort = SortColumn + " DESC";
                    }
                    else
                        Session["rwselected"] = "";
                    return dv;
                }
                return dv;
            }

        }
        protected void Page_Load(object sender, System.EventArgs e)
        {

            if (!IsPostBack)
            {
                GetData();
            }

            try
            {
                //Start---------Added by Sayali S
                if (Session["lookupcntID"] != null)
                {
                    lookupcntID = Session["lookupcntID"].ToString();
                }
                //End---------Added by Sayali S

                dgLookUp.DataBind();
                if (this.dataTable != null)
                {
                    if (this.dataTable.Rows.Count > 0)
                    {
                        dgLookUp.Visible = true;
                        lblMessage.Visible = false;
                    }
                    else {
                        dgLookUp.Visible = false;
                        lblMessage.Visible = true;
                    }
                }
            }
            catch { }
        }
        private DataTable GetData()
        {
            Session.Remove("LookUpTable");
            DataTable dt = null;
            string sql = string.Empty;

            if (Session["lookUpSql"] != null)
            {
                sql = Session["lookUpSql"].ToString();
            }

            //string sql = Request.QueryString["lookUpSql"];
            if (sql != null && sql.Trim() != "")
            {
                dt = Vit.GetDataReader(sql);
                if (dt != null)
                {
                    dataTable = dt;
                    if (dt.Columns.Count > 0)
                        lblFindBy.Text = dt.Columns[0].ColumnName.Replace("_", " ");
                }
            }
            
            return dt;
        }

        #region Web Form Designer generated code
        override protected void OnInit(EventArgs e)
        {
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            base.OnInit(e);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            //this.btnFind.Click += new System.Web.UI.ImageClickEventHandler(this.btnFind_Click);
            this.dgLookUp.SortCommand += new System.Web.UI.WebControls.DataGridSortCommandEventHandler(this.dgLookUp_SortCommand);
            this.dgLookUp.ItemDataBound += new System.Web.UI.WebControls.DataGridItemEventHandler(this.dgLookUp_ItemDataBound);

        }
        #endregion

        private void dgLookUp_ItemDataBound(object sender, System.Web.UI.WebControls.DataGridItemEventArgs e)
        {
            ListItemType itemType = (ListItemType)e.Item.ItemType;

            for (int i = 0; i < e.Item.Cells.Count; i++)
            {
                e.Item.Cells[i].Wrap = false;
            }

            if (itemType.Equals(ListItemType.Header))
            {
                foreach (TableCell objTableCell in e.Item.Cells)
                {
                    if (objTableCell.HasControls())
                    {
                        LinkButton objLnkBtn = (LinkButton)objTableCell.Controls[0];
                        if (objLnkBtn != null)
                        {
                            System.Web.UI.WebControls.Image icon = new System.Web.UI.WebControls.Image();
                            icon.ImageUrl = (SortAscend) ? "~/images/sort-asc.png" : "~/Images/sort-desc.png";
                            icon.ToolTip = (SortAscend) ? "sorted by ascending order" : "sorted by descending order";

                            if (SortColumn == objLnkBtn.CommandArgument)
                            {
                                objTableCell.Controls.Add(new LiteralControl("&nbsp;"));
                                objTableCell.Controls.Add(icon);
                            }
                        }
                    }
                }



            }
            if (itemType.Equals(ListItemType.Item) || itemType.Equals(ListItemType.AlternatingItem))
            {
                e.Item.ID = "dgLookUp_" + dgRowCount;
                e.Item.Attributes.Add("onclick", "rowSelectionChange(this)");
                //e.Item.Attributes.Add("ondblclick", "CloseLookUp('" + Request.QueryString["lookupcntID"].ToString() + "')");//Added by Sayali S,control id as a parameter to the CloseLookUp() 07-11-2016
                e.Item.Attributes.Add("ondblclick", "CloseLookUp('" + lookupcntID + "')"); //Added by Sayali S,control id as a parameter to the CloseLookUp() 07-11-2016
                e.Item.Attributes.Add("onmouseover", "javascript:this.style.cursor='pointer'");
                dgRowCount++;
            }
            if (itemType.Equals(ListItemType.SelectedItem))
            {
                e.Item.ID = "dgLookUp_" + dgRowCount;
                e.Item.Attributes.Add("onclick", "rowSelectionChange(this)");
                //e.Item.Attributes.Add("ondblclick", "CloseLookUp('" + Request.QueryString["lookupcntID"].ToString() + "')");//Added by Sayali S,control id as a parameter to the CloseLookUp()  07-11-2016
                e.Item.Attributes.Add("ondblclick", "CloseLookUp('" + lookupcntID + "')"); //Added by Sayali S,control id as a parameter to the CloseLookUp()  07-11-2016
                e.Item.Attributes.Add("onmouseover", "javascript:this.style.cursor='pointer'");
                e.Item.Attributes.CssStyle.Remove("className");
                e.Item.Attributes.CssStyle.Add("className", "select");
                dgRowCount++;
            }
        }

        private void dgLookUp_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
        {
            string currentSortColumn = SortColumn;
            SortColumn = e.SortExpression;
            if (currentSortColumn == SortColumn)
                SortAscend = !SortAscend;
            else
                SortAscend = true;
            dgLookUp.DataBind();
        }

        protected void btnFind_Click(object sender, System.EventArgs e)
        {
            int index = -1;
            dgLookUp.SelectedIndex = -1;
            DataTable dt = this.dataTable;
            DataTable dt1 = new DataTable();
            if (dt != null && dt.Columns.Count > 0)
            {
                string colName = dt.Columns[0].ColumnName;
                string condition = string.Format("{0} LIKE '{1}*'", colName, txtGoTo.Text.Trim());
                DataRow[] dataRow = dt.Select(condition, colName);

                if (dataRow.Length > 0)
                {
                    DataView dv = this.dataView;
                    for (int i = 0; i < dv.Count; i++)
                    {
                        if (((DataRowView)dv[i]).Row == dataRow[0])
                        {
                            index = i;
                            break;
                        }
                    }
                }
                if (index != -1)
                {
                    dt1 = this.dataView.ToTable();
                    dt1.Rows.RemoveAt(index);
                    DataRow rw = dt1.NewRow();
                    rw.ItemArray = dataRow[0].ItemArray;

                    dt1.Rows.InsertAt(rw, 0);
                    dataTable = dt1;
                    Session["rwselected"] = "Yes";

                    dgLookUp.SelectedIndex = 0; //the searched item is placed at oth index
                }
                try
                {
                    dgLookUp.DataSource = dt1;
                    dgLookUp.DataBind();
                }
                catch { }
                if (dt1 != null)
                {
                    if (dt1.Rows.Count > 0)
                    {
                        dgLookUp.Visible = true;
                        lblMessage.Visible = false;
                    }
                    else
                    {
                        dgLookUp.Visible = false;
                        lblMessage.Visible = true;
                    }
                }
            }
            else {
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        dgLookUp.Visible = true;
                        lblMessage.Visible = false;
                    }
                    else
                    {
                        dgLookUp.Visible = false;
                        lblMessage.Visible = true;
                    }
                }
            }
            
        }
    }
}