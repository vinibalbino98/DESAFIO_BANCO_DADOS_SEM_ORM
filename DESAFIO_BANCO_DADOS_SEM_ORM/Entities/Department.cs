using System.Collections.Generic;

namespace BancoSemORM {
    public class Department {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public List<Employee> Employees { get; private set; }

        public Department(int id, string name) {
            Id = id;
            Name = name;
            Employees = new List<Employee>();
        }

        public void AddEmployee(Employee employee) {
            Employees.Add(employee);
        }
    }
}
