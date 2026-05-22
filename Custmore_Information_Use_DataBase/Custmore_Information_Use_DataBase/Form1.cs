using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;

namespace Custmore_Information_Use_DataBase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text) == true)
            {
                txtID.Focus();
                errorProvider1.SetError(this.txtID, "Please fill fields !!!");
            }
            else if (string.IsNullOrEmpty(txtName.Text) == true)
            {
                txtName.Focus();
                errorProvider2.SetError(this.txtName, "Please fill fileds");
            }
            else if (string.IsNullOrEmpty(txtContact.Text) == true)
            {
                txtContact.Focus();
                errorProvider3.SetError(this.txtContact, "Please fill fileds");
            }
            else if (chkGender.SelectedItem == null)
            {
                chkGender.Focus();
                errorProvider4.SetError(this.chkGender, "Please fill fileds !! ");

            }
            else if (string.IsNullOrEmpty(txtAdress.Text) == true)
            {
                txtAdress.Focus();
                errorProvider5.SetError(this.txtAdress, "Please fil fileds");
            }
            else
            {
                string cs = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;


                SqlConnection con = new SqlConnection(cs);

                string query = "INSERT INTO SUPPLIES_TBL values(@Id, @Name, @Contact, @Gender, @Address)";
                string quary2 = "SELECT *from SUPPLIES_TBL where Id =@Id";
                SqlCommand cmd2 = new SqlCommand(quary2, con);
                cmd2.Parameters.AddWithValue("@Id", txtID.Text);
                con.Open();
                SqlDataReader rd = cmd2.ExecuteReader(); // select

                if (rd.HasRows == true)
                {
                    MessageBox.Show(txtID.Text + " Data has Been already exsists");
                }
                else
                {
                    con.Close();

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("Id", txtID.Text);
                    cmd.Parameters.AddWithValue("Name", txtName.Text);
                    cmd.Parameters.AddWithValue("Contact", txtContact.Text);
                    cmd.Parameters.AddWithValue("Gender", chkGender.Text);
                    cmd.Parameters.AddWithValue("Address", txtAdress.Text);

                    con.Open();
                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        MessageBox.Show("Custmore has been Added");
                    }
                    else
                    {
                        MessageBox.Show("Custmore Added Falied");
                    }
                    con.Close();
                }
            }
        }

        private void txtID_Leave(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtID.Text) == true)
            {
                txtID.Focus();
                errorProvider1.SetError(this.txtID, "Please fill fields !!!");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void txtName_Leave(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtName.Text) == true)
            {
                txtName.Focus();
                errorProvider2.SetError(this.txtName, "Please fill fileds");
            }
            else
            {
                errorProvider2.Clear();
            }
        }

        private void txtContact_Leave(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtContact.Text) == true)
            {
                txtContact.Focus();
                errorProvider3.SetError(this.txtContact, "Please fill fileds");
            }
            else
            {
                errorProvider3.Clear();
            }
        }

        private void chkGender_Leave(object sender, EventArgs e)
        {
            if(chkGender.SelectedItem == null)
            {
                chkGender.Focus();
                errorProvider4.SetError(this.chkGender, "Please fill fileds !! ");
                
            }
            else
            {
                errorProvider4.Clear();
            }
        }

        private void txtAdress_Leave(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtAdress.Text) == true)
            {
                txtAdress.Focus();
                errorProvider5.SetError(this.txtAdress, "Please fil fileds");
            }
            else
            {
                errorProvider5.Clear();
            }
        }
    }
}
