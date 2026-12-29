using System;
using System.Collections.Generic;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Designation { get; set; }

    public Employee(int id, string name, string designation)
    {
        Id = id;
        Name = name;
        Designation = designation;
    }
}

public class DepartmentManagementExercise
{
    public Dictionary<string, List<Employee>> Departments =
        new Dictionary<string, List<Employee>>();

    public void AddDepartment(string name)
    {
        if (name == "")
        {
            Console.WriteLine("Department name cannot be empty.");
        }
        else if (Departments.ContainsKey(name))
        {
            Console.WriteLine("Department " + name + " already exists.");
        }
        else
        {
            Departments.Add(name, new List<Employee>());
            Console.WriteLine("Department " + name + " was added.");
        }
    }

    public void AddEmployee(string department, Employee employee)
    {
        if (Departments.ContainsKey(department) == false)
        {
            Console.WriteLine("Department " + department + " was not found.");
            return;
        }

        string existingDepartment;
        Employee? existingEmployee = FindEmployee(employee.Id, out existingDepartment);
        if (existingEmployee != null)
        {
            Console.WriteLine("Employee ID " + employee.Id + " already exists.");
            return;
        }

        Departments[department].Add(employee);
        Console.WriteLine("Added " + employee.Name + " to " + department + ".");
    }

    public void SearchEmployee(int id)
    {
        string department;
        Employee? employee = FindEmployee(id, out department);

        if (employee == null)
        {
            Console.WriteLine("Employee ID " + id + " was not found.");
        }
        else
        {
            Console.WriteLine(employee.Name + " (" + employee.Designation +
                ") works in " + department + ".");
        }
    }

    public void TransferEmployee(int id, string fromDepartment, string toDepartment)
    {
        if (Departments.ContainsKey(fromDepartment) == false)
        {
            Console.WriteLine("Department " + fromDepartment + " was not found.");
            return;
        }

        if (Departments.ContainsKey(toDepartment) == false)
        {
            Console.WriteLine("Department " + toDepartment + " was not found.");
            return;
        }

        if (fromDepartment == toDepartment)
        {
            Console.WriteLine("The employee is already in that department.");
            return;
        }

        Employee? employee = null;
        for (int i = 0; i < Departments[fromDepartment].Count; i++)
        {
            if (Departments[fromDepartment][i].Id == id)
            {
                employee = Departments[fromDepartment][i];
                break;
            }
        }

        if (employee == null)
        {
            Console.WriteLine("Employee ID " + id + " was not found in " + fromDepartment + ".");
            return;
        }

        Departments[fromDepartment].Remove(employee);
        Departments[toDepartment].Add(employee);
        Console.WriteLine("Transferred " + employee.Name + " from " +
            fromDepartment + " to " + toDepartment + ".");
    }

    public void DisplayDepartmentCounts()
    {
        foreach (KeyValuePair<string, List<Employee>> department in Departments)
        {
            Console.WriteLine(department.Key + ": " + department.Value.Count);
        }
    }

    public void DisplayDepartmentWithMostEmployees()
    {
        if (Departments.Count == 0)
        {
            Console.WriteLine("There are no departments.");
            return;
        }

        int highestCount = -1;
        foreach (KeyValuePair<string, List<Employee>> department in Departments)
        {
            if (department.Value.Count > highestCount)
            {
                highestCount = department.Value.Count;
            }
        }

        bool firstDepartment = true;
        foreach (KeyValuePair<string, List<Employee>> department in Departments)
        {
            if (department.Value.Count == highestCount)
            {
                if (firstDepartment == false)
                {
                    Console.Write(", ");
                }

                Console.Write(department.Key);
                firstDepartment = false;
            }
        }

        Console.WriteLine(" (" + highestCount + " employees)");
    }

    public void DisplayTotalEmployeeCount()
    {
        int totalEmployees = 0;
        foreach (KeyValuePair<string, List<Employee>> department in Departments)
        {
            totalEmployees = totalEmployees + department.Value.Count;
        }

        Console.WriteLine(totalEmployees);
    }

    private Employee? FindEmployee(int id, out string departmentName)
    {
        foreach (KeyValuePair<string, List<Employee>> department in Departments)
        {
            foreach (Employee employee in department.Value)
            {
                if (employee.Id == id)
                {
                    departmentName = department.Key;
                    return employee;
                }
            }
        }

        departmentName = "";
        return null;
    }
}
