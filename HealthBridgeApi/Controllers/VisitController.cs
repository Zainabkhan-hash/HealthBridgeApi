using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class VisitController : ControllerBase
	{
		private readonly IVisit _visit;

		public VisitController(IVisit visit)
		{
			_visit = visit;
		}

		[HttpPost]
		[AllowAnonymous]
		[Route("addVisit")]
		[DisableRequestSizeLimit]
		public async Task<IActionResult> AddVisit( Visit dto)
		{
			try
			{
				dto.Status = 2;
				dto.Activitydate = DateTime.Now;
				var result = await _visit.AddAsync(dto);
				return Ok(result);
			}
			catch (Exception ex)
			{
				return BadRequest(new { Message = ex.Message });
			}
		}

		[HttpGet]
		[Route("getVisit/{hospitalId}/{id?}/{pId?}")]
		public IActionResult GetVisit(int hospitalId, int? id, string? pId)
		{
			if (id == 0)
			{
				var allVisits =  _visit.GetAllAsync(hospitalId,pId);
				return Ok(allVisits);
			}
			else
			{
				var visit =  _visit.GetByIdAsync(id.Value);
				if (visit == null)
					return NotFound($"Visit with ID {id} not found.");

				return Ok(visit);
			}
		}

		[HttpPost]
		[Route("updateVisit")]
		public async Task<IActionResult> UpdateVisit(VisitDTO dto)
		{
			try
			{
				var updated = await _visit.UpdateAsync(dto);
				
				return Ok(updated);
			}
			catch (Exception ex)
			{
				return BadRequest(new {status=false, message = ex.Message });
			}
		}

		[HttpGet]
		[Route("deleteVisit/{id}")]
		public async Task<IActionResult> DeleteVisit(int id)
		{			
			var deleted = await _visit.DeleteAsync(id);
			return Ok(deleted);
		}

		[HttpPost]
		[AllowAnonymous]
		[Route("addPrescription")]
		public async Task<IActionResult> AddPrescription(PrescriptionDTO dto)
		{
			try
			{
				
				var result = await _visit.addPrescription(dto);
				return Ok(result);
			}
			catch (Exception ex)
			{
				return BadRequest(new {status=false, Message = ex.Message });
			}
		}
	}
}
