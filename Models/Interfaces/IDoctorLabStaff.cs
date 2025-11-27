

using Models.DTO;
using Models.Models;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Models.Interfaces
{
	public interface IDoctorLabStaff
	{
		Task<string> GenerateStaffIdAsync(int typeCode);
		IList GetAllAsync();
		IList GetByIdAsync(string id);
		Task<ResultDTO> AddAsync(DoctorData obj);
		Task<DoctorLabStaff> UpdateAsync(string id, DoctorLabStaffDTO dto);
		Task<bool> DeleteAsync(string id);
		Task<bool> ArchiveAccount(string id);
		IList getDoctorLabStaffByDep(int? depId, int? id);
		Task<string> GetTokenNo(int hospitalId, int departmentId, string docId, int visitType, DateTime visitDate);
		Task<bool> IsSlotAvailable(int hospitalId, int departmentId, string docId, int visitType, DateTime visitDate, TimeOnly? requestedTime);

		IList GetAppointedPatients(string docId, string pId, int hospitalId);
		
	
	
	}
}
