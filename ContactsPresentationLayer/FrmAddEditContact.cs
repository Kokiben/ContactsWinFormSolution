using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactsPresentationLayer
{
    public partial class FrmAddEditContact : Form
    {
        public enum enMode { AddNew = 0, UpDate=1};
        public enMode Mode = enMode.AddNew;

        int _ContactId;
        ClsContact _Contact;
        public FrmAddEditContact(int ContactId)
        {
            InitializeComponent();
            _ContactId = ContactId;

            if (ContactId == -1)
                Mode = enMode.AddNew;
            else
                Mode = enMode.UpDate;

        }
        private void _FillCountriesInComboBox()
        {
            DataTable dtCountries = ClsCountry.GetAllCountries();
            foreach(DataRow row in dtCountries.Rows)
            {
                cBCountry.Items.Add(row["CountryName"]);
            }

        }
        private void _LoadData()
        {
            _FillCountriesInComboBox();
            cBCountry.SelectedIndex = 0;
            if(Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Contact";
                _Contact = new ClsContact();
                return;
            }
            _Contact = ClsContact.Find(_ContactId);
            if(_Contact == null)
            {
                MessageBox.Show("This Form will be closed because no Contact With id");
                this.Close();
                return;
            }

            lblMode.Text = "Edit Contact Id " + _ContactId;
            lblContactId.Text = _ContactId.ToString();
            tBFN.Text = _Contact.FirstName;
            tBLN.Text = _Contact.LastName;
            tBEmail.Text = _Contact.Email;
            tbPhone.Text = _Contact.Phone;
            tBAddress.Text = _Contact.Address;
            dtpDateOfBirth.Value = _Contact.DateOfBirht;

            if (_Contact.ImagePath != "")
            {
                pictureBox1.Load(_Contact.ImagePath);
            }
            linkLabelImage.Visible = (_Contact.ImagePath != "");
            cBCountry.SelectedIndex = cBCountry.FindString(ClsCountry.Find(_Contact.CountryId).ToString());



        }


        private void FrmAddEditContact_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void Label5_Click(object sender, EventArgs e)
        {

        }

        private void BttnSave_Click(object sender, EventArgs e)
        {
            int CountryId = ClsCountry.Find(cBCountry.Text).Id;

            _Contact.FirstName = tBFN.Text;
            _Contact.LastName = tBLN.Text;
            _Contact.Email = tBEmail.Text;
            _Contact.Phone = tbPhone.Text;
            _Contact.Address = tBAddress.Text;
            _Contact.DateOfBirht = dtpDateOfBirth.Value;
            _Contact.CountryId = CountryId;

            if (pictureBox1.ImageLocation != null)
                _Contact.ImagePath = pictureBox1.ImageLocation;
            else
                _Contact.ImagePath = "";

            if (_Contact.Save())
                MessageBox.Show("Data saved successfull");
            else
                MessageBox.Show("Error : data is not saved successfully.");

            Mode = enMode.UpDate;

            lblMode.Text = "Edit Contact Id = " + _Contact.ID;
            lblContactId.Text = _Contact.ID.ToString();
        }

        struct CountryItem
        {
            public string Text;
            public int Value;

            public CountryItem(string Text, int Value)
            {
                this.Text = Text;
                this.Value = Value;
            }

        }

        private void BttnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpenFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void LinkLabelImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pictureBox1.Load(selectedFilePath);
            }
        }

        private void LinkLabelRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            linkLabelRemove.Visible = false;
        }
    }
}
