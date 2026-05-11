using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Domain.Entities
{
    // Employee class humare application ke employee entity ko represent karti hai. Is class mein humne properties define ki hain jo ke database table ke columns ke mutabiq hain, jaise ke EmployeeID, FirstName, LastName, Email, HireDate, Salary, aur IsDeleted. Is class mein Data Annotations ka use karke humne EmployeeID ko Primary Key declare kiya hai, aur required properties ko mark kiya hai taake validation ensure ho sake.
    public class Employee
    {
        // Data Annotations ka use karke EmployeeID ko Primary Key declare karna
        //[Key]
        public int EmployeeID { get; set; }
        // Required attribute ka use karke FirstName, LastName, aur Email properties ko mandatory banana
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        // HireDate property ko DateTime type ka declare karna, jismein employee ke hire hone ki date store hogi
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsDeleted { get; set; }
    }
}
