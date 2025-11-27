using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTO
{
	public class PrescriptionDTO
	{
        public int hospital_id { get; set; }
        public int visitId { get; set; }
        public string docId { get; set; }
        public string p_Id { get; set; }
        public int patientstatus { get; set; }
        public string p_Height { get; set; }
        public int p_Weight { get; set; }
        public DateTime? nextFollowUp { get; set; }
        public string? Diagnosis { get; set; }
        public string? Prescription { get; set; }

        public List<PatientMedicine> medicineList { get; set; } = new List<PatientMedicine>();
        public List<PatientTest> testList { get; set; } = new List<PatientTest>();


    }
}
