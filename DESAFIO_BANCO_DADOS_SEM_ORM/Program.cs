using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BancoSemORM {
    class Program {
        static void Main(string[] args) {
            string[] records = {
                "57,Vendas,8032,Meire Silva,8000.0,57",
                "32,Estoque,4368,Dom Dias,7000.0,32",
                "57,Vendas,3298,Pedro Neto,8500.0,57",
                "57,Vendas,8639,Carol Souza,9000.0,57",
                "18,Marketing,6421,Davi Souto,7500.0,18",
                "32,Estoque,7523,Lara Matos,8000.0,32",
                "18,Marketing,2732,Bob Costa,6500.0,18"
            };

            List<Department> departments = ConvertRecords(records);

            foreach(Department dept in departments) {
                Console.WriteLine($"{dept.Name}:");
                foreach(Employee emp in dept.Employees) {
                    Console.WriteLine($"  {emp.Id}: {emp.Name}, $ {emp.Salary.ToString("F2", CultureInfo.InvariantCulture)}");
                }
            }
        }

        public static List<Department> ConvertRecords(string[] records) {
            Dictionary<int, Department> deptMap = new Dictionary<int, Department>();
            List<Department> result = new List<Department>();

            foreach(string record in records) {
                string[] fields = record.Split(',');

                int deptId = int.Parse(fields[0]);
                string deptName = fields[1];
                int empId = int.Parse(fields[2]);
                string empName = fields[3];
                double empSalary = double.Parse(fields[4], CultureInfo.InvariantCulture);

                Department dept;
                if(!deptMap.ContainsKey(deptId)) {
                    dept = new Department(deptId, deptName);
                    deptMap[deptId] = dept;
                    result.Add(dept);
                }
                else {
                    dept = deptMap[deptId];
                }

                Employee employee = new Employee(empId, empName, empSalary, dept);
                dept.AddEmployee(employee);
            }

            return result.OrderBy(d => d.Name).ToList();
        }
    }
}
