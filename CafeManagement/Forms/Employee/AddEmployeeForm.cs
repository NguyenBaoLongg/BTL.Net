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
    public partial class AddEmployeeForm : Form
    {
        public AddEmployeeForm()
        {
            InitializeComponent();
        }

        private void AddEmployeeForm_Load(object sender, EventArgs e)
        {
            // Tải danh sách vai trò
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Nhân viên");  // RoleID = 2
            cmbRole.Items.Add("Quản trị");   // RoleID = 1

            // Bắt buộc người dùng chọn để tránh ngầm định sai
            cmbRole.SelectedIndex = -1;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string fullname = txtFullName.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Validate: Username
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Validate: Full name
            if (string.IsNullOrWhiteSpace(fullname))
            {
                MessageBox.Show("Vui lòng nhập họ và tên (tên hiển thị).", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            // Validate: Password
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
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

            // (Tuỳ chọn) Validate độ dài mật khẩu
            if (password.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự.", "Mật khẩu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            string selectedRole = cmbRole.SelectedItem.ToString() ?? "Nhân viên";
            int roleId = selectedRole == "Quản trị" ? 1 : 2;

            try
            {
                bool success = AccountDAO.Instance.CreateAccount(username, fullname, password, roleId);

                if (success)
                {
                    MessageBox.Show("Tạo tài khoản thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại hoặc lỗi khi tạo tài khoản!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tạo tài khoản: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}