using System;
using Services;
using System.Collections.Generic;
public abstract class Person : IPersonService
{
    private string _firstName;
    private string _lastName;
    private DateTime _dateOfBirth;
    private List<string> _addresses;
    protected decimal _baseSalary;

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public DateTime DateOfBirth { get; set; }

    public decimal BaseSalary { get; set; }

    protected Person(string firstName, string lastName, DateTime dateOfBirth, decimal baseSalary)
    {
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        BaseSalary = baseSalary;
        _addresses = new List<string>();
    }

    public int CalculateAge()
    {
        var today = DateTime.Today;
        var age = today.Year - DateOfBirth.Year;
        return age;
    }

    public virtual decimal CalculateSalary()
    {
        return BaseSalary;
    }

    public List<string> GetAddresses()
    {
        return new List<string>(_addresses); 
    }

    public void AddAddress(string address)
    {
        _addresses.Add(address);
    }

    public string GetFullName() => $"{FirstName} {LastName}";
}