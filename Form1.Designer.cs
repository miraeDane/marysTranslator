namespace marysTranslator
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.inputText = new Siticone.Desktop.UI.WinForms.SiticoneTextBox();
            this.translatedText = new Siticone.Desktop.UI.WinForms.SiticoneTextBox();
            this.comboSourceLang = new Siticone.Desktop.UI.WinForms.SiticoneComboBox();
            this.comboTranLang = new Siticone.Desktop.UI.WinForms.SiticoneComboBox();
            this.translateBtn = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.clear = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.siticonePanel1 = new Siticone.Desktop.UI.WinForms.SiticonePanel();
            this.siticoneImageButton1 = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.swapTranslation = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.siticoneImageButton2 = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.siticonePanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // inputText
            // 
            this.inputText.AccessibleName = "comboInput";
            this.inputText.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.inputText.AllowDrop = true;
            this.inputText.BorderRadius = 30;
            this.inputText.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.inputText.DefaultText = "Type in here..";
            this.inputText.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.inputText.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.inputText.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.inputText.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.inputText.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.inputText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.inputText.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.inputText.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.inputText.Location = new System.Drawing.Point(111, 174);
            this.inputText.Name = "inputText";
            this.inputText.PasswordChar = '\0';
            this.inputText.PlaceholderText = "";
            this.inputText.SelectedText = "";
            this.inputText.Size = new System.Drawing.Size(272, 257);
            this.inputText.TabIndex = 0;
            this.inputText.Tag = "";
            this.inputText.TextOffset = new System.Drawing.Point(10, -50);
            this.inputText.TextChanged += new System.EventHandler(this.inputText_TextChanged);
            this.inputText.Enter += new System.EventHandler(this.sourceEnter);
            this.inputText.Leave += new System.EventHandler(this.sourceLeave);
            this.inputText.MouseClick += new System.Windows.Forms.MouseEventHandler(this.sourceClick);
            this.inputText.MouseLeave += new System.EventHandler(this.inputText_MouseLeave);
            // 
            // translatedText
            // 
            this.translatedText.AccessibleName = "translatedText";
            this.translatedText.AutoScroll = true;
            this.translatedText.BorderRadius = 30;
            this.translatedText.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.translatedText.DefaultText = "Translated text";
            this.translatedText.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.translatedText.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.translatedText.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.translatedText.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.translatedText.Enabled = false;
            this.translatedText.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.translatedText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.translatedText.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.translatedText.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.translatedText.Location = new System.Drawing.Point(451, 174);
            this.translatedText.Name = "translatedText";
            this.translatedText.PasswordChar = '\0';
            this.translatedText.PlaceholderText = "";
            this.translatedText.ReadOnly = true;
            this.translatedText.SelectedText = "";
            this.translatedText.Size = new System.Drawing.Size(272, 257);
            this.translatedText.TabIndex = 1;
            this.translatedText.Tag = "";
            this.translatedText.TextOffset = new System.Drawing.Point(10, -50);
            this.translatedText.TextChanged += new System.EventHandler(this.translatedText_TextChanged);
            this.translatedText.Enter += new System.EventHandler(this.translatedEnter);
            this.translatedText.Leave += new System.EventHandler(this.translatedLeave);
            this.translatedText.MouseClick += new System.Windows.Forms.MouseEventHandler(this.translatedClick);
            this.translatedText.MouseLeave += new System.EventHandler(this.translatedText_MouseLeave);
            // 
            // comboSourceLang
            // 
            this.comboSourceLang.AccessibleName = "comboInput";
            this.comboSourceLang.AutoRoundedCorners = true;
            this.comboSourceLang.BackColor = System.Drawing.Color.Transparent;
            this.comboSourceLang.BorderColor = System.Drawing.Color.White;
            this.comboSourceLang.BorderThickness = 0;
            this.comboSourceLang.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboSourceLang.DropDownHeight = 150;
            this.comboSourceLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSourceLang.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.comboSourceLang.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.comboSourceLang.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.comboSourceLang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboSourceLang.ForeColor = System.Drawing.Color.Black;
            this.comboSourceLang.IntegralHeight = false;
            this.comboSourceLang.ItemHeight = 30;
            this.comboSourceLang.Location = new System.Drawing.Point(123, 123);
            this.comboSourceLang.Name = "comboSourceLang";
            this.comboSourceLang.Size = new System.Drawing.Size(241, 36);
            this.comboSourceLang.TabIndex = 2;
            // 
            // comboTranLang
            // 
            this.comboTranLang.AccessibleName = "comboTranslated";
            this.comboTranLang.AutoRoundedCorners = true;
            this.comboTranLang.BackColor = System.Drawing.Color.Transparent;
            this.comboTranLang.BorderColor = System.Drawing.Color.White;
            this.comboTranLang.BorderThickness = 0;
            this.comboTranLang.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboTranLang.DropDownHeight = 150;
            this.comboTranLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTranLang.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.comboTranLang.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.comboTranLang.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.comboTranLang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboTranLang.ForeColor = System.Drawing.Color.Black;
            this.comboTranLang.IntegralHeight = false;
            this.comboTranLang.ItemHeight = 30;
            this.comboTranLang.Location = new System.Drawing.Point(467, 123);
            this.comboTranLang.Name = "comboTranLang";
            this.comboTranLang.Size = new System.Drawing.Size(245, 36);
            this.comboTranLang.TabIndex = 3;
            // 
            // translateBtn
            // 
            this.translateBtn.AutoRoundedCorners = true;
            this.translateBtn.BackColor = System.Drawing.Color.Transparent;
            this.translateBtn.BorderRadius = 21;
            this.translateBtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.translateBtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.translateBtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.translateBtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.translateBtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.translateBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.translateBtn.ForeColor = System.Drawing.Color.Teal;
            this.translateBtn.Location = new System.Drawing.Point(208, 467);
            this.translateBtn.Name = "translateBtn";
            this.translateBtn.Size = new System.Drawing.Size(180, 45);
            this.translateBtn.TabIndex = 4;
            this.translateBtn.Text = "Translate";
            this.translateBtn.Click += new System.EventHandler(this.translateBtn_Click);
            // 
            // clear
            // 
            this.clear.AutoRoundedCorners = true;
            this.clear.BackColor = System.Drawing.Color.Transparent;
            this.clear.BorderRadius = 21;
            this.clear.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.clear.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.clear.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.clear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.clear.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.clear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.clear.ForeColor = System.Drawing.Color.Firebrick;
            this.clear.Location = new System.Drawing.Point(427, 467);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(180, 45);
            this.clear.TabIndex = 5;
            this.clear.Text = "Clear";
            this.clear.Click += new System.EventHandler(this.clear_Click);
            // 
            // siticonePanel1
            // 
            this.siticonePanel1.BackColor = System.Drawing.Color.LavenderBlush;
            this.siticonePanel1.Controls.Add(this.siticoneImageButton1);
            this.siticonePanel1.Location = new System.Drawing.Point(0, 0);
            this.siticonePanel1.Name = "siticonePanel1";
            this.siticonePanel1.Size = new System.Drawing.Size(843, 45);
            this.siticonePanel1.TabIndex = 6;
            this.siticonePanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.siticonePanel1_Paint);
            this.siticonePanel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.siticonePanel1_MouseDown);
            this.siticonePanel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.siticonePanel1_MouseMove);
            this.siticonePanel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.siticonePanel1_MouseUp);
            // 
            // siticoneImageButton1
            // 
            this.siticoneImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.siticoneImageButton1.HoverState.ImageSize = new System.Drawing.Size(64, 64);
            this.siticoneImageButton1.Image = ((System.Drawing.Image)(resources.GetObject("siticoneImageButton1.Image")));
            this.siticoneImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.siticoneImageButton1.ImageRotate = 0F;
            this.siticoneImageButton1.ImageSize = new System.Drawing.Size(40, 40);
            this.siticoneImageButton1.Location = new System.Drawing.Point(798, 8);
            this.siticoneImageButton1.Name = "siticoneImageButton1";
            this.siticoneImageButton1.PressedState.ImageSize = new System.Drawing.Size(64, 64);
            this.siticoneImageButton1.Size = new System.Drawing.Size(28, 30);
            this.siticoneImageButton1.TabIndex = 0;
            this.siticoneImageButton1.Click += new System.EventHandler(this.siticoneImageButton1_Click);
            // 
            // swapTranslation
            // 
            this.swapTranslation.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.swapTranslation.HoverState.ImageSize = new System.Drawing.Size(30, 30);
            this.swapTranslation.Image = ((System.Drawing.Image)(resources.GetObject("swapTranslation.Image")));
            this.swapTranslation.ImageOffset = new System.Drawing.Point(0, 0);
            this.swapTranslation.ImageRotate = 0F;
            this.swapTranslation.ImageSize = new System.Drawing.Size(35, 35);
            this.swapTranslation.Location = new System.Drawing.Point(384, 284);
            this.swapTranslation.Name = "swapTranslation";
            this.swapTranslation.PressedState.ImageSize = new System.Drawing.Size(0, 0);
            this.swapTranslation.Size = new System.Drawing.Size(65, 55);
            this.swapTranslation.TabIndex = 1;
            this.swapTranslation.Click += new System.EventHandler(this.swapTranslation_Click);
            // 
            // siticoneImageButton2
            // 
            this.siticoneImageButton2.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.siticoneImageButton2.HoverState.ImageSize = new System.Drawing.Size(0, 0);
            this.siticoneImageButton2.Image = ((System.Drawing.Image)(resources.GetObject("siticoneImageButton2.Image")));
            this.siticoneImageButton2.ImageOffset = new System.Drawing.Point(0, 0);
            this.siticoneImageButton2.ImageRotate = 0F;
            this.siticoneImageButton2.ImageSize = new System.Drawing.Size(230, 200);
            this.siticoneImageButton2.Location = new System.Drawing.Point(389, 305);
            this.siticoneImageButton2.Name = "siticoneImageButton2";
            this.siticoneImageButton2.PressedState.ImageSize = new System.Drawing.Size(0, 0);
            this.siticoneImageButton2.Size = new System.Drawing.Size(666, 418);
            this.siticoneImageButton2.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Location = new System.Drawing.Point(245, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(336, 35);
            this.label1.TabIndex = 8;
            this.label1.Text = "MARY\'s TRANSLATOR";
            // 
            // Form1
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(842, 581);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.swapTranslation);
            this.Controls.Add(this.siticonePanel1);
            this.Controls.Add(this.clear);
            this.Controls.Add(this.translateBtn);
            this.Controls.Add(this.comboTranLang);
            this.Controls.Add(this.comboSourceLang);
            this.Controls.Add(this.translatedText);
            this.Controls.Add(this.inputText);
            this.Controls.Add(this.siticoneImageButton2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseUp);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.siticonePanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSource1;
        private Siticone.Desktop.UI.WinForms.SiticoneTextBox inputText;
        private Siticone.Desktop.UI.WinForms.SiticoneTextBox translatedText;
        private Siticone.Desktop.UI.WinForms.SiticoneComboBox comboSourceLang;
        private Siticone.Desktop.UI.WinForms.SiticoneComboBox comboTranLang;
        private Siticone.Desktop.UI.WinForms.SiticoneButton translateBtn;
        private Siticone.Desktop.UI.WinForms.SiticoneButton clear;
        private Siticone.Desktop.UI.WinForms.SiticonePanel siticonePanel1;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton siticoneImageButton1;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton swapTranslation;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton siticoneImageButton2;
        private System.Windows.Forms.Label label1;
    }
}

