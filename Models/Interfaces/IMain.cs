using Models.DTO;
using Models.Models;
using System.Collections;
using System.Threading.Tasks;

namespace Models.Interfaces
{
	public interface IMain
	{
		Task<List<Hospital>> GetAllHospitalsAsync();
		IList GetVisitTypes(int? id);
		Task<Hospital> GetHospitalByCodeAsync(int code);
		Task<Hospital> AddHospitalAsync(HospitalDTO dto);
		Task<Hospital> UpdateHospitalAsync(int code, HospitalDTO dto);
		Task<bool> DeleteHospitalAsync(int code);

		Task<ResultDTO> AddDepartmentFromDTO(AddDepartmentDTO departmentDTO);
		Task<ResultDTO> AddDepartment(HospDepartment dept);
		Task<HospDepartment> GetDepartmentById(int id);
		Task<List<HospDepartment>> GetAllDepartments();
		Task<ResultDTO> UpdateDepartment(HospDepartment dept);
		Task<ResultDTO> DeleteDepartment(int id);

		Task<List<HospDepartment>> GetDepartmentsByHospitalIdAsync(int hospitalId);

		Task<List<Medicine>> GetAllMedicinesAsync();
		Task<Medicine> GetMedicineByIdAsync(int id);
		Task<Medicine> AddMedicineAsync(MedicineDTO dto);
		Task<Medicine> UpdateMedicineAsync(int id, MedicineDTO dto);
		Task<bool> DeleteMedicineAsync(int id);
		Task<List<TestDetail>> GetAllLabTestsAsync();
		Task<TestDetail> GetLabTestByIdAsync(int id);
		Task<TestDetail> AddLabTestAsync(TestDetailDTO dto);
		Task<TestDetail> UpdateLabTestAsync(int id, TestDetailDTO dto);
		Task<bool> DeleteLabTestAsync(int id);

		IList getPatientStatus();

	}
}