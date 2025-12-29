using System;

class Student
{
    // Private fields
    private int studentId;
    private string fullName;
    private double gpa;

    // Constructor
    public Student(int studentId, string fullName, double gpa)
    {
        this.studentId = studentId;
        this.fullName = fullName;
        this.gpa = gpa;
    }

    // Read-only property
    public int StudentId
    {
        get { return studentId; }
    }

    // Read/Write property
    public string FullName
    {
        get { return fullName; }
        set { fullName = value; }
    }

    // Write-only property
    public double GPA
    {
        set { gpa = value; }
    }
}

class Program
{
    static void Main()
    {
        // Create object
        Student s = new Student(777, "Ali", 3.2);

        // Update name using property
        s.FullName = "Ahmad";

        // Output
        Console.WriteLine("Student ID: " + s.StudentId);
        Console.WriteLine("Student Name: " + s.FullName);
    }
}
