using System;
using System.Drawing;
using System.Windows.Forms;
using CafeManagement.DAO;

namespace CafeManagement.UserControls.Setting
{
    public partial class ucSetting : UserControl
    {
        private readonly TableDAO tableDAO = new TableDAO();

        public ucSetting()
        {
            InitializeComponent();
            LoadTables();
        }

        private void LoadTables()
        {
            flpTables.Controls.Clear();

            var tables = tableDAO.GetAllTables();
            foreach (var t in tables)
            {
                TableItem item = new TableItem
                {
                    TableID = t.TableID,
                    TableName = t.TableName,
                    Status = t.Status // true=Trống, false=Có khách
                };

                item.EditClicked += Item_EditClicked;
                item.DeleteClicked += Item_DeleteClicked;

                flpTables.Controls.Add(item);
            }
        }

        private void btnAddTable_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập tên bàn mới:",
                "Thêm bàn",
                "Bàn mới");

            if (string.IsNullOrWhiteSpace(name)) return;

            tableDAO.InsertTable(name.Trim());
            LoadTables();
        }

        private void Item_EditClicked(object sender, EventArgs e)
        {
            TableItem item = (TableItem)sender;

            if (!ShowEditTableDialog(item.TableName, item.Status, out string newName, out bool newStatus))
                return;

            tableDAO.UpdateTable(item.TableID, newName, newStatus);
            LoadTables();
        }

        private void Item_DeleteClicked(object sender, EventArgs e)
        {
            TableItem item = (TableItem)sender;

            if (MessageBox.Show("Bạn có chắc muốn xóa bàn này?",
                "Xóa bàn", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tableDAO.DeleteTable(item.TableID);
                LoadTables();
            }
        }

        public void ShowTableList() => LoadTables();

        private bool ShowEditTableDialog(string currentName, bool currentStatus, out string newName, out bool newStatus)
        {
            newName = currentName;
            newStatus = currentStatus;

            using Form f = new Form();
            f.Text = "Sửa bàn";
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.StartPosition = FormStartPosition.CenterParent;
            f.MinimizeBox = false;
            f.MaximizeBox = false;
            f.ClientSize = new Size(320, 170);

            Label lbl1 = new Label { Text = "Tên bàn:", Left = 12, Top = 18, AutoSize = true };
            TextBox txtName = new TextBox { Left = 90, Top = 14, Width = 210, Text = currentName };

            Label lbl2 = new Label { Text = "Trạng thái:", Left = 12, Top = 58, AutoSize = true };
            ComboBox cbo = new ComboBox
            {
                Left = 90,
                Top = 54,
                Width = 210,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbo.Items.Add("Trống");
            cbo.Items.Add("Có khách");
            cbo.SelectedIndex = currentStatus ? 1 : 0;

            Button btnOk = new Button { Text = "Lưu", Left = 140, Width = 75, Top = 110, DialogResult = DialogResult.OK };
            Button btnCancel = new Button { Text = "Hủy", Left = 225, Width = 75, Top = 110, DialogResult = DialogResult.Cancel };

            f.Controls.AddRange(new Control[] { lbl1, txtName, lbl2, cbo, btnOk, btnCancel });
            f.AcceptButton = btnOk;
            f.CancelButton = btnCancel;

            if (f.ShowDialog(this) != DialogResult.OK) return false;

            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Tên bàn không được để trống.");
                return false;
            }

            newName = name;
            newStatus = cbo.SelectedIndex == 1;
            return true;
        }
    }
}
