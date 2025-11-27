using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class DoctorLabStaffController : ControllerBase
	{
		private readonly IDoctorLabStaff _doctorLabStaff;

		public DoctorLabStaffController(IDoctorLabStaff doctorLabStaff)
		{
			_doctorLabStaff = doctorLabStaff;
		}


		[HttpPost]
		[Route("generateStaffId")]
		public async Task<IActionResult> GenerateStaffId([FromBody] TypeCodeRequest request)
		{
			try
			{
				// Validate typeCode input (1 = Doctor, 2 = Nurse, 3 = Lab Staff)
				if (request.TypeCode < 1 || request.TypeCode > 3)
				{
					return BadRequest(new { Message = "Invalid TypeCode. Must be 1 (Doctor), 2 (Nurse), or 3 (Lab Staff)." });
				}

				// Generate ID based on the TypeCode
				var generatedId = await _doctorLabStaff.GenerateStaffIdAsync(request.TypeCode);
				return Ok(new { StaffId = generatedId });
			}
			catch (Exception ex)
			{
				return BadRequest(new { Message = ex.Message });
			}
		}

		[HttpPost]
		[AllowAnonymous]
		[Route("addDoctorLabStaff")]
		[DisableRequestSizeLimit]
		public async Task<IActionResult> AddDoctorLabStaff([FromForm] DoctorDataDTO obj)
		{
			try
			{
				
				var doctorObj = JsonConvert.DeserializeObject<DoctorLabStaff>(obj.doctorModel);
				var arrayFiles = obj.arrayObj;

				DoctorData a = new DoctorData();
				a.doctorModel = doctorObj;
				a.arrayObj = arrayFiles;

				ResultDTO result = await _doctorLabStaff.AddAsync(a);
				return Ok(result);
				
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpGet]
		[Route("getDoctorLabStaff/{id?}")]
		public IActionResult GetDoctorLabStaff(string? id)
		{
			if (string.IsNullOrEmpty(id) || id=="null")
			{
				var allStaff =  _doctorLabStaff.GetAllAsync();
				return Ok(allStaff);
			}
			else
			{
				var staff =  _doctorLabStaff.GetByIdAsync(id);
				if (staff == null)
					return NotFound($"Doctor/Lab Staff with ID {id} not found.");

				return Ok(staff);
			}
		}

		[HttpGet]
		[Route("getDoctorLabStaffByDep/{depId?}/{id?}")]
		public IActionResult getDoctorLabStaffByDep(int? depId, int? id)
		{
			
				var staff = _doctorLabStaff.getDoctorLabStaffByDep(depId,id);
				if (staff == null)
					return NotFound($"Doctor/Lab Staff with ID {id} not found.");

				return Ok(staff);
			
		}

		[HttpPost]
		[Route("updateDoctorLabStaff/{id}")]
		public async Task<IActionResult> UpdateDoctorLabStaff(string id, [FromBody] DoctorLabStaffDTO dto)
		{
			try
			{
				var updated = await _doctorLabStaff.UpdateAsync(id, dto);
				if (updated == null)
					return NotFound($"Doctor/Lab Staff with ID {id} not found.");

				return Ok(updated);
			}
			catch (Exception ex)
			{
				return BadRequest(new { Message = ex.Message });
			}
		}

		[HttpGet]
		[Route("deleteDoctorLabStaff/{id}")]
		public async Task<IActionResult> DeleteDoctorLabStaff(string id)
		{
			var deleted = await _doctorLabStaff.DeleteAsync(id);
			if (!deleted)
				return NotFound(new { status = deleted, message = $"Doctor/Lab Staff with ID {id} not found." });

			return Ok(new { status = deleted, Message = "Staff deleted successfully." });
		}

		[HttpGet]
		[Route("archiveDoctorLabStaff/{id}")]
		public async Task<IActionResult> ArchiveAccount(string id)
		{
			var deleted = await _doctorLabStaff.ArchiveAccount(id);
			if (!deleted)
				return NotFound(new { status = deleted, message = $"Doctor/Lab Staff with ID {id} not found." });

			return Ok(new { status = deleted, Message = "Archived Account successfully." });
		}

		[HttpGet]
		[Route("GetTokenNo/{hospitalId}/{departmentId}/{docId}/{visitType}")]
		public async Task<IActionResult> GetTokenNo(int hospitalId, int departmentId, string docId, int visitType, [FromQuery] DateTime visitDate)
		{
			var getToken=await _doctorLabStaff.GetTokenNo(hospitalId,departmentId, docId, visitType,visitDate);
			return Ok(new { token = getToken });
		}

		[HttpGet]
		[Route("IsSlotAvailable")]
		public async Task<IActionResult> IsSlotAvailable([FromQuery] int hospitalId,
											[FromQuery] int departmentId,
											[FromQuery] string docId,
											[FromQuery] int visitType,
											[FromQuery] DateTime visitDate,
											[FromQuery] TimeOnly? requestedTime)
	{ 
			if(requestedTime.Value.Hour == 00)
			{
				return BadRequest(false);
			}
			var getToken = await _doctorLabStaff.IsSlotAvailable(hospitalId, departmentId, docId, visitType, visitDate, requestedTime);
			return Ok(getToken);
		}


		[HttpGet]
		[Route("GetAppointedPatients/{docId}/{pId?}/{hospitalId}")]
		public IList GetAppointedPatients(string docId, string? pId, int hospitalId)
		{
			return _doctorLabStaff.GetAppointedPatients(docId, pId,hospitalId);
		}
	}
}
