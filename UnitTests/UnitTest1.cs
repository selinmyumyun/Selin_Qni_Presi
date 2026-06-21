using Business;
using Data;
using NUnit.Framework;
using System.Linq;

namespace UnitTests
{
    [TestFixture]
    public class ExerciseTests
    {
        private ExercisesController controller;

        [SetUp]
        public void Setup()
        {
            controller = new ExercisesController();
        }

        [Test]
        public void TestAddExercise()
        {
            var exercise = new Exercise
            {
                Name = "Тест Упражнение",
                TargetMuscleGroup = "Кардио",
                DifficultyLevel = "Лесно",
                EquipmentNeeded = "Няма",
                CaloriesBurnedPerMinute = 10
            };

            controller.Add(exercise);

            var list = controller.GetAll();
            var found = list.FirstOrDefault(x => x.Name == "Тест Упражнение");

            Assert.IsNotNull(found);

            
            controller.Delete(found.Id);
        }
    }
}