namespace Clinic_Appointment_Application
{
    partial class addReception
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            addRecptionPanel = new Panel();
            addRceptionistErrorLbl = new Label();
            label3 = new Label();
            addRceptionistNameTxt = new TextBox();
            label2 = new Label();
            addRceptionistPasswordTxt = new TextBox();
            label1 = new Label();
            addRceptionistBtn = new Button();
            addeRceptionistTxtID = new TextBox();
            addRecptionPanel.SuspendLayout();
            SuspendLayout();
            // 
            // addRecptionPanel
            // 
            addRecptionPanel.BackColor = Color.FromArgb(251, 239, 239);
            addRecptionPanel.Controls.Add(addRceptionistErrorLbl);
            addRecptionPanel.Controls.Add(label3);
            addRecptionPanel.Controls.Add(addRceptionistNameTxt);
            addRecptionPanel.Controls.Add(label2);
            addRecptionPanel.Controls.Add(addRceptionistPasswordTxt);
            addRecptionPanel.Controls.Add(label1);
            addRecptionPanel.Controls.Add(addRceptionistBtn);
            addRecptionPanel.Controls.Add(addeRceptionistTxtID);
            addRecptionPanel.Dock = DockStyle.Fill;
            addRecptionPanel.Location = new Point(0, 0);
            addRecptionPanel.Name = "addRecptionPanel";
            addRecptionPanel.Size = new Size(1139, 738);
            addRecptionPanel.TabIndex = 0;
            addRecptionPanel.Paint += addRecptionPanel_Paint;
            // 
            // addRceptionistErrorLbl
            // 
            addRceptionistErrorLbl.Anchor = AnchorStyles.None;
            addRceptionistErrorLbl.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            addRceptionistErrorLbl.ForeColor = Color.Red;
            addRceptionistErrorLbl.Location = new Point(401, 171);
            addRceptionistErrorLbl.Name = "addRceptionistErrorLbl";
            addRceptionistErrorLbl.Size = new Size(377, 52);
            addRceptionistErrorLbl.TabIndex = 25;
            addRceptionistErrorLbl.Text = "label3";
            addRceptionistErrorLbl.TextAlign = ContentAlignment.MiddleCenter;
            addRceptionistErrorLbl.Click += addRceptionistErrorLbl_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(401, 328);
            label3.Name = "label3";
            label3.Size = new Size(169, 24);
            label3.TabIndex = 22;
            label3.Text = "Rceptionist Name";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // addRceptionistNameTxt
            // 
            addRceptionistNameTxt.Anchor = AnchorStyles.None;
            addRceptionistNameTxt.Location = new Point(576, 325);
            addRceptionistNameTxt.Name = "addRceptionistNameTxt";
            addRceptionistNameTxt.Size = new Size(202, 27);
            addRceptionistNameTxt.TabIndex = 21;
            addRceptionistNameTxt.TextChanged += addRceptionistNameTxt_TextChanged;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(401, 400);
            label2.Name = "label2";
            label2.Size = new Size(169, 24);
            label2.TabIndex = 20;
            label2.Text = "Rceptionist Password";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Click += label2_Click;
            // 
            // addRceptionistPasswordTxt
            // 
            addRceptionistPasswordTxt.Anchor = AnchorStyles.None;
            addRceptionistPasswordTxt.Location = new Point(576, 400);
            addRceptionistPasswordTxt.Name = "addRceptionistPasswordTxt";
            addRceptionistPasswordTxt.Size = new Size(202, 27);
            addRceptionistPasswordTxt.TabIndex = 19;
            addRceptionistPasswordTxt.TextChanged += addRceptionistPasswordTxt_TextChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(401, 249);
            label1.Name = "label1";
            label1.Size = new Size(169, 24);
            label1.TabIndex = 18;
            label1.Text = "Rceptionist ID";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // addRceptionistBtn
            // 
            addRceptionistBtn.Anchor = AnchorStyles.None;
            addRceptionistBtn.BackColor = Color.FromArgb(249, 223, 223);
            addRceptionistBtn.FlatAppearance.BorderColor = Color.White;
            addRceptionistBtn.FlatAppearance.BorderSize = 2;
            addRceptionistBtn.FlatStyle = FlatStyle.Flat;
            addRceptionistBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            addRceptionistBtn.ForeColor = SystemColors.ControlDarkDark;
            addRceptionistBtn.Location = new Point(519, 522);
            addRceptionistBtn.Name = "addRceptionistBtn";
            addRceptionistBtn.Size = new Size(174, 51);
            addRceptionistBtn.TabIndex = 16;
            addRceptionistBtn.Text = "Add Rceptionist";
            addRceptionistBtn.UseVisualStyleBackColor = false;
            addRceptionistBtn.Click += addRceptionistBtn_Click;
            // 
            // addeRceptionistTxtID
            // 
            addeRceptionistTxtID.Anchor = AnchorStyles.None;
            addeRceptionistTxtID.Location = new Point(576, 249);
            addeRceptionistTxtID.Name = "addeRceptionistTxtID";
            addeRceptionistTxtID.Size = new Size(202, 27);
            addeRceptionistTxtID.TabIndex = 17;
            addeRceptionistTxtID.TextChanged += addeRceptionistTxtID_TextChanged;
            // 
            // addReception
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(addRecptionPanel);
            Name = "addReception";
            Size = new Size(1139, 738);
            addRecptionPanel.ResumeLayout(false);
            addRecptionPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel addRecptionPanel;
        private Label addRceptionistErrorLbl;
        private Label label3;
        private TextBox addRceptionistNameTxt;
        private Label label2;
        private TextBox addRceptionistPasswordTxt;
        private Label label1;
        private Button addRceptionistBtn;
        private TextBox addeRceptionistTxtID;
    }
}
