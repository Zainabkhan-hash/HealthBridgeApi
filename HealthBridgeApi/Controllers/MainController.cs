using BAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthBridgeApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class MainController : ControllerBase
	{
		private readonly IMain _mainRepo;

		public MainController(IMain mainRepo)
		{
			_mainRepo = mainRepo;
		}

		[HttpGet]
		[Route("getHospitals")]
		public async Task<IActionResult> GetHospitals()
		{
			try
			{
				var data = await _mainRepo.GetAllHospitalsAsync();
				if (data == null || !data.Any())
					return NotFound("No hospitals found.");

				return Ok(data);
			}
			catch (Exception ex)
			{
				return BadRequest($"Error: {ex.Message}");
			}
		}

		[HttpGet("getVisitType/{id?}")]
		public IActionResult getVisitType(int? id)
		{
			var list =  _mainRepo.GetVisitTypes(id);
			return Ok(list);
		}


		[HttpPost]
		[AllowAnonymous]
		[Route("addDepartment")]
		public async Task<IActionResult> AddDepartment([FromBody] AddDepartmentDTO departmentDTO)
		{
			try
			{
				// Call the repository method to add the department
				var result = await _mainRepo.AddDepartmentFromDTO(departmentDTO);
				return Ok(result);
			}
			catch (Exception ex)
			{
				return BadRequest($"Error: {ex.Message}");
			}
		}


		[HttpGet("getDepartment/{id}")]
		public async Task<IActionResult> GetDepartment(int id)
		{
			var dept = await _mainRepo.GetDepartmentById(id);
			return dept != null ? Ok(dept) : NotFound("Department not found");
		}

		[HttpGet("getAllDepartments")]
		public async Task<IActionResult> GetAllDepartments()
		{
			var list = await _mainRepo.GetAllDepartments();
			return Ok(list);
		}

		[HttpPost]
		[Route("updateDepartment")] 
		public async Task<IActionResult> UpdateDepartment([FromBody] HospDepartment dept)
		{
			var result = await _mainRepo.UpdateDepartment(dept);
			return Ok(result);
		}

		[HttpDelete("deleteDepartment/{id}")]
		public async Task<IActionResult> DeleteDepartment(int id)
		{
			var result = await _mainRepo.DeleteDepartment(id);
			return Ok(result);
		}
		
		[HttpGet]
		[Route("getDepartmentsByHospital/{hospitalId}")]
		public async Task<IActionResult> GetDepartmentsByHospital(int hospitalId)
		{
			var result = await _mainRepo.GetDepartmentsByHospitalIdAsync(hospitalId);
			if (result == null || result.Count == 0)
				return NotFound($"No departments found for Hospital ID {hospitalId}.");

			return Ok(result);
		}

		[HttpGet]
		[Route("getMedicines")]
		public async Task<IActionResult> GetMedicines()
		{
			var result = await _mainRepo.GetAllMedicinesAsync();
			return Ok(result);
		}

		[HttpGet]
		[Route("getMedicineById/{id}")]
		public async Task<IActionResult> GetMedicineById(int id)
		{
			var result = await _mainRepo.GetMedicineByIdAsync(id);
			if (result == null) return NotFound($"Medicine with ID {id} not found.");
			return Ok(result);
		}

		[HttpPost]
		[Route("addMedicine")]
		public async Task<IActionResult> AddMedicine([FromBody] MedicineDTO dto)
		{
			var result = await _mainRepo.AddMedicineAsync(dto);
			return Ok(result);
		}

		[HttpPost]
		[Route("updateMedicine/{id}")]
		public async Task<IActionResult> UpdateMedicine(int id, [FromBody] MedicineDTO dto)
		{
			var result = await _mainRepo.UpdateMedicineAsync(id, dto);
			if (result == null) return NotFound($"Medicine with ID {id} not found.");
			return Ok(result);
		}

		[HttpDelete]
		[Route("deleteMedicine/{id}")]
		public async Task<IActionResult> DeleteMedicine(int id)
		{
			var result = await _mainRepo.DeleteMedicineAsync(id);
			if (!result) return NotFound($"Medicine with ID {id} not found.");
			return Ok("Medicine deleted successfully.");
		}
		[HttpGet]
		[Route("getLabTests")]
		public async Task<IActionResult> GetLabTests()
		{
			var result = await _mainRepo.GetAllLabTestsAsync();
			return Ok(result);
		}

		[HttpGet]
		[Route("getLabTest/{id}")]
		public async Task<IActionResult> GetLabTestById(int id)
		{
			var result = await _mainRepo.GetLabTestByIdAsync(id);
			if (result == null) return NotFound($"Lab Test with ID {id} not found.");
			return Ok(result);
		}

		[HttpPost]
		[Route("addLabTest")]
		public async Task<IActionResult> AddLabTest([FromBody] TestDetailDTO dto)
		{
			var result = await _mainRepo.AddLabTestAsync(dto);
			return Ok(result);
		}

		[HttpPost]
		[Route("updateLabTest/{id}")]
		public async Task<IActionResult> UpdateLabTest(int id, [FromBody] TestDetailDTO dto)
		{
			var result = await _mainRepo.UpdateLabTestAsync(id, dto);
			if (result == null) return NotFound($"Lab Test with ID {id} not found.");
			return Ok(result);
		}

		[HttpDelete]
		[Route("deleteLabTest/{id}")]
		public async Task<IActionResult> DeleteLabTest(int id)
		{
			var result = await _mainRepo.DeleteLabTestAsync(id);
			if (!result) return NotFound($"Lab Test with ID {id} not found.");
			return Ok("Lab Test deleted successfully.");
		}

		[HttpGet]
		[Route("getPatientStatus")]
		public IList getPatientStatus()
		{
			return _mainRepo.getPatientStatus();
		}

	}
}
