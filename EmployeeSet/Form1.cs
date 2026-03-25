using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Configuration;
using Microsoft.IdentityModel.Protocols;

namespace EmployeeSet
{
    public partial class Form1 : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;

        // Track selected button
        Button selectedButton = null;

        // Colors hover for button
        Color normalColor = Color.FromArgb(0, 123, 255);
        Color hoverColor = Color.FromArgb(30, 150, 255);
        Color clickedColor = Color.FromArgb(0, 50, 160);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btn8.MouseEnter += Button_MouseEnter;
            btn8.MouseLeave += Button_MouseLeave;
            btn8.Click += ChangeLabel_Click;

            btn9.MouseEnter += Button_MouseEnter;
            btn9.MouseLeave += Button_MouseLeave;
            btn9.Click += ChangeLabel_Click;
        }

        // HOVER
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != selectedButton)
                btn.BackColor = hoverColor;
        }

        // LEAVE
        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != selectedButton)
                btn.BackColor = normalColor;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btn8);
            UpdateTimesup(8);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            SetSelectedButton(btn9);
            UpdateTimesup(9);
        }

        // Highlight Clicked button
        private void SetSelectedButton(Button btn)
        {
            if (selectedButton != null)
            {
                selectedButton.BackColor = normalColor;
                selectedButton.FlatAppearance.BorderSize = 0;
            }

            btn.BackColor = clickedColor;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.Black;
            selectedButton = btn;
        }

        // UpdateTimesup
        private void UpdateTimesup(int num)
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd = new SqlCommand("UpdateTimesupMapping", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "UpdateTimesupMapping";
            cmd.Parameters.AddWithValue("@DigitLength", num);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Working!");

            conn.Close();

            MessageBox.Show(num + " Done!");
        }

        // Change Label
        private void ChangeLabel_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            if (clickedButton == btn8)
                lblEmployeeNumberSet.Text = "Employee Number Set : " + 8;
            else if (clickedButton == btn9)
                lblEmployeeNumberSet.Text = "Employee Number Set : " + 9;
        }
    }
}
