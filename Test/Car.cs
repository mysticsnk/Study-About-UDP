namespace Test
{
    public class Car
    {
        public string Name { get; set; }
        public int MaxSpeed { get; set; }
        public string Number { get; set; }

        public Car(string name, int maxSpeed, string number)
        {
            Name = name;
            MaxSpeed = maxSpeed;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Name} - {Number}\n Max: {MaxSpeed}";
        }
    }
}