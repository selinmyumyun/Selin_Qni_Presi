namespace Data
{
    public class WorkoutProgram
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Goal { get; set; }
        public int DurationWeeks { get; set; }
        public int TrainerId { get; set; }
        public decimal Price { get; set; }

        public Trainer Trainer { get; set; }
    }
}