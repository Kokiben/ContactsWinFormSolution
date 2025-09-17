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
    public partial class FrmListContacts : Form
    {
        public FrmListContacts()
        {
            InitializeComponent();
        }
        private void _RefeshContactList()
        {
            dgvAllContacts.DataSource = ClsContact.GetAllContacts();
        }

        private void FrmListContacts_Load(object sender, EventArgs e)
        {
            _RefeshContactList();
        }

        private void BtnAddNewContact_Click(object sender, EventArgs e)
        {
            FrmAddEditContact frm = new FrmAddEditContact(-1);
            frm.ShowDialog();
            _RefeshContactList();
        }

        private void DeleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete contact [" + dgvAllContacts.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel)==DialogResult.OK)
            {
                if (ClsContact.DeleteContact((int)dgvAllContacts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Contact Deleted Successfully.");
                    _RefeshContactList();
                }
                else
                    MessageBox.Show("Contact is not deleted.");
            }
        }

        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddEditContact frm = new FrmAddEditContact((int)dgvAllContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefeshContactList();
        
        }

        private void ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
