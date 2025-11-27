using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTO
{
	public class AddDepartmentDTO
	{
		public int Code { get; set; }
		public string Decode { get; set; }   // Department name
		public int HospitalId { get; set; }  // Associated hospital ID
	}
}

