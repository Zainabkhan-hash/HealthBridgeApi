using Microsoft.AspNetCore.Http;
using Models.Models;
using System;

namespace Models.DTO
{
	public class DoctorLabStaffDTO
	{
		public string Id { get; set; }
		public string Cnic { get; set; }
		public string Name { get; set; }
		public DateTime Dob { get; set; }
		public int Age { get; set; }
		public string Phone { get; set; }
		public string Email { get; set; }
		public string Gender { get; set; }
		public string Address { get; set; }
		public int Experience { get; set; }
		public string Specialization { get; set; }
		public int Availability { get; set; } = 1;
		public string Action { get; set; }
		public string ActionBy { get; set; } // Updated to string based on your model (if it's meant to be a string)
		public int? CodeDepartment { get; set; }
		public int? CodeHospital { get; set; }
		public DateTime? JoiningDate { get; set; } // Updated to nullable DateTime
		public DateTime? LeftDate { get; set; }  // Updated to nullable DateTime
	}

	public class DoctorDataDTO
	{

		public string doctorModel { get; set; } // Will be a JSON string


		public List<DoctorFilesDTO> arrayObj { get; set; }
	}
	public class DoctorFilesDTO
	{
		public string Id { get; set; }
		public string AttachmentName { get; set; }
		public string AttachmentType { get; set; }
		public IFormFile attachment { get; set; }
	}

	public class DoctorData
	{

		public DoctorLabStaff doctorModel { get; set; } // Will be a JSON string


		public List<DoctorFilesDTO> arrayObj { get; set; }
	}

}
