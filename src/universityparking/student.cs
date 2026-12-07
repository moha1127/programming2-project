class Student
{
    public string FullName { get; }
    public decimal GPA { get; }

    public Student(string fullName, decimal gpa)
    {
        FullName = fullName;
        GPA = gpa;
    }

    public bool IsEligibleForPermit()
    {
        return GPA > 3.50m;
    }
}