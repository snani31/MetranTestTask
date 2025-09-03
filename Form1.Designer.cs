namespace MetranTestTaskApplication
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.runTestButton = new System.Windows.Forms.Button();
            this.testsComboBox = new System.Windows.Forms.ComboBox();
            this.stopTestButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.applicationStateLabel = new System.Windows.Forms.Label();
            this.identifierEnterTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // runTestButton
            // 
            this.runTestButton.Location = new System.Drawing.Point(12, 199);
            this.runTestButton.Name = "runTestButton";
            this.runTestButton.Size = new System.Drawing.Size(481, 89);
            this.runTestButton.TabIndex = 0;
            this.runTestButton.Text = "Запустить тест";
            this.runTestButton.UseVisualStyleBackColor = true;
            this.runTestButton.Click += new System.EventHandler(this.runTestButton_Click);
            // 
            // testsComboBox
            // 
            this.testsComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.testsComboBox.FormattingEnabled = true;
            this.testsComboBox.Location = new System.Drawing.Point(12, 12);
            this.testsComboBox.Name = "testsComboBox";
            this.testsComboBox.Size = new System.Drawing.Size(121, 21);
            this.testsComboBox.TabIndex = 1;
            // 
            // stopTestButton
            // 
            this.stopTestButton.Enabled = false;
            this.stopTestButton.Location = new System.Drawing.Point(12, 47);
            this.stopTestButton.Name = "stopTestButton";
            this.stopTestButton.Size = new System.Drawing.Size(121, 34);
            this.stopTestButton.TabIndex = 2;
            this.stopTestButton.Text = "Остановить тест";
            this.stopTestButton.UseVisualStyleBackColor = true;
            this.stopTestButton.Click += new System.EventHandler(this.stopTestButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(155, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Строка состояния";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.applicationStateLabel);
            this.panel1.Location = new System.Drawing.Point(159, 47);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(334, 34);
            this.panel1.TabIndex = 4;
            // 
            // applicationStateLabel
            // 
            this.applicationStateLabel.AutoSize = true;
            this.applicationStateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.applicationStateLabel.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.applicationStateLabel.Location = new System.Drawing.Point(12, 7);
            this.applicationStateLabel.Margin = new System.Windows.Forms.Padding(10);
            this.applicationStateLabel.Name = "applicationStateLabel";
            this.applicationStateLabel.Size = new System.Drawing.Size(125, 18);
            this.applicationStateLabel.TabIndex = 0;
            this.applicationStateLabel.Text = "Ожидается ввод";
            // 
            // identifierEnterTextBox
            // 
            this.identifierEnterTextBox.Location = new System.Drawing.Point(12, 159);
            this.identifierEnterTextBox.Name = "identifierEnterTextBox";
            this.identifierEnterTextBox.Size = new System.Drawing.Size(481, 20);
            this.identifierEnterTextBox.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(8, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(344, 24);
            this.label3.TabIndex = 6;
            this.label3.Text = "Введите идентификатор изделия";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(509, 304);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.identifierEnterTextBox);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.stopTestButton);
            this.Controls.Add(this.testsComboBox);
            this.Controls.Add(this.runTestButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button runTestButton;
        private System.Windows.Forms.ComboBox testsComboBox;
        private System.Windows.Forms.Button stopTestButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label applicationStateLabel;
        private System.Windows.Forms.TextBox identifierEnterTextBox;
        private System.Windows.Forms.Label label3;
    }
}

