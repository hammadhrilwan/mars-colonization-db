namespace MarsColonization
{
    partial class ColonistTripAssignmentForm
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
            this.tripComboBox = new System.Windows.Forms.ComboBox();
            this.assignButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.assignmentDataGridView = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.assignmentDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // colonistComboBox
            // 
            this.colonistComboBox.FormattingEnabled = true;
            this.colonistComboBox.Location = new System.Drawing.Point(217, 67);
            this.colonistComboBox.Name = "colonistComboBox";
            this.colonistComboBox.Size = new System.Drawing.Size(121, 29);
            this.colonistComboBox.TabIndex = 0;
            // 
            // tripComboBox
            // 
            this.tripComboBox.FormattingEnabled = true;
            this.tripComboBox.Location = new System.Drawing.Point(217, 125);
            this.tripComboBox.Name = "tripComboBox";
            this.tripComboBox.Size = new System.Drawing.Size(121, 29);
            this.tripComboBox.TabIndex = 1;
            // 
            // assignButton
            // 
            this.assignButton.Location = new System.Drawing.Point(219, 179);
            this.assignButton.Name = "assignButton";
            this.assignButton.Size = new System.Drawing.Size(119, 34);
            this.assignButton.TabIndex = 2;
            this.assignButton.Text = "Assign";
            this.assignButton.UseVisualStyleBackColor = true;
            this.assignButton.Click += new System.EventHandler(this.assignButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(121, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Colonist";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(121, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Trip";
            // 
            // assignmentDataGridView
            // 
            this.assignmentDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.assignmentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.assignmentDataGridView.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.assignmentDataGridView.Location = new System.Drawing.Point(0, 274);
            this.assignmentDataGridView.Name = "assignmentDataGridView";
            this.assignmentDataGridView.Size = new System.Drawing.Size(943, 271);
            this.assignmentDataGridView.TabIndex = 4;
            // 
            // ColonistTripAssignmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 545);
            this.Controls.Add(this.assignmentDataGridView);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.assignButton);
            this.Controls.Add(this.tripComboBox);
            this.Controls.Add(this.colonistComboBox);
            this.Font = new System.Drawing.Font("Segoe UI", 12.18462F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ColonistTripAssignmentForm";
            this.Text = "Colonist-Trip";
            ((System.ComponentModel.ISupportInitialize)(this.assignmentDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox colonistComboBox;
        private System.Windows.Forms.ComboBox tripComboBox;
        private System.Windows.Forms.Button assignButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView assignmentDataGridView;
    }
}