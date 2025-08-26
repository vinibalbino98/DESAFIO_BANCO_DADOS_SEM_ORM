namespace BancoSemORM {
    public class Employee {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public double Salary { get; private set; }
        public Department Department { get; private set; }

        public Employee(int id, string name, double salary, Department department) {
            Id = id;
            Name = name;
            Salary = salary;
            Department = department;
        }
    }
}
