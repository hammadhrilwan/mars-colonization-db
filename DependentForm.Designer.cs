namespace MarsColonization
{
    partial class DependentForm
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
            this.colonistComboBox = new System.Windows.Forms.ComboBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.dobDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.AddButt = new System.Windows.Forms.Button();
            this.genderComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.relationshipTextBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dependentListBox = new System.Windows.Forms.ListBox();
            this.UpdateButt = new System.Windows.Forms.Button();
            this.DeleteButt = new System.Windows.Forms.Button();
            this.clrButt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // colonistComboBox
            // 
            this.colonistComboBox.FormattingEnabled = true;
            this.colonistComboBox.Location = new System.Drawing.Point(290, 101);
            this.colonistComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.colonistComboBox.Name = "colonistComboBox";
            this.colonistComboBox.Size = new System.Drawing.Size(180, 29);
            this.colonistComboBox.TabIndex = 0;
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(290, 152);
            this.nameTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(148, 29);
            this.nameTextBox.TabIndex = 1;
            // 
            // dobDateTimePicker
            // 
            this.dobDateTimePicker.Location = new System.Drawing.Point(290, 275);
            this.dobDateTimePicker.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dobDateTimePicker.Name = "dobDateTimePicker";
            this.dobDateTimePicker.Size = new System.Drawing.Size(298, 29);
            this.dobDateTimePicker.TabIndex = 2;
            // 
            // AddButt
            // 
            this.AddButt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddButt.Location = new System.Drawing.Point(757, 245);
            this.AddButt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.AddButt.Name = "AddButt";
            this.AddButt.Size = new System.Drawing.Size(112, 37);
            this.AddButt.TabIndex = 3;
            this.AddButt.Text = "Add";
            this.AddButt.UseVisualStyleBackColor = true;
            this.AddButt.Click += new System.EventHandler(this.AddButt_Click);
            // 
            // genderComboBox
            // 
            this.genderComboBox.FormattingEnabled = true;
            this.genderComboBox.Location = new System.Drawing.Point(290, 214);
            this.genderComboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.genderComboBox.Name = "genderComboBox";
            this.genderComboBox.Size = new System.Drawing.Size(180, 29);
            this.genderComboBox.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(156, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 21);
            this.label1.TabIndex = 4;
            this.label1.Text = "Colonist";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(156, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 21);
            this.label2.TabIndex = 4;
            this.label2.Text = "Dependent name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(156, 222);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 21);
            this.label3.TabIndex = 4;
            this.label3.Text = "Gender";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(156, 275);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 21);
            this.label4.TabIndex = 4;
            this.label4.Text = "Date of Birth";
            // 
            // relationshipTextBox
            // 
            this.relationshipTextBox.Location = new System.Drawing.Point(290, 314);
            this.relationshipTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.relationshipTextBox.Name = "relationshipTextBox";
            this.relationshipTextBox.Size = new System.Drawing.Size(148, 29);
            this.relationshipTextBox.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(156, 322);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 21);
            this.label5.TabIndex = 4;
            this.label5.Text = "Relationship";
            // 
            // dependentListBox
            // 
            this.dependentListBox.FormattingEnabled = true;
            this.dependentListBox.ItemHeight = 21;
            this.dependentListBox.Location = new System.Drawing.Point(622, 66);
            this.dependentListBox.Name = "dependentListBox";
            this.dependentListBox.Size = new System.Drawing.Size(265, 151);
            this.dependentListBox.TabIndex = 5;
            this.dependentListBox.SelectedIndexChanged += new System.EventHandler(this.dependentListBox_SelectedIndexChanged);
            // 
            // UpdateButt
            // 
            this.UpdateButt.Location = new System.Drawing.Point(757, 301);
            this.UpdateButt.Name = "UpdateButt";
            this.UpdateButt.Size = new System.Drawing.Size(112, 37);
            this.UpdateButt.TabIndex = 6;
            this.UpdateButt.Text = "Update";
            this.UpdateButt.UseVisualStyleBackColor = true;
            this.UpdateButt.Click += new System.EventHandler(this.UpdateButt_Click);
            // 
            // DeleteButt
            // 
            this.DeleteButt.Location = new System.Drawing.Point(757, 355);
            this.DeleteButt.Name = "DeleteButt";
            this.DeleteButt.Size = new System.Drawing.Size(112, 37);
            this.DeleteButt.TabIndex = 7;
            this.DeleteButt.Text = "Delete";
            this.DeleteButt.UseVisualStyleBackColor = true;
            this.DeleteButt.Click += new System.EventHandler(this.DeleteButt_Click);
            // 
            // clrButt
            // 
            this.clrButt.Location = new System.Drawing.Point(757, 408);
            this.clrButt.Name = "clrButt";
            this.clrButt.Size = new System.Drawing.Size(112, 37);
            this.clrButt.TabIndex = 8;
            this.clrButt.Text = "Clear";
            this.clrButt.UseVisualStyleBackColor = true;
            this.clrButt.Click += new System.EventHandler(this.clrButt_Click);
            // 
            // DependentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 545);
            this.Controls.Add(this.clrButt);
            this.Controls.Add(this.DeleteButt);
            this.Controls.Add(this.UpdateButt);
            this.Controls.Add(this.dependentListBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AddButt);
            this.Controls.Add(this.dobDateTimePicker);
            this.Controls.Add(this.relationshipTextBox);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.genderComboBox);
            this.Controls.Add(this.colonistComboBox);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "DependentForm";
            this.Text = "Dependent Reg";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox colonistComboBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.DateTimePicker dobDateTimePicker;
        private System.Windows.Forms.Button AddButt;
        private System.Windows.Forms.ComboBox genderComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox relationshipTextBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox dependentListBox;
        private System.Windows.Forms.Button UpdateButt;
        private System.Windows.Forms.Button DeleteButt;
        private System.Windows.Forms.Button clrButt;
    }
}