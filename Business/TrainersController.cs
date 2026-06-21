using Data;
using System.Collections.Generic;
using System.Linq;

namespace Business
{
    public class TrainersController
    {
        private FitnessDbContext context;

        
        public List<Trainer> GetAll()
        {
            using (context = new FitnessDbContext())
            {
                return context.Trainers.ToList();
            }
        }

        
        public Trainer Get(int id)
        {
            using (context = new FitnessDbContext())
            {
                return context.Trainers.Find(id);
            }
        }

        
        public void Add(Trainer trainer)
        {
            using (context = new FitnessDbContext())
            {
                context.Trainers.Add(trainer);
                context.SaveChanges();
            }
        }

        public void Update(Trainer trainer)
        {
            using (context = new FitnessDbContext())
            {
                var item = context.Trainers.Find(trainer.Id);
                if (item != null)
                {
                    context.Entry(item).CurrentValues.SetValues(trainer);
                    context.SaveChanges();
                }
            }
        }

        
        public void Delete(int id)
        {
            using (context = new FitnessDbContext())
            {
                var item = context.Trainers.Find(id);
                if (item != null)
                {
                    context.Trainers.Remove(item);
                    context.SaveChanges();
                }
            }
        }
    }
}