using CafeManagement.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeManagement.Forms.Employee
{
    public partial class EditEmployeeForm : Form
    {
        private readonly string username;

        public EditEmployeeForm(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void EditEmployeeForm_Load(object sender, EventArgs e)
        {
            var account = AccountDAO.Instance.GetAccountByUsername(username);
            if (account == null)
            {
                MessageBox.Show("Nhân viên không tồn tại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtUsername.Text = account.UserName;
            txtFullName.Text = account.DisplayName;

            // Rỗng = giữ nguyên mật khẩu (theo thiết kế ban đầu)
            txtPassword.Text = "";

            // Đồng bộ tên role với AddEmployeeForm
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Nhân viên"); // RoleID = 2
            cmbRole.Items.Add("Quản trị");  // RoleID = 1
            cmbRole.SelectedIndex = (account.RoleID == 1) ? 1 : 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullname = txtFullName.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Validate: Full name
            if (string.IsNullOrWhiteSpace(fullname))
            {
                MessageBox.Show("Tên hiển thị không được để trống!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            // Validate: Role
            if (cmbRole.SelectedIndex < 0 || cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn vai trò (Role) cho nhân viên.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                cmbRole.DroppedDown = true;
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            string selectedRole = cmbRole.SelectedItem.ToString() ?? "Nhân viên";
            int roleId = selectedRole == "Quản trị" ? 1 : 2;

            // Password được phép rỗng để giữ nguyên.
            // Nếu có nhập mật khẩu mới thì validate độ dài tối thiểu
            if (!string.IsNullOrEmpty(password) && password.Length < 6)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự.", "Mật khẩu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                bool success = AccountDAO.Instance.UpdateAccount(username, fullname, password, roleId);

                if (success)
                {
                    MessageBox.Show("Cập nhật nhân viên thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại. Vui lòng thử lại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật nhân viên: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}