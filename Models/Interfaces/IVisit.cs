using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Models.DTO;
using Models.Models;

namespace Models.Interfaces
{
	public interface IVisit
	{
		IList GetAllAsync(int hospitalId, string? pId);
		Visit GetByIdAsync(int id);
		Task<ResultDTO> AddAsync(Visit dto);
		Task<ResultDTO> UpdateAsync( VisitDTO dto);
		Task<ResultDTO> DeleteAsync(int id);

		Task<ResultDTO> addPrescription(PrescriptionDTO prescription);
	}
}
