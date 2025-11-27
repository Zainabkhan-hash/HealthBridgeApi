using Microsoft.EntityFrameworkCore;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BAL
{
	public class MainRepository : IMain
	{
		private readonly ComprehensiveHospitalManagementContext _context;

		public MainRepository(ComprehensiveHospitalManagementContext context)
		{
			_context = context;
		}

		public async Task<List<Hospital>> GetAllHospitalsAsync()
		{
			return await _context.Hospitals.ToListAsync();
		}
		public IList GetVisitTypes(int? id)
		{
			var result = _context.VistTypes.Where(x => id == 0 || x.Code == id).ToList();
			return result;
		}
		public async Task<Hospital> GetHospitalByCodeAsync(int code)
		{
			return await _context.Hospitals.FindAsync(code);
		}

		public async Task<Hospital> AddHospitalAsync(HospitalDTO dto)
		{
			var entity = new Hospital
			{
				Code = dto.Code,
				Decode = dto.Decode,
				City = dto.City
			};

			_context.Hospitals.Add(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<Hospital> UpdateHospitalAsync(int code, HospitalDTO dto)
		{
			var entity = await _context.Hospitals.FindAsync(code);
			if (entity == null) return null;

			entity.Decode = dto.Decode;
			entity.City = dto.City;

			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<bool> DeleteHospitalAsync(int code)
		{
			var entity = await _context.Hospitals.FindAsync(code);
			if (entity == null) return false;

			_context.Hospitals.Remove(entity);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<ResultDTO> AddDepartment(HospDepartment dept)
		{
			try
			{
				_context.HospDepartments.Add(dept);
				await _context.SaveChangesAsync();
				return new ResultDTO { status = true, message = "Department added successfully", result = dept.Code };
			}
			catch (Exception ex)
			{
				return new ResultDTO { status = false, message = ex.Message, result = null };
			}
		}

		public async Task<ResultDTO> AddDepartmentFromDTO(AddDepartmentDTO departmentDTO)
		{
			// Convert DTO to entity
			var department = new HospDepartment
			{
				Decode = departmentDTO.Decode,
				HospitalId = departmentDTO.HospitalId
			};

			// Add the department to the database
			_context.HospDepartments.Add(department);
			await _context.SaveChangesAsync();

			// Return the result
			return new ResultDTO
			{
				status = true,
				message = "Department added successfully"
			};
		}

		public async Task<HospDepartment> GetDepartmentById(int id)
		{
			return await _context.HospDepartments.FindAsync(id);
		}

		public async Task<List<HospDepartment>> GetAllDepartments()
		{
			return _context.HospDepartments.ToList();
		}

		public async Task<ResultDTO> UpdateDepartment(HospDepartment dept)
		{
			try
			{
				var existing = await _context.HospDepartments.FindAsync(dept.Code);
				if (existing == null)
					return new ResultDTO { status = false, message = "Department not found", result = null };

				existing.Decode = dept.Decode;
				existing.HospitalId = dept.HospitalId;

				await _context.SaveChangesAsync();
				return new ResultDTO { status = true, message = "Department updated", result = dept.Code };
			}
			catch (Exception ex)
			{
				return new ResultDTO { status = false, message = ex.Message, result = null };
			}
		}

		public async Task<List<HospDepartment>> GetDepartmentsByHospitalIdAsync(int hospitalId)
		{
			return await _context.HospDepartments
				.Where(d => d.HospitalId == hospitalId)
				.Select(d => new HospDepartment
				{
					Code = d.Code,
					Decode = d.Decode,
					HospitalId = d.HospitalId
				})
				.ToListAsync();
		}

		public async Task<ResultDTO> DeleteDepartment(int id)
		{
			try
			{
				var dept = await _context.HospDepartments.FindAsync(id);
				if (dept == null)
					return new ResultDTO { status = false, message = "Department not found", result = null };

				_context.HospDepartments.Remove(dept);
				await _context.SaveChangesAsync();
				return new ResultDTO { status = true, message = "Department deleted", result = id };
			}
			catch (Exception ex)
			{
				return new ResultDTO { status = false, message = ex.Message, result = null };
			}
		}
		public async Task<List<Medicine>> GetAllMedicinesAsync()
		{
			return await _context.Medicines.ToListAsync();
		}

		public async Task<Medicine> GetMedicineByIdAsync(int id)
		{
			return await _context.Medicines.FindAsync(id);
		}

		public async Task<Medicine> AddMedicineAsync(MedicineDTO dto)
		{
			var entity = new Medicine
			{
				MedicineId = dto.MedicineId,
				Description = dto.Description,
				Formula = dto.Formula
			};

			_context.Medicines.Add(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<Medicine> UpdateMedicineAsync(int id, MedicineDTO dto)
		{
			var entity = await _context.Medicines.FindAsync(id);
			if (entity == null) return null;

			entity.Description = dto.Description;
			entity.Formula = dto.Formula;

			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<bool> DeleteMedicineAsync(int id)
		{
			var entity = await _context.Medicines.FindAsync(id);
			if (entity == null) return false;

			_context.Medicines.Remove(entity);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<List<TestDetail>> GetAllLabTestsAsync()
		{
			return await _context.TestDetails.ToListAsync();
		}

		public async Task<TestDetail> GetLabTestByIdAsync(int id)
		{
			return await _context.TestDetails.FindAsync(id);
		}

		public async Task<TestDetail> AddLabTestAsync(TestDetailDTO dto)
		{
			var entity = new TestDetail
			{
				TestId = dto.TestId,
				TestName = dto.TestName,
				TestDescription = dto.TestDescription,
				Charges = dto.Charges
			};

			_context.TestDetails.Add(entity);
			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<TestDetail> UpdateLabTestAsync(int id, TestDetailDTO dto)
		{
			var entity = await _context.TestDetails.FindAsync(id);
			if (entity == null) return null;

			entity.TestName = dto.TestName;
			entity.TestDescription = dto.TestDescription;
			entity.Charges = dto.Charges;

			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<bool> DeleteLabTestAsync(int id)
		{
			var entity = await _context.TestDetails.FindAsync(id);
			if (entity == null) return false;

			_context.TestDetails.Remove(entity);
			await _context.SaveChangesAsync();
			return true;
		}

		public IList getPatientStatus()
		{
			return _context.CodePatientsStatuses.ToList();
		}


	}
}
