using Microsoft.AspNetCore.Http;
using Models.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTO
{
	public class PatientDTO
	{
		public string PId { get; set; } = "0";

		public string Cnic { get; set; }

		public string Name { get; set; }

		public DateOnly Dob { get; set; }

		public string Email { get; set; }

		public int Age { get; set; }

		public string Phone { get; set; }

		public string Gender { get; set; }

		public string Address { get; set; }

		public byte[] Picture { get; set; }

		public string PictureName { get; set; }

		public string PictureType { get; set; }

		public DateTime? Lastvisit { get; set; }

		/// <summary>
		/// active (admitt, discharge, opd chevkup)
		/// </summary>
		public string Status { get; set; }

		public string Action { get; set; }

		public int? ActionBy { get; set; }
		public int? Depcode { get; set; }

		
	}

	public class PatientFilesDTO
	{
		public string P_Id { get; set; }
		public string AttachmentName { get; set; }
		public string AttachmentType { get; set; }
		public IFormFile attachment { get; set; }
    }

	public class PatienDataDTO
	{
		
		public string patientModel { get; set; } // Will be a JSON string

		
		public List<PatientFilesDTO>? arrayObj { get; set; }
	}

	public class PatienData
	{

		public Patient patientModel { get; set; } // Will be a JSON string


		public List<PatientFilesDTO> arrayObj { get; set; }
	}
}
