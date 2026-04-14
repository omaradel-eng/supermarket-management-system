namespace WinFormsApp11
{
    partial class Form6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            panel1 = new Panel();
            buttonRegister = new Button();
            textBoxPhone = new MaskedTextBox();
            textBoxConfirm = new TextBox();
            textBoxPassword = new TextBox();
            textBoxUserName = new TextBox();
            textBoxEmail = new TextBox();
            textBoxFullName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(buttonRegister);
            panel1.Controls.Add(textBoxPhone);
            panel1.Controls.Add(textBoxConfirm);
            panel1.Controls.Add(textBoxPassword);
            panel1.Controls.Add(textBoxUserName);
            panel1.Controls.Add(textBoxEmail);
            panel1.Controls.Add(textBoxFullName);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(462, 487);
            panel1.TabIndex = 0;
            // 
            // buttonRegister
            // 
            buttonRegister.BackColor = Color.ForestGreen;
            buttonRegister.FlatStyle = FlatStyle.Popup;
            buttonRegister.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRegister.ForeColor = SystemColors.ControlText;
            buttonRegister.Location = new Point(115, 414);
            buttonRegister.Name = "buttonRegister";
            buttonRegister.Size = new Size(168, 49);
            buttonRegister.TabIndex = 13;
            buttonRegister.Text = "SAVE";
            buttonRegister.UseVisualStyleBackColor = false;
            buttonRegister.Click += buttonRegister_Click;
            // 
            // textBoxPhone
            // 
            textBoxPhone.BackColor = SystemColors.ActiveCaption;
            textBoxPhone.Location = new Point(261, 362);
            textBoxPhone.Mask = "(999) 000-0000";
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(125, 34);
            textBoxPhone.TabIndex = 12;
            // 
            // textBoxConfirm
            // 
            textBoxConfirm.BackColor = SystemColors.ActiveCaption;
            textBoxConfirm.Location = new Point(261, 305);
            textBoxConfirm.Name = "textBoxConfirm";
            textBoxConfirm.PasswordChar = '*';
            textBoxConfirm.Size = new Size(125, 34);
            textBoxConfirm.TabIndex = 11;
            // 
            // textBoxPassword
            // 
            textBoxPassword.BackColor = SystemColors.ActiveCaption;
            textBoxPassword.Location = new Point(261, 256);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.Size = new Size(125, 34);
            textBoxPassword.TabIndex = 10;
            // 
            // textBoxUserName
            // 
            textBoxUserName.BackColor = SystemColors.ActiveCaption;
            textBoxUserName.Location = new Point(261, 195);
            textBoxUserName.Name = "textBoxUserName";
            textBoxUserName.Size = new Size(125, 34);
            textBoxUserName.TabIndex = 9;
            // 
            // textBoxEmail
            // 
            textBoxEmail.BackColor = SystemColors.ActiveCaption;
            textBoxEmail.Location = new Point(261, 138);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(125, 34);
            textBoxEmail.TabIndex = 8;
            // 
            // textBoxFullName
            // 
            textBoxFullName.BackColor = SystemColors.ActiveCaption;
            textBoxFullName.Location = new Point(261, 82);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(125, 34);
            textBoxFullName.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.ActiveCaption;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(27, 362);
            label7.Name = "label7";
            label7.Size = new Size(103, 28);
            label7.TabIndex = 6;
            label7.Text = "NUMBER:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ActiveCaption;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(27, 311);
            label6.Name = "label6";
            label6.Size = new Size(224, 28);
            label6.TabIndex = 5;
            label6.Text = "CONFIRM PASSWORD:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ActiveCaption;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(27, 262);
            label5.Name = "label5";
            label5.Size = new Size(127, 28);
            label5.TabIndex = 4;
            label5.Text = "PASSWORD:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ActiveCaption;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(27, 201);
            label4.Name = "label4";
            label4.Size = new Size(132, 28);
            label4.TabIndex = 3;
            label4.Text = "USER NAME:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(26, 141);
            label3.Name = "label3";
            label3.Size = new Size(77, 28);
            label3.TabIndex = 2;
            label3.Text = "EMAIL:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(26, 88);
            label2.Name = "label2";
            label2.Size = new Size(127, 28);
            label2.TabIndex = 1;
            label2.Text = "FULL NAME:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(43, 21);
            label1.Name = "label1";
            label1.Size = new Size(327, 31);
            label1.TabIndex = 0;
            label1.Text = "SIGNNING NEW CUSTOMERS";
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_03_at_16_411;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1277, 545);
            Controls.Add(panel1);
            Name = "Form6";
            Text = "Form6";
            Load += Form6_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textBoxConfirm;
        private TextBox textBoxPassword;
        private TextBox textBoxUserName;
        private TextBox textBoxEmail;
        private TextBox textBoxFullName;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button buttonRegister;
        private MaskedTextBox textBoxPhone;
    }
}