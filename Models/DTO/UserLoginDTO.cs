using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTO
{
	public class UserLoginDTO
	{
        public int id { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string role { get; set; }
        public string token { get; set; }
        public string cnic { get; set; }	
        public string? avatar { get; set; }
        public int? depcode { get; set; }
        public  string?  depname  { get; set; }
        public bool? isreset { get; set; }
        public string employeeId { get; set; }
        public int? codeDesignation { get; set; }
        public string? designation { get; set; }		
        public bool? isEmailSent { get; set; }
        public int? userProfile { get; set; }
        public int? HospitalId { get; set; }
        public string? HospitalName { get; set; }

    }
}
