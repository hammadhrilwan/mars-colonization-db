namespace MarsColonization
{
    partial class AstronautForm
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
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.qualificationTextBox = new System.Windows.Forms.TextBox();
            this.rankTextBox = new System.Windows.Forms.TextBox();
            this.spaceHoursNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.AddButt = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.astronautListBox = new System.Windows.Forms.ListBox();
            this.UpdateButt = new System.Windows.Forms.Button();
            this.DeleteButt = new System.Windows.Forms.Button();
            this.clrButt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.spaceHoursNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(329, 97);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(100, 29);
            this.nameTextBox.TabIndex = 0;
            // 
            // qualificationTextBox
            // 
            this.qualificationTextBox.Location = new System.Drawing.Point(329, 159);
            this.qualificationTextBox.Name = "qualificationTextBox";
            this.qualificationTextBox.Size = new System.Drawing.Size(100, 29);
            this.qualificationTextBox.TabIndex = 0;
            // 
            // rankTextBox
            // 
            this.rankTextBox.Location = new System.Drawing.Point(329, 226);
            this.rankTextBox.Name = "rankTextBox";
            this.rankTextBox.Size = new System.Drawing.Size(100, 29);
            this.rankTextBox.TabIndex = 0;
            // 
            // spaceHoursNumericUpDown
            // 
            this.spaceHoursNumericUpDown.Location = new System.Drawing.Point(343, 296);
            this.spaceHoursNumericUpDown.Name = "spaceHoursNumericUpDown";
            this.spaceHoursNumericUpDown.Size = new System.Drawing.Size(120, 29);
            this.spaceHoursNumericUpDown.TabIndex = 1;
            // 
            // AddButt
            // 
            this.AddButt.Location = new System.Drawing.Point(759, 314);
            this.AddButt.Name = "AddButt";
            this.AddButt.Size = new System.Drawing.Size(88, 34);
            this.AddButt.TabIndex = 2;
            this.AddButt.Text = "Add";
            this.AddButt.UseVisualStyleBackColor = true;
            this.AddButt.Click += new System.EventHandler(this.AddButt_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(213, 103);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(213, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Qualification";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(213, 226);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Rank";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(213, 296);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "Space Hours";
            // 
            // astronautListBox
            // 
            this.astronautListBox.FormattingEnabled = true;
            this.astronautListBox.ItemHeight = 21;
            this.astronautListBox.Location = new System.Drawing.Point(642, 38);
            this.astronautListBox.Name = "astronautListBox";
            this.astronautListBox.Size = new System.Drawing.Size(205, 256);
            this.astronautListBox.TabIndex = 4;
            this.astronautListBox.SelectedIndexChanged += new System.EventHandler(this.astronautListBox_SelectedIndexChanged);
            // 
            // UpdateButt
            // 
            this.UpdateButt.Location = new System.Drawing.Point(759, 354);
            this.UpdateButt.Name = "UpdateButt";
            this.UpdateButt.Size = new System.Drawing.Size(88, 34);
            this.UpdateButt.TabIndex = 5;
            this.UpdateButt.Text = "Update";
            this.UpdateButt.UseVisualStyleBackColor = true;
            this.UpdateButt.Click += new System.EventHandler(this.UpdateButt_Click);
            // 
            // DeleteButt
            // 
            this.DeleteButt.Location = new System.Drawing.Point(759, 394);
            this.DeleteButt.Name = "DeleteButt";
            this.DeleteButt.Size = new System.Drawing.Size(88, 34);
            this.DeleteButt.TabIndex = 6;
            this.DeleteButt.Text = "Delete";
            this.DeleteButt.UseVisualStyleBackColor = true;
            this.DeleteButt.Click += new System.EventHandler(this.DeleteButt_Click);
            // 
            // clrButt
            // 
            this.clrButt.Location = new System.Drawing.Point(759, 434);
            this.clrButt.Name = "clrButt";
            this.clrButt.Size = new System.Drawing.Size(88, 34);
            this.clrButt.TabIndex = 7;
            this.clrButt.Text = "Clear";
            this.clrButt.UseVisualStyleBackColor = true;
            this.clrButt.Click += new System.EventHandler(this.clrButt_Click);
            // 
            // AstronautForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 545);
            this.Controls.Add(this.clrButt);
            this.Controls.Add(this.DeleteButt);
            this.Controls.Add(this.UpdateButt);
            this.Controls.Add(this.astronautListBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AddButt);
            this.Controls.Add(this.spaceHoursNumericUpDown);
            this.Controls.Add(this.rankTextBox);
            this.Controls.Add(this.qualificationTextBox);
            this.Controls.Add(this.nameTextBox);
            this.Font = new System.Drawing.Font("Segoe UI", 12.18462F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AstronautForm";
            this.Text = "Astronaut";
            ((System.ComponentModel.ISupportInitialize)(this.spaceHoursNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox qualificationTextBox;
        private System.Windows.Forms.TextBox rankTextBox;
        private System.Windows.Forms.NumericUpDown spaceHoursNumericUpDown;
        private System.Windows.Forms.Button AddButt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox astronautListBox;
        private System.Windows.Forms.Button UpdateButt;
        private System.Windows.Forms.Button DeleteButt;
        private System.Windows.Forms.Button clrButt;
    }
}