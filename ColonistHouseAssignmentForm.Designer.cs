namespace MarsColonization
{
    partial class ColonistHouseAssignmentForm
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
            this.houseComboBox = new System.Windows.Forms.ComboBox();
            this.assignButton = new System.Windows.Forms.Button();
            this.assignmentDataGridView = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.assignmentDatePicker = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.assignmentDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // colonistComboBox
            // 
            this.colonistComboBox.FormattingEnabled = true;
            this.colonistComboBox.Location = new System.Drawing.Point(152, 50);
            this.colonistComboBox.Name = "colonistComboBox";
            this.colonistComboBox.Size = new System.Drawing.Size(121, 29);
            this.colonistComboBox.TabIndex = 0;
            // 
            // houseComboBox
            // 
            this.houseComboBox.FormattingEnabled = true;
            this.houseComboBox.Location = new System.Drawing.Point(152, 100);
            this.houseComboBox.Name = "houseComboBox";
            this.houseComboBox.Size = new System.Drawing.Size(121, 29);
            this.houseComboBox.TabIndex = 1;
            // 
            // assignButton
            // 
            this.assignButton.Location = new System.Drawing.Point(152, 198);
            this.assignButton.Name = "assignButton";
            this.assignButton.Size = new System.Drawing.Size(121, 32);
            this.assignButton.TabIndex = 2;
            this.assignButton.Text = "Assign";
            this.assignButton.UseVisualStyleBackColor = true;
            this.assignButton.Click += new System.EventHandler(this.assignButton_Click);
            // 
            // assignmentDataGridView
            // 
            this.assignmentDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.assignmentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.assignmentDataGridView.Location = new System.Drawing.Point(382, 50);
            this.assignmentDataGridView.Name = "assignmentDataGridView";
            this.assignmentDataGridView.Size = new System.Drawing.Size(549, 209);
            this.assignmentDataGridView.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 23);
            this.label1.TabIndex = 4;
            this.label1.Text = "Colonist";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "House";
            // 
            // assignmentDatePicker
            // 
            this.assignmentDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.assignmentDatePicker.Location = new System.Drawing.Point(152, 151);
            this.assignmentDatePicker.Name = "assignmentDatePicker";
            this.assignmentDatePicker.Size = new System.Drawing.Size(200, 29);
            this.assignmentDatePicker.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Assign Date";
            // 
            // ColonistHouseAssignmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 545);
            this.Controls.Add(this.assignmentDatePicker);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.assignmentDataGridView);
            this.Controls.Add(this.assignButton);
            this.Controls.Add(this.houseComboBox);
            this.Controls.Add(this.colonistComboBox);
            this.Font = new System.Drawing.Font("Segoe UI", 12.18462F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ColonistHouseAssignmentForm";
            this.Text = "Colonist-House";
            ((System.ComponentModel.ISupportInitialize)(this.assignmentDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox colonistComboBox;
        private System.Windows.Forms.ComboBox houseComboBox;
        private System.Windows.Forms.Button assignButton;
        private System.Windows.Forms.DataGridView assignmentDataGridView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker assignmentDatePicker;
        private System.Windows.Forms.Label label3;
    }
}