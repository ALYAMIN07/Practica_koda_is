namespace CinemaBookingSystem
{
    partial class SessionsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnAddTestData;
        private System.Windows.Forms.Panel sessionsPanel;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnAddTestData = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.sessionsPanel = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Доступные сеансы";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(500, 15);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnAddTestData
            // 
            this.btnAddTestData.Location = new System.Drawing.Point(610, 15);
            this.btnAddTestData.Name = "btnAddTestData";
            this.btnAddTestData.Size = new System.Drawing.Size(120, 30);
            this.btnAddTestData.TabIndex = 2;
            this.btnAddTestData.Text = "Тест данные";
            this.btnAddTestData.UseVisualStyleBackColor = true;
            this.btnAddTestData.Click += new System.EventHandler(this.btnAddTestData_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(15, 460);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 30);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // sessionsPanel
            // 
            this.sessionsPanel.AutoScroll = true;
            this.sessionsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sessionsPanel.Location = new System.Drawing.Point(15, 50);
            this.sessionsPanel.Name = "sessionsPanel";
            this.sessionsPanel.Size = new System.Drawing.Size(720, 400);
            this.sessionsPanel.TabIndex = 3;
            // 
            // SessionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 500);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.sessionsPanel);
            this.Controls.Add(this.btnAddTestData);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblTitle);
            this.Name = "SessionsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Доступные сеансы";
            this.ResumeLayout(false);

        }

        #endregion
    }
}