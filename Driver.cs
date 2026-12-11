using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Session08Task
{
    #region 5 Class Relationships
    internal class Driver
    {

        public int DriverId { get; set; }
        public string FullName { get; set; }
        public int PhoneNumber { get; set; }

        public Driver(int driverId , string fullName , int phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }


    }


    #endregion
}
