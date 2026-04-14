namespace WinFormsApp11
{
    partial class Form5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            panelVegetables = new Panel();
            flowVegetables = new FlowLayoutPanel();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            button5 = new Button();
            panelDrinks = new Panel();
            flowDrinks = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            panelMeat = new Panel();
            flowMeat = new FlowLayoutPanel();
            pictureBox3 = new PictureBox();
            label6 = new Label();
            panelGrains = new Panel();
            flowGrains = new FlowLayoutPanel();
            pictureBox4 = new PictureBox();
            label8 = new Label();
            panelVegetables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panelDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelMeat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panelGrains.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // panelVegetables
            // 
            panelVegetables.BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_03_at_18_164;
            panelVegetables.Controls.Add(flowVegetables);
            panelVegetables.Controls.Add(pictureBox2);
            panelVegetables.Controls.Add(label1);
            panelVegetables.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            panelVegetables.Location = new Point(12, 12);
            panelVegetables.Name = "panelVegetables";
            panelVegetables.Size = new Size(532, 197);
            panelVegetables.TabIndex = 7;
            // 
            // flowVegetables
            // 
            flowVegetables.AutoScroll = true;
            flowVegetables.BackColor = Color.Gainsboro;
            flowVegetables.FlowDirection = FlowDirection.TopDown;
            flowVegetables.Location = new Point(264, 61);
            flowVegetables.Name = "flowVegetables";
            flowVegetables.Size = new Size(265, 139);
            flowVegetables.TabIndex = 7;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(3, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(255, 197);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.SandyBrown;
            label1.Font = new Font("Noto Sans Armenian", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(329, 19);
            label1.Name = "label1";
            label1.Size = new Size(118, 24);
            label1.TabIndex = 3;
            label1.Text = "VEGETABLES";
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(192, 0, 0);
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.Location = new Point(981, 486);
            button5.Name = "button5";
            button5.Size = new Size(138, 82);
            button5.TabIndex = 8;
            button5.Text = "LOG OUT";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // panelDrinks
            // 
            panelDrinks.BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_03_at_18_164;
            panelDrinks.Controls.Add(flowDrinks);
            panelDrinks.Controls.Add(pictureBox1);
            panelDrinks.Controls.Add(label4);
            panelDrinks.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            panelDrinks.Location = new Point(15, 215);
            panelDrinks.Name = "panelDrinks";
            panelDrinks.Size = new Size(529, 197);
            panelDrinks.TabIndex = 9;
            // 
            // flowDrinks
            // 
            flowDrinks.AutoScroll = true;
            flowDrinks.BackColor = Color.Gainsboro;
            flowDrinks.FlowDirection = FlowDirection.TopDown;
            flowDrinks.Location = new Point(261, 52);
            flowDrinks.Name = "flowDrinks";
            flowDrinks.Size = new Size(265, 142);
            flowDrinks.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.drinks;
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(252, 191);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.SandyBrown;
            label4.Font = new Font("Noto Sans Armenian", 10.8F, FontStyle.Bold);
            label4.Location = new Point(349, 18);
            label4.Name = "label4";
            label4.Size = new Size(79, 24);
            label4.TabIndex = 3;
            label4.Text = "DRINKS";
            // 
            // panelMeat
            // 
            panelMeat.BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_03_at_18_164;
            panelMeat.Controls.Add(flowMeat);
            panelMeat.Controls.Add(pictureBox3);
            panelMeat.Controls.Add(label6);
            panelMeat.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            panelMeat.Location = new Point(558, 18);
            panelMeat.Name = "panelMeat";
            panelMeat.Size = new Size(549, 197);
            panelMeat.TabIndex = 9;
            // 
            // flowMeat
            // 
            flowMeat.AutoScroll = true;
            flowMeat.BackColor = Color.Gainsboro;
            flowMeat.FlowDirection = FlowDirection.TopDown;
            flowMeat.Location = new Point(248, 55);
            flowMeat.Name = "flowMeat";
            flowMeat.Size = new Size(298, 142);
            flowMeat.TabIndex = 8;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.meats;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(3, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(239, 191);
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.SandyBrown;
            label6.Font = new Font("Noto Sans Armenian", 10.8F, FontStyle.Bold);
            label6.Location = new Point(351, 13);
            label6.Name = "label6";
            label6.Size = new Size(68, 24);
            label6.TabIndex = 3;
            label6.Text = "MEATS";
            // 
            // panelGrains
            // 
            panelGrains.BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_03_at_18_164;
            panelGrains.Controls.Add(flowGrains);
            panelGrains.Controls.Add(pictureBox4);
            panelGrains.Controls.Add(label8);
            panelGrains.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            panelGrains.Location = new Point(555, 218);
            panelGrains.Name = "panelGrains";
            panelGrains.Size = new Size(552, 197);
            panelGrains.TabIndex = 9;
            // 
            // flowGrains
            // 
            flowGrains.AutoScroll = true;
            flowGrains.BackColor = Color.Gainsboro;
            flowGrains.FlowDirection = FlowDirection.TopDown;
            flowGrains.Location = new Point(251, 55);
            flowGrains.Name = "flowGrains";
            flowGrains.Size = new Size(301, 142);
            flowGrains.TabIndex = 8;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = Properties.Resources.grains;
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(3, 3);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(242, 194);
            pictureBox4.TabIndex = 2;
            pictureBox4.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.SandyBrown;
            label8.Font = new Font("Noto Sans Armenian", 10.8F, FontStyle.Bold);
            label8.Location = new Point(354, 15);
            label8.Name = "label8";
            label8.Size = new Size(79, 24);
            label8.TabIndex = 3;
            label8.Text = "GRAINS";
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_12_03_at_18_165;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1328, 677);
            Controls.Add(panelGrains);
            Controls.Add(panelMeat);
            Controls.Add(panelDrinks);
            Controls.Add(button5);
            Controls.Add(panelVegetables);
            Name = "Form5";
            Text = "CustomerForm";
            Load += Form5_Load;
            panelVegetables.ResumeLayout(false);
            panelVegetables.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panelDrinks.ResumeLayout(false);
            panelDrinks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelMeat.ResumeLayout(false);
            panelMeat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panelGrains.ResumeLayout(false);
            panelGrains.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelVegetables;
        private PictureBox pictureBox2;
        private Button button5;
        private Label label1;
        private Panel panelDrinks;
        private PictureBox pictureBox1;
        private Label label4;
        private Panel panelMeat;
        private PictureBox pictureBox3;
        private Label label6;
        private Panel panelGrains;
        private PictureBox pictureBox4;
        private Label label8;
        private FlowLayoutPanel flowVegetables;
        private FlowLayoutPanel flowDrinks;
        private FlowLayoutPanel flowMeat;
        private FlowLayoutPanel flowGrains;
    }
}