using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTO
{
	public class VisitDTO
	{
		public int Id { get; set; }
		public string PId { get; set; }
		public DateTime VisitDate { get; set; }
		public int? VisitType { get; set; }
		public int? VisitDepartment { get; set; }
		public string DocId { get; set; }
		public int? HospitalId { get; set; }
		public int? Status { get; set; }
		public int? StaffId { get; set; }
		public DateTime? Activitydate { get; set; }
		public string? ActivityBy { get; set; }
		public string? Diagnosis { get; set; }
		public string? Prescription { get; set; }
		public bool? PaymentStatus { get; set; }
		public decimal? Amount { get; set; }
		public string? PatientProblem { get; set; }
		public string TokenNo { get; set; }
        public TimeOnly? visitTime { get; set; }
    }
	public class ParamsDTO
	{
		public int hospitalId { get; set; }
		public int departmentId { get; set; }
		public string docId { get; set; }
		public int visitType { get; set; }
		public DateTime visitDate { get; set; }
		public TimeOnly? requestedTime { get; set; }
	}
}

