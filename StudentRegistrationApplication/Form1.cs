using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cmbmonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            dayline.Items.Add("-Day-");
            monthline.Items.Add("-Month-");
            yearline.Items.Add("-Year-");
            programline.Items.Add("-Program-");

            ArrayList programsList = new ArrayList();
            programsList.Add("Bachelor of Computer Engineering");
            programsList.Add("Bachelor of Computer Science");
            programsList.Add("Bachelor of Information System");
            programsList.Add("Bachelor of Information Technology");


            ArrayList monthList = new ArrayList();
            monthList.AddRange(new string[] {
            "January" ,"Febuary" ,
            "March" ,"April" ,
            "May" ,"June" ,
            "July" ,"August" ,
            "September" ,"October" ,
            "November" ,"December" , });




            for (int day = 1; day <= 31; day++)
            {
                dayline.Items.Add(day);
            }


            foreach (string m in monthList)
            {
                monthline.Items.Add(m);

            }

            int currentYear = DateTime.Now.Year;
            for (int year = 1900; year <= currentYear; year++)
            {
                yearline.Items.Add(year);
            }

            foreach (string p in programsList)
            {
                programline.Items.Add(p);
            }

            dayline.SelectedIndex = 0;
            monthline.SelectedIndex = 0;
            yearline.SelectedIndex = 0;
            programline.SelectedIndex = 0;
        }


        private void Register_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(lnameline.Text))
            {
                MessageBox.Show("Please enter the last name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lnameline.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(fnameline.Text))
            {
                MessageBox.Show("Please enter the first name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fnameline.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(mnameline.Text))
            {
                MessageBox.Show("Please enter the middle name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mnameline.Focus();
                return;
            }

            if (!rbmale.Checked && !rbfemale.Checked)
            {
                MessageBox.Show("Please select a gender.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dayline.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a day.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (monthline.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a month.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (yearline.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a year.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (programline.SelectedIndex == 0)
            {
                MessageBox.Show("Please enter a program.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string day = dayline.SelectedItem.ToString();
            string month = monthline.SelectedItem.ToString();
            string year = yearline.SelectedItem.ToString();

            string gender = "";
            if (rbmale.Checked)
            {
                gender = "Male";
            }
            else if (rbfemale.Checked)
            {
                gender = "Female";
            }

            string fullName = fnameline.Text + " " + mnameline.Text + " " + lnameline.Text;


            string dateOfBirth = day + "/" + month + "/" + year;


            string message = "Student name: " + fullName + "\n"
                           + "Gender: " + gender + "\n"
                           + "Date of birth: " + dateOfBirth + "\n"
                           + "Program: " + programline.SelectedItem.ToString();

            MessageBox.Show(message);
        }



        private void browsebtn_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("File Chosen: " + openFileDialog1.FileName);

                pictureBox1.ImageLocation = openFileDialog1.FileName;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            }

        }

        public void ShowStudentInfo(string firstN, string lastN)
        {
            MessageBox.Show("Student: " + firstN + " " + lastN);
        }

        public void ShowStudentInfo(string firstN, string lastN, string program)
        {
            MessageBox.Show("Student: " + firstN + " " + lastN + "\nProgram: " + program);

        }

        public void ShowStudentInfo(string firstN, string lastN, string program, string date)
        {
            MessageBox.Show("Student: " + firstN + " " + lastN + "\nProgram: " + program + "\nBday: " + date);

        }
        private void btnRegisterClick(object sender, EventArgs e)
        {

            string fName = fnameline.Text;
            string lName = lnameline.Text;
            string prog = programline.Text;
            string bDay = dayline.Text + "/" + monthline.Text + "/" + yearline.Text;


            ShowStudentInfo(fName, lName);
            ShowStudentInfo(fName, lName, prog);
            ShowStudentInfo(fName, lName, prog, bDay);
        }

    }
}
