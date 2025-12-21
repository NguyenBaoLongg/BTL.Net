using btl;
using CafeManagement.Models;
using CafeManagement.UserControls.Employee;
using CafeManagement.UserControls.Products;
using CafeManagement.UserControls.Setting;

namespace CafeManagement.Forms
{
    public partial class Dashboard : Form
    {
        private bool isLogout = false;
        private LoginForm? loginForm;

        private Button? currentButton = null; // Lưu button đang active
        private Account? account;

        public Dashboard(Account account, LoginForm login)
        {
            InitializeComponent();

            this.account = account;
            this.loginForm = login;
            this.FormClosed += Dashboard_FormClosed;

            // Mặc định khi vào Dashboard → Revenue active + load UI
            SetActiveButton(btnRevenue);
            LoadUserControl(new fmAnalysis());
        }

        public Dashboard(Account account)
        {
            this.account = account;
            InitializeComponent();

            this.FormClosed += Dashboard_FormClosed;

            SetActiveButton(btnRevenue);
            LoadUserControl(new fmAnalysis());
        }

        private void LoadUserControl(UserControl uc)
        {
            uc.Dock = DockStyle.Fill;
            splitContainerDashboard.Panel2.Controls.Clear();
            splitContainerDashboard.Panel2.Controls.Add(uc);
        }

        private void SetActiveButton(Button btn)
        {
            if (currentButton == btn)
                return;

            if (currentButton != null)
                currentButton.BackColor = Color.FromArgb(30, 30, 46);

            btn.BackColor = Color.DeepPink;
            currentButton = btn;
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && currentButton != btn)
            {
                SetActiveButton(btn);
                LoadUserControl(new ucCashier());
            }
        }

        private void btnRevenue_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && currentButton != btn)
            {
                SetActiveButton(btn);
                LoadUserControl(new fmAnalysis());
            }
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && currentButton != btn)
            {
                SetActiveButton(btn);
                LoadUserControl(new ucProductPage());
            }
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && currentButton != btn)
            {
                SetActiveButton(btn);

                var uc = new ucEmployee();
                uc.ShowEmployeeList(); // load data
                LoadUserControl(uc);
            }
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && currentButton != btn)
            {
                SetActiveButton(btn);
                LoadUserControl(new fmBill());
            }
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && currentButton != btn)
            {
                SetActiveButton(btn);

                var ucSet = new ucSetting();
                ucSet.ShowTableList();
                LoadUserControl(ucSet);
            }
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && currentButton != btn)
            {
                SetActiveButton(btn);
                splitContainerDashboard.Panel2.Controls.Clear();
                // TODO: add account page if you have one
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn đăng xuất không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                isLogout = true;

                if (loginForm != null)
                {
                    loginForm.ResetLoginForm();
                    loginForm.Show();
                }

                Close();
            }
        }

        private void Dashboard_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (!isLogout)
                Application.Exit();
        }
    }
}
