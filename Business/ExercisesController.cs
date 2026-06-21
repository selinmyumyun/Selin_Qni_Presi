using Data;
using System.Collections.Generic;
using System.Linq;

namespace Business
{
    public class ExercisesController
    {
        private FitnessDbContext context;

        public List<Exercise> GetAll()
        {
            using (context = new FitnessDbContext())
            {
                return context.Exercises.ToList();
            }
        }

        public Exercise Get(int id)
        {
            using (context = new FitnessDbContext())
            {
                return context.Exercises.Find(id);
            }
        }

        public void Add(Exercise exercise)
        {
            using (context = new FitnessDbContext())
            {
                context.Exercises.Add(exercise);
                context.SaveChanges();
            }
        }

        public void Update(Exercise exercise)
        {
            using (context = new FitnessDbContext())
            {
                var item = context.Exercises.Find(exercise.Id);
                if (item != null)
                {
                    context.Entry(item).CurrentValues.SetValues(exercise);
                    context.SaveChanges();
                }
            }
        }

        public void Delete(int id)
        {
            using (context = new FitnessDbContext())
            {
                var item = context.Exercises.Find(id);
                if (item != null)
                {
                    context.Exercises.Remove(item);
                    context.SaveChanges();
                }
            }
        }
    }
}