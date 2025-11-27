using Models.DTO;
using Models.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Interfaces
{
	public interface IPatient
	{
		Task<ResultDTO> AddPatient(PatienData patient);
		IList GetPatients(string? p_id);
		IList GetExternalPatientHistory(string? p_id);
		Task<bool> DeleteAsync(string id);
		Task<bool> ArchiveAccount(string id);

	}
}
