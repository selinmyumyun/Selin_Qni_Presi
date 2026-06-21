using Business;
using Data;
using System;
using System.Windows.Forms;

namespace Presentation
{
    public partial class Form1 : Form
    {
        private ExercisesController exercisesController = new ExercisesController();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridViewExercises.DataSource = null;
            dataGridViewExercises.DataSource = exercisesController.GetAll();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Exercise exercise = new Exercise
            {
                Name = txtName.Text,
                TargetMuscleGroup = txtMuscle.Text,
                DifficultyLevel = txtDifficulty.Text,
                EquipmentNeeded = txtEquipment.Text,
                CaloriesBurnedPerMinute = int.Parse(txtCalories.Text)
            };

            exercisesController.Add(exercise);
            RefreshGrid();
            ClearTextBoxes();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewExercises.SelectedRows.Count > 0)
            {
                int id = int.Parse(dataGridViewExercises.SelectedRows[0].Cells[0].Value.ToString());
                Exercise exercise = new Exercise
                {
                    Id = id,
                    Name = txtName.Text,
                    TargetMuscleGroup = txtMuscle.Text,
                    DifficultyLevel = txtDifficulty.Text,
                    EquipmentNeeded = txtEquipment.Text,
                    CaloriesBurnedPerMinute = int.Parse(txtCalories.Text)
                };

                exercisesController.Update(exercise);
                RefreshGrid();
                ClearTextBoxes();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewExercises.SelectedRows.Count > 0)
            {
                int id = int.Parse(dataGridViewExercises.SelectedRows[0].Cells[0].Value.ToString());
                exercisesController.Delete(id);
                RefreshGrid();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void ClearTextBoxes()
        {
            txtName.Clear();
            txtMuscle.Clear();
            txtDifficulty.Clear();
            txtEquipment.Clear();
            txtCalories.Clear();
        }
    }
}