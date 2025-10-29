namespace MarsColonization
{
    partial class TripForm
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
            this.eJetComboBox = new System.Windows.Forms.ComboBox();
            this.departureDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.arrivalDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.AddButt = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tripListBox = new System.Windows.Forms.ListBox();
            this.UpdateButt = new System.Windows.Forms.Button();
            this.DeleteButt = new System.Windows.Forms.Button();
            this.clrButt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // eJetComboBox
            // 
            this.eJetComboBox.FormattingEnabled = true;
            this.eJetComboBox.Location = new System.Drawing.Point(335, 74);
            this.eJetComboBox.Name = "eJetComboBox";
            this.eJetComboBox.Size = new System.Drawing.Size(121, 29);
            this.eJetComboBox.TabIndex = 0;
            // 
            // departureDateTimePicker
            // 
            this.departureDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.departureDateTimePicker.Location = new System.Drawing.Point(335, 129);
            this.departureDateTimePicker.Name = "departureDateTimePicker";
            this.departureDateTimePicker.Size = new System.Drawing.Size(200, 29);
            this.departureDateTimePicker.TabIndex = 1;
            // 
            // arrivalDateTimePicker
            // 
            this.arrivalDateTimePicker.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.arrivalDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.arrivalDateTimePicker.Location = new System.Drawing.Point(335, 184);
            this.arrivalDateTimePicker.Name = "arrivalDateTimePicker";
            this.arrivalDateTimePicker.Size = new System.Drawing.Size(200, 29);
            this.arrivalDateTimePicker.TabIndex = 1;
            // 
            // AddButt
            // 
            this.AddButt.Location = new System.Drawing.Point(200, 253);
            this.AddButt.Name = "AddButt";
            this.AddButt.Size = new System.Drawing.Size(93, 32);
            this.AddButt.TabIndex = 2;
            this.AddButt.Text = "Add";
            this.AddButt.UseVisualStyleBackColor = true;
            this.AddButt.Click += new System.EventHandler(this.AddButt_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(203, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "E Jet Code";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(203, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Departure Date";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(203, 190);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Arrival Date";
            // 
            // tripListBox
            // 
            this.tripListBox.FormattingEnabled = true;
            this.tripListBox.ItemHeight = 21;
            this.tripListBox.Location = new System.Drawing.Point(704, 30);
            this.tripListBox.Name = "tripListBox";
            this.tripListBox.Size = new System.Drawing.Size(188, 235);
            this.tripListBox.TabIndex = 4;
            this.tripListBox.SelectedIndexChanged += new System.EventHandler(this.tripListBox_SelectedIndexChanged);
            // 
            // UpdateButt
            // 
            this.UpdateButt.Location = new System.Drawing.Point(299, 253);
            this.UpdateButt.Name = "UpdateButt";
            this.UpdateButt.Size = new System.Drawing.Size(93, 32);
            this.UpdateButt.TabIndex = 5;
            this.UpdateButt.Text = "Update";
            this.UpdateButt.UseVisualStyleBackColor = true;
            this.UpdateButt.Click += new System.EventHandler(this.UpdateButt_Click);
            // 
            // DeleteButt
            // 
            this.DeleteButt.Location = new System.Drawing.Point(398, 253);
            this.DeleteButt.Name = "DeleteButt";
            this.DeleteButt.Size = new System.Drawing.Size(93, 32);
            this.DeleteButt.TabIndex = 6;
            this.DeleteButt.Text = "Delete";
            this.DeleteButt.UseVisualStyleBackColor = true;
            this.DeleteButt.Click += new System.EventHandler(this.DeleteButt_Click);
            // 
            // clrButt
            // 
            this.clrButt.Location = new System.Drawing.Point(497, 253);
            this.clrButt.Name = "clrButt";
            this.clrButt.Size = new System.Drawing.Size(93, 32);
            this.clrButt.TabIndex = 7;
            this.clrButt.Text = "Clear";
            this.clrButt.UseVisualStyleBackColor = true;
            this.clrButt.Click += new System.EventHandler(this.clrButt_Click);
            // 
            // TripForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 545);
            this.Controls.Add(this.clrButt);
            this.Controls.Add(this.DeleteButt);
            this.Controls.Add(this.UpdateButt);
            this.Controls.Add(this.tripListBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AddButt);
            this.Controls.Add(this.arrivalDateTimePicker);
            this.Controls.Add(this.departureDateTimePicker);
            this.Controls.Add(this.eJetComboBox);
            this.Font = new System.Drawing.Font("Segoe UI", 12.18462F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "TripForm";
            this.Text = "Trip Reg";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox eJetComboBox;
        private System.Windows.Forms.DateTimePicker departureDateTimePicker;
        private System.Windows.Forms.DateTimePicker arrivalDateTimePicker;
        private System.Windows.Forms.Button AddButt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox tripListBox;
        private System.Windows.Forms.Button UpdateButt;
        private System.Windows.Forms.Button DeleteButt;
        private System.Windows.Forms.Button clrButt;
    }
}