namespace MarsColonization
{
    partial class HouseForm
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
            this.lotNumberTextBox = new System.Windows.Forms.TextBox();
            this.numberOfRoomsNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.squareFeetNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.AddButt = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.houseListBox = new System.Windows.Forms.ListBox();
            this.UpdateButt = new System.Windows.Forms.Button();
            this.DeleteButt = new System.Windows.Forms.Button();
            this.clrButt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numberOfRoomsNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.squareFeetNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // lotNumberTextBox
            // 
            this.lotNumberTextBox.Location = new System.Drawing.Point(334, 55);
            this.lotNumberTextBox.Name = "lotNumberTextBox";
            this.lotNumberTextBox.Size = new System.Drawing.Size(100, 29);
            this.lotNumberTextBox.TabIndex = 0;
            // 
            // numberOfRoomsNumericUpDown
            // 
            this.numberOfRoomsNumericUpDown.Location = new System.Drawing.Point(323, 107);
            this.numberOfRoomsNumericUpDown.Name = "numberOfRoomsNumericUpDown";
            this.numberOfRoomsNumericUpDown.Size = new System.Drawing.Size(120, 29);
            this.numberOfRoomsNumericUpDown.TabIndex = 1;
            // 
            // squareFeetNumericUpDown
            // 
            this.squareFeetNumericUpDown.Location = new System.Drawing.Point(323, 160);
            this.squareFeetNumericUpDown.Name = "squareFeetNumericUpDown";
            this.squareFeetNumericUpDown.Size = new System.Drawing.Size(120, 29);
            this.squareFeetNumericUpDown.TabIndex = 1;
            // 
            // AddButt
            // 
            this.AddButt.Location = new System.Drawing.Point(166, 224);
            this.AddButt.Name = "AddButt";
            this.AddButt.Size = new System.Drawing.Size(100, 35);
            this.AddButt.TabIndex = 2;
            this.AddButt.Text = "Add";
            this.AddButt.UseVisualStyleBackColor = true;
            this.AddButt.Click += new System.EventHandler(this.AddButt_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(164, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Lot Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(164, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(153, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Number Of Rooms";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(164, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Square Feet";
            // 
            // houseListBox
            // 
            this.houseListBox.FormattingEnabled = true;
            this.houseListBox.ItemHeight = 21;
            this.houseListBox.Location = new System.Drawing.Point(651, 83);
            this.houseListBox.Name = "houseListBox";
            this.houseListBox.Size = new System.Drawing.Size(175, 214);
            this.houseListBox.TabIndex = 4;
            this.houseListBox.SelectedIndexChanged += new System.EventHandler(this.houseListBox_SelectedIndexChanged);
            // 
            // UpdateButt
            // 
            this.UpdateButt.Location = new System.Drawing.Point(272, 224);
            this.UpdateButt.Name = "UpdateButt";
            this.UpdateButt.Size = new System.Drawing.Size(100, 35);
            this.UpdateButt.TabIndex = 5;
            this.UpdateButt.Text = "Update";
            this.UpdateButt.UseVisualStyleBackColor = true;
            this.UpdateButt.Click += new System.EventHandler(this.UpdateButt_Click);
            // 
            // DeleteButt
            // 
            this.DeleteButt.Location = new System.Drawing.Point(378, 224);
            this.DeleteButt.Name = "DeleteButt";
            this.DeleteButt.Size = new System.Drawing.Size(100, 35);
            this.DeleteButt.TabIndex = 6;
            this.DeleteButt.Text = "Delete";
            this.DeleteButt.UseVisualStyleBackColor = true;
            this.DeleteButt.Click += new System.EventHandler(this.DeleteButt_Click);
            // 
            // clrButt
            // 
            this.clrButt.Location = new System.Drawing.Point(484, 224);
            this.clrButt.Name = "clrButt";
            this.clrButt.Size = new System.Drawing.Size(100, 35);
            this.clrButt.TabIndex = 7;
            this.clrButt.Text = "Clear";
            this.clrButt.UseVisualStyleBackColor = true;
            this.clrButt.Click += new System.EventHandler(this.clrButt_Click);
            // 
            // HouseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 545);
            this.Controls.Add(this.clrButt);
            this.Controls.Add(this.DeleteButt);
            this.Controls.Add(this.UpdateButt);
            this.Controls.Add(this.houseListBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AddButt);
            this.Controls.Add(this.squareFeetNumericUpDown);
            this.Controls.Add(this.numberOfRoomsNumericUpDown);
            this.Controls.Add(this.lotNumberTextBox);
            this.Font = new System.Drawing.Font("Segoe UI", 12.18462F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "HouseForm";
            this.Text = "House Reg";
            ((System.ComponentModel.ISupportInitialize)(this.numberOfRoomsNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.squareFeetNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox lotNumberTextBox;
        private System.Windows.Forms.NumericUpDown numberOfRoomsNumericUpDown;
        private System.Windows.Forms.NumericUpDown squareFeetNumericUpDown;
        private System.Windows.Forms.Button AddButt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox houseListBox;
        private System.Windows.Forms.Button UpdateButt;
        private System.Windows.Forms.Button DeleteButt;
        private System.Windows.Forms.Button clrButt;
    }
}