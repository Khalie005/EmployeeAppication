using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDatabase
{
    public class Employee
    {
        private string EmployeeId;
        private string firstname;
        private string lastname;
        private string Position;


        public Employee()
        {
            this.EmployeeId = null;
            this.firstname = null;
            this.lastname = null;
            this.Position = null;
        }

        public Employee(string employeeId)
        {
            this.EmployeeId = employeeId;
            this.lastname = null;
            this.firstname = null;
            this.Position = null;
        }

        public Employee(string employeeId, string firstname)
        {
            this.EmployeeId = employeeId;
            this.firstname = firstname;
            this.lastname = null;
            this.Position = null;
        }

        public Employee(string employeeId, string firstname, string lastname)
        {
            this.EmployeeId = employeeId;
            this.firstname = firstname;
            this.lastname = lastname;
            this.Position = null;
        }

        public Employee(string employeeId, string firstName, string lastName, string Position)
        {
            this.EmployeeId = employeeId;
            this.firstname = firstName;
            this.lastname = lastName;
            this.Position = Position;

        }

        public string Id
        {
            get
            {
                return this.EmployeeId;
            }
            set
            {
                this.EmployeeId = value;
            }
        }
        public string Firstname
        {
            get
            {
                return this.firstname;
            }
            set
            {
                this.firstname = value;
            }
        }
        public string Lastname
        {
            get
            {
                return this.lastname;
            }
            set
            {
                this.lastname = value;
            }
        }
        public string getPosition
        {
            get
            {
                return this.Position;
            }
            set
            {
                this.Position = Position;

            }
        }

    }
}
