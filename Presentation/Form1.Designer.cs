namespace Presentation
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
            dataGridViewExercises = new DataGridView();
            txtName = new TextBox();
            txtMuscle = new TextBox();
            txtDifficulty = new TextBox();
            txtEquipment = new TextBox();
            txtCalories = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnCreate = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewExercises).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewExercises
            // 
            dataGridViewExercises.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewExercises.Location = new Point(497, 43);
            dataGridViewExercises.Name = "dataGridViewExercises";
            dataGridViewExercises.RowHeadersWidth = 51;
            dataGridViewExercises.Size = new Size(300, 188);
            dataGridViewExercises.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(187, 25);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 1;
            // 
            // txtMuscle
            // 
            txtMuscle.Location = new Point(187, 71);
            txtMuscle.Name = "txtMuscle";
            txtMuscle.Size = new Size(125, 27);
            txtMuscle.TabIndex = 2;
            // 
            // txtDifficulty
            // 
            txtDifficulty.Location = new Point(187, 118);
            txtDifficulty.Name = "txtDifficulty";
            txtDifficulty.Size = new Size(125, 27);
            txtDifficulty.TabIndex = 3;
            // 
            // txtEquipment
            // 
            txtEquipment.Location = new Point(187, 172);
            txtEquipment.Name = "txtEquipment";
            txtEquipment.Size = new Size(125, 27);
            txtEquipment.TabIndex = 4;
            // 
            // txtCalories
            // 
            txtCalories.Location = new Point(187, 220);
            txtCalories.Name = "txtCalories";
            txtCalories.Size = new Size(125, 27);
            txtCalories.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 32);
            label1.Name = "label1";
            label1.Size = new Size(154, 20);
            label1.TabIndex = 6;
            label1.Text = "Име на упражнение:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 78);
            label2.Name = "label2";
            label2.Size = new Size(121, 20);
            label2.TabIndex = 7;
            label2.Text = "Мускулна група:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 121);
            label3.Name = "label3";
            label3.Size = new Size(135, 20);
            label3.TabIndex = 8;
            label3.Text = "Ниво на трудност:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 175);
            label4.Name = "label4";
            label4.Size = new Size(98, 20);
            label4.TabIndex = 9;
            label4.Text = "Оборудване:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 223);
            label5.Name = "label5";
            label5.Size = new Size(178, 20);
            label5.TabIndex = 10;
            label5.Text = "Изгорени калории/мин:";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(349, 22);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(94, 33);
            btnCreate.TabIndex = 11;
            btnCreate.Text = "Добави";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(349, 70);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 28);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Обнови";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(349, 117);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Изтрий";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(349, 171);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(142, 29);
            btnRefresh.TabIndex = 14;
            btnRefresh.Text = "Обнови списъка";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnCreate);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCalories);
            Controls.Add(txtEquipment);
            Controls.Add(txtDifficulty);
            Controls.Add(txtMuscle);
            Controls.Add(txtName);
            Controls.Add(dataGridViewExercises);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewExercises).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewExercises;
        private TextBox txtName;
        private TextBox txtMuscle;
        private TextBox txtDifficulty;
        private TextBox txtEquipment;
        private TextBox txtCalories;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnCreate;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
    }
}
