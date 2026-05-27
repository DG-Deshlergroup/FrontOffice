using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;

public partial class genheat : System.Web.UI.Page
{
    static char[] Letters = new char[]{' ','A','B','C','D','E','F',
            'G','H','I','J','K','L','M','N','O','P','Q','R','S',
            'T','U','V','W','X','Y','Z'};

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        string next = NextHeat.Text.Trim().ToUpper();

        int count = 0;
        bool generate = true;

        SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["RMIConnectionString"].ConnectionString);

        while (generate && IsNextHeatValid(NextHeat.Text.Trim().ToUpper()))
        {
            if (next == "ZZZ")
                generate = false;

            count++;

            try
            {
                cn.Open();
                SqlCommand command = new SqlCommand("INSERT INTO EDI40029 (Cust_Heat_Num) VALUES (N'" + next + "')", cn);
                command.ExecuteNonQuery();
            }
            catch (SqlException ex) { count--; }
            finally
            {
                cn.Close();
            }

            next = GetNextString(next);
        }
        lblStatus.Text = count.ToString() + " Heat Number(s) Generated.";
    }

    private bool IsNextHeatValid(string s)
    {
        if (s.Length != 3)
            return false;

        foreach (char c in s)
        {
            if (!Char.IsLetter(c))
                return false;
        }
        return true;
    }

    private string GetNextString(string current)
    {
        int[] intArray = GetIntArray(current);
        int[] nextArray = GetNextIntArray(intArray);

        string s = string.Empty;
        for (int i = 0; i < nextArray.Length; i++)
            s += Letters[nextArray[i]].ToString();
        return s;
    }

    private int[] GetIntArray(string current)
    {
        int[] intArray = new int[3];
        char[] charArray = current.ToCharArray();

        for (int i = 0; i < charArray.Length; i++)
        {
            for (int j = 1; j < Letters.Length; j++)
            {
                if (charArray[i] == Letters[j])
                    intArray[i] = j;
            }
        }
        return intArray;
    }

    private int[] GetNextIntArray(int[] intArray)
    {
        bool converted = false;
        while (!converted)
        {
            for (int i = intArray.Length - 1; i >= 0; i--)
            {
                if (!converted)
                {
                    if (intArray[i] + 1 < Letters.Length)
                    {
                        intArray[i] += 1;
                        converted = true;
                    }
                    else
                        intArray[i] = 1;
                    if (i == 0)
                        converted = true;

                }

            }
        }
        return intArray;
    }      
}
