using System;
using System.Data;
using System.Windows.Forms;

namespace CinemaBookingSystem
{
    public partial class BookingForm : Form  // ← ВАЖНО: наследование от Form
    {
        private int sessionId;
        private string username;

        public BookingForm(int sessionId, string username)
        {
            this.sessionId = sessionId;
            this.username = username;
            InitializeComponent();
            LoadSessionInfo();
        }

        private void LoadSessionInfo()
        {
            // ваш код загрузки информации о сеансе
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            // ваш код бронирования
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BookingForm_Load(object sender, EventArgs e)
        {

        }
    }
}