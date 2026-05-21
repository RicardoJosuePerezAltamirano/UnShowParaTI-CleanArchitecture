namespace CleanArchitecture.Entities
{
    public class Customer
    {
        private Customer()
        {
            
        }
        public Customer(int id)
        {
            Console.WriteLine("creacion de objeto en Entities");
            this.Id= id;
        }
        public Customer AddName(string name)
        {
            this.Name = name;
            return this;
        }
        public Customer Build()
        {
            return this;
        }
        public int Id { get;  }
        public string Name { get; private set; }
    }
}
