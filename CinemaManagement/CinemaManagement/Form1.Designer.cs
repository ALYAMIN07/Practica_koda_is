namespace CinemaBookingSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnViewSessions;
        private System.Windows.Forms.Button btnAddTestData;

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
            this.btnViewSessions = new System.Windows.Forms.Button();
            this.btnAddTestData = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // btnViewSessions
            this.btnViewSessions.Location = new System.Drawing.Point(30, 30);
            this.btnViewSessions.Name = "btnViewSessions";
            this.btnViewSessions.Size = new System.Drawing.Size(150, 40);
            this.btnViewSessions.TabIndex = 0;
            this.btnViewSessions.Text = "Просмотр сеансов";
            this.btnViewSessions.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewSessions.UseVisualStyleBackColor = true;
            this.btnViewSessions.Click += new System.EventHandler(this.btnViewSessions_Click);

            // btnAddTestData
            this.btnAddTestData.Location = new System.Drawing.Point(30, 80);
            this.btnAddTestData.Name = "btnAddTestData";
            this.btnAddTestData.Size = new System.Drawing.Size(150, 40);
            this.btnAddTestData.TabIndex = 1;
            this.btnAddTestData.Text = "Добавить тест данные";
            this.btnAddTestData.UseVisualStyleBackColor = true;
            this.btnAddTestData.Visible = false;
            this.btnAddTestData.Click += new System.EventHandler(this.btnAddTestData_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(220, 150);
            this.Controls.Add(this.btnAddTestData);
            this.Controls.Add(this.btnViewSessions);
            this.Name = "Form1";
            this.Text = "Кинотеатр - Главная";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        #endregion
    }
}