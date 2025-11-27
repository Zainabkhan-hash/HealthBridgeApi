using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;
using System.Collections;

namespace HealthBridgeApi.Controllers
{
	[EnableCors("AllowAll")]
	[Route("api/[controller]")]
	[ApiController]
	public class PatientController : ControllerBase
	{
		private readonly IPatient _patient;
		public PatientController(IPatient patient)
		{
			_patient = patient;
		}


		[HttpPost]
		[AllowAnonymous]
		[Route("registerPatients")]
		[DisableRequestSizeLimit]
		public async Task<IActionResult> AddPatient([FromForm] PatienDataDTO obj)
		{
			try
			{
				//if (ModelState.IsValid)
				//{
				var patientObj = JsonConvert.DeserializeObject<Patient>(obj.patientModel);
				var arrayFiles = obj.arrayObj;

				PatienData a = new PatienData();
				a.patientModel = patientObj;
				a.arrayObj = arrayFiles;

				ResultDTO result = await _patient.AddPatient(a);
				return Ok(result);
				//}
				//else
				//{
				//	// Extract validation errors
				//	var errors = ModelState.Values
				//		.SelectMany(v => v.Errors)
				//		.Select(e => e.ErrorMessage)
				//		.ToList();

				//	return BadRequest(new  { Message = "Validation Failed", Errors = errors });
				//}
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}


		[HttpGet]
		[Route("getPatient/{p_id?}")]
		public IList GetPatient(string? p_id)
		{
			return _patient.GetPatients(p_id);
		}

		[HttpGet]
		[Route("deletePatient/{pId}")]
		public async Task<IActionResult> deletePatient(string pId)
		{
			var deleted = await _patient.DeleteAsync(pId);
			if (!deleted)
				return NotFound(new { status = deleted, Message = $"Patient with ID {pId} not found." });

			return Ok(new { status = deleted, Message = "Patient deleted successfully." });
		}

		[HttpGet]
		[Route("archivePatient/{id}")]
		public async Task<IActionResult> ArchiveAccount(string id)
		{
			var deleted = await _patient.ArchiveAccount(id);
			if (!deleted)
				return NotFound(new { status = deleted, message = $"Patient with ID {id} not found." });

			return Ok(new { status = deleted, Message = "Archived Account successfully." });
		}

		[HttpGet]
		[Route("GetExternalPatientHistory/{id}")]
		public IList GetExternalPatientHistory(string id)
		{
			return _patient.GetExternalPatientHistory(id);
		}
	}
}
