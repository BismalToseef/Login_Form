namespace Custmore_Information_Use_DataBase
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            txtID = new TextBox();
            label3 = new Label();
            txtName = new TextBox();
            label4 = new Label();
            txtContact = new TextBox();
            label5 = new Label();
            label6 = new Label();
            txtAdress = new TextBox();
            chkGender = new ComboBox();
            btnSubmit = new Button();
            errorProvider1 = new ErrorProvider(components);
            errorProvider2 = new ErrorProvider(components);
            errorProvider3 = new ErrorProvider(components);
            errorProvider4 = new ErrorProvider(components);
            errorProvider5 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider5).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(123, 39);
            label1.Name = "label1";
            label1.Size = new Size(280, 50);
            label1.TabIndex = 0;
            label1.Text = "Custmore Data";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(42, 117);
            label2.Name = "label2";
            label2.Size = new Size(141, 30);
            label2.TabIndex = 1;
            label2.Text = "Custmore ID:";
            // 
            // txtID
            // 
            txtID.Location = new Point(237, 118);
            txtID.Name = "txtID";
            txtID.Size = new Size(221, 23);
            txtID.TabIndex = 0;
            txtID.Leave += txtID_Leave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(39, 161);
            label3.Name = "label3";
            label3.Size = new Size(177, 30);
            label3.TabIndex = 1;
            label3.Text = "Custmore Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(237, 162);
            txtName.Name = "txtName";
            txtName.Size = new Size(221, 23);
            txtName.TabIndex = 1;
            txtName.Leave += txtName_Leave;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(38, 206);
            label4.Name = "label4";
            label4.Size = new Size(195, 30);
            label4.TabIndex = 1;
            label4.Text = "Custmore Contact:";
            // 
            // txtContact
            // 
            txtContact.Location = new Point(237, 207);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(221, 23);
            txtContact.TabIndex = 2;
            txtContact.Leave += txtContact_Leave;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(39, 249);
            label5.Name = "label5";
            label5.Size = new Size(191, 30);
            label5.TabIndex = 1;
            label5.Text = "Custmore Gender:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(40, 292);
            label6.Name = "label6";
            label6.Size = new Size(184, 30);
            label6.TabIndex = 1;
            label6.Text = "Custmore Adress:";
            // 
            // txtAdress
            // 
            txtAdress.Location = new Point(237, 293);
            txtAdress.Multiline = true;
            txtAdress.Name = "txtAdress";
            txtAdress.Size = new Size(221, 81);
            txtAdress.TabIndex = 4;
            txtAdress.Leave += txtAdress_Leave;
            // 
            // chkGender
            // 
            chkGender.FormattingEnabled = true;
            chkGender.Items.AddRange(new object[] { "Male", "Female" });
            chkGender.Location = new Point(239, 249);
            chkGender.Name = "chkGender";
            chkGender.Size = new Size(219, 23);
            chkGender.TabIndex = 3;
            chkGender.Leave += chkGender_Leave;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(320, 389);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(138, 49);
            btnSubmit.TabIndex = 5;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // errorProvider2
            // 
            errorProvider2.ContainerControl = this;
            // 
            // errorProvider3
            // 
            errorProvider3.ContainerControl = this;
            // 
            // errorProvider4
            // 
            errorProvider4.ContainerControl = this;
            // 
            // errorProvider5
            // 
            errorProvider5.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(521, 450);
            Controls.Add(btnSubmit);
            Controls.Add(chkGender);
            Controls.Add(txtAdress);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtContact);
            Controls.Add(label4);
            Controls.Add(txtName);
            Controls.Add(label3);
            Controls.Add(txtID);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider3).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider4).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtID;
        private Label label3;
        private TextBox txtName;
        private Label label4;
        private TextBox txtContact;
        private Label label5;
        private Label label6;
        private TextBox txtAdress;
        private ComboBox chkGender;
        private Button btnSubmit;
        private ErrorProvider errorProvider1;
        private ErrorProvider errorProvider2;
        private ErrorProvider errorProvider3;
        private ErrorProvider errorProvider4;
        private ErrorProvider errorProvider5;
    }
}
