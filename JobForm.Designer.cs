namespace MarsColonization
{
    partial class JobForm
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
            this.jobNameTextBox = new System.Windows.Forms.TextBox();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.AddButt = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.UpdateButt = new System.Windows.Forms.Button();
            this.DeleteButt = new System.Windows.Forms.Button();
            this.clrButt = new System.Windows.Forms.Button();
            this.jobListBox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // jobNameTextBox
            // 
            this.jobNameTextBox.Location = new System.Drawing.Point(319, 86);
            this.jobNameTextBox.Name = "jobNameTextBox";
            this.jobNameTextBox.Size = new System.Drawing.Size(100, 29);
            this.jobNameTextBox.TabIndex = 0;
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.Location = new System.Drawing.Point(319, 145);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(321, 29);
            this.descriptionTextBox.TabIndex = 0;
            // 
            // AddButt
            // 
            this.AddButt.Location = new System.Drawing.Point(152, 223);
            this.AddButt.Name = "AddButt";
            this.AddButt.Size = new System.Drawing.Size(100, 37);
            this.AddButt.TabIndex = 1;
            this.AddButt.Text = "Add";
            this.AddButt.UseVisualStyleBackColor = true;
            this.AddButt.Click += new System.EventHandler(this.AddButt_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(227, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Job";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(148, 151);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Job Description";
            // 
            // UpdateButt
            // 
            this.UpdateButt.Location = new System.Drawing.Point(258, 223);
            this.UpdateButt.Name = "UpdateButt";
            this.UpdateButt.Size = new System.Drawing.Size(100, 37);
            this.UpdateButt.TabIndex = 3;
            this.UpdateButt.Text = "Update";
            this.UpdateButt.UseVisualStyleBackColor = true;
            this.UpdateButt.Click += new System.EventHandler(this.UpdateButt_Click);
            // 
            // DeleteButt
            // 
            this.DeleteButt.Location = new System.Drawing.Point(364, 223);
            this.DeleteButt.Name = "DeleteButt";
            this.DeleteButt.Size = new System.Drawing.Size(100, 37);
            this.DeleteButt.TabIndex = 4;
            this.DeleteButt.Text = "Delete";
            this.DeleteButt.UseVisualStyleBackColor = true;
            this.DeleteButt.Click += new System.EventHandler(this.DeleteButt_Click);
            // 
            // clrButt
            // 
            this.clrButt.Location = new System.Drawing.Point(470, 223);
            this.clrButt.Name = "clrButt";
            this.clrButt.Size = new System.Drawing.Size(100, 37);
            this.clrButt.TabIndex = 5;
            this.clrButt.Text = "Clear";
            this.clrButt.UseVisualStyleBackColor = true;
            this.clrButt.Click += new System.EventHandler(this.clrButt_Click);
            // 
            // jobListBox
            // 
            this.jobListBox.FormattingEnabled = true;
            this.jobListBox.ItemHeight = 21;
            this.jobListBox.Location = new System.Drawing.Point(706, 86);
            this.jobListBox.Name = "jobListBox";
            this.jobListBox.Size = new System.Drawing.Size(182, 235);
            this.jobListBox.TabIndex = 6;
            this.jobListBox.SelectedIndexChanged += new System.EventHandler(this.jobListBox_SelectedIndexChanged);
            // 
            // JobForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 545);
            this.Controls.Add(this.jobListBox);
            this.Controls.Add(this.clrButt);
            this.Controls.Add(this.DeleteButt);
            this.Controls.Add(this.UpdateButt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AddButt);
            this.Controls.Add(this.descriptionTextBox);
            this.Controls.Add(this.jobNameTextBox);
            this.Font = new System.Drawing.Font("Segoe UI", 12.18462F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "JobForm";
            this.Text = "Job Reg";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox jobNameTextBox;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.Button AddButt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button UpdateButt;
        private System.Windows.Forms.Button DeleteButt;
        private System.Windows.Forms.Button clrButt;
        private System.Windows.Forms.ListBox jobListBox;
    }
}