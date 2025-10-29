namespace MarsColonization
{
    partial class AstronautEJetAssignmentForm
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
            this.astronautComboBox = new System.Windows.Forms.ComboBox();
            this.eJetComboBox = new System.Windows.Forms.ComboBox();
            this.assignButton = new System.Windows.Forms.Button();
            this.assignmentDataGridView = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.assignmentDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // astronautComboBox
            // 
            this.astronautComboBox.FormattingEnabled = true;
            this.astronautComboBox.Location = new System.Drawing.Point(124, 41);
            this.astronautComboBox.Name = "astronautComboBox";
            this.astronautComboBox.Size = new System.Drawing.Size(121, 29);
            this.astronautComboBox.TabIndex = 0;
            // 
            // eJetComboBox
            // 
            this.eJetComboBox.FormattingEnabled = true;
            this.eJetComboBox.Location = new System.Drawing.Point(124, 85);
            this.eJetComboBox.Name = "eJetComboBox";
            this.eJetComboBox.Size = new System.Drawing.Size(121, 29);
            this.eJetComboBox.TabIndex = 1;
            // 
            // assignButton
            // 
            this.assignButton.Location = new System.Drawing.Point(124, 136);
            this.assignButton.Name = "assignButton";
            this.assignButton.Size = new System.Drawing.Size(121, 30);
            this.assignButton.TabIndex = 2;
            this.assignButton.Text = "Assign";
            this.assignButton.UseVisualStyleBackColor = true;
            this.assignButton.Click += new System.EventHandler(this.assignButton_Click);
            // 
            // assignmentDataGridView
            // 
            this.assignmentDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.assignmentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.assignmentDataGridView.Location = new System.Drawing.Point(373, 25);
            this.assignmentDataGridView.Name = "assignmentDataGridView";
            this.assignmentDataGridView.Size = new System.Drawing.Size(488, 268);
            this.assignmentDataGridView.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 23);
            this.label1.TabIndex = 4;
            this.label1.Text = "Astronaut";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "E-Jet";
            // 
            // AstronautEJetAssignmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(943, 545);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.assignmentDataGridView);
            this.Controls.Add(this.assignButton);
            this.Controls.Add(this.eJetComboBox);
            this.Controls.Add(this.astronautComboBox);
            this.Font = new System.Drawing.Font("Segoe UI", 12.18462F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AstronautEJetAssignmentForm";
            this.Text = "Astronaut-EJet";
            ((System.ComponentModel.ISupportInitialize)(this.assignmentDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox astronautComboBox;
        private System.Windows.Forms.ComboBox eJetComboBox;
        private System.Windows.Forms.Button assignButton;
        private System.Windows.Forms.DataGridView assignmentDataGridView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}