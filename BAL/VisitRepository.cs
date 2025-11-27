using Microsoft.EntityFrameworkCore;
using Models.DTO;
using Models.Models;
using Models.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Collections;

namespace BAL
{
	public class VisitRepository : IVisit
	{
		private readonly ComprehensiveHospitalManagementContext _context;

		public VisitRepository(ComprehensiveHospitalManagementContext context)
		{
			_context = context;
		}

		public IList GetAllAsync(int hospitalId, string? pId)
		{
			//return await _context.Visits.ToListAsync();
			var result = (from x in _context.Visits
						  where x.HospitalId == hospitalId || hospitalId == 0
						  && (x.PId == pId || pId == null || pId == "null" || pId == "")
						  select new
						  {
							  appointNo = x.Id,
							  x.PId,
							  avatar = _context.Patients.Where(y => y.PId == x.PId).Select(y => y.Picture).FirstOrDefault(),
							  pateintname = _context.Patients.Where(y => y.PId == x.PId).Select(y => y.Name).FirstOrDefault(),
							  x.TokenNo,
							  x.DocId,
							  DocName = _context.DoctorLabStaffs.Where(y => y.Id == x.DocId).Select(y => y.Name).FirstOrDefault(),
							  x.PatientProblem,
							  x.Status,
							  statusdecode = _context.CodeAppointStatuses.Where(y => y.Code == x.Status).Select(y => y.Decode).SingleOrDefault(),
							  x.VisitDepartment,
							  departmentName = _context.HospDepartments.Where(y => y.Code == x.VisitDepartment).Select(y => y.Decode).FirstOrDefault(),
 							 x.HospitalId,
							  x.VisitDate,
							  x.VisitTime,
							  x.VisitType,
							  visitTypeDecode = _context.VistTypes.Where(y => y.Code == x.VisitType).Select(y => y.Decode).SingleOrDefault()
						  }).ToList();
			return result;
		}

		public Visit GetByIdAsync(int id)
		{
			return _context.Visits.Find(id);
		}

		public async Task<ResultDTO> AddAsync(Visit dto)
		{

			dto.Id = _context.Visits.Any() ? _context.Visits.Max(x => x.Id) + 1 : 1;
			dto.PaymentStatus = dto.Amount != null ? true : null;
			dto.Amount = dto.Amount;
			dto.PaymentDate = dto.Amount != null ? System.DateTime.Now : null;

			_context.Visits.Add(dto);
			await _context.SaveChangesAsync();
			return new ResultDTO { status = true, result = dto, message = "Your appointment is done" };

		}

		public async Task<ResultDTO> UpdateAsync(VisitDTO dto)
		{
			var entity = await _context.Visits.FindAsync(dto.Id);
			if (entity == null) return null;

			entity.PId = dto.PId;
			entity.VisitDate = dto.VisitDate;
			entity.VisitTime = dto.visitTime;
			entity.VisitType = dto.VisitType;
			entity.VisitDepartment = dto.VisitDepartment;
			entity.DocId = dto.DocId;
			entity.HospitalId = dto.HospitalId;
			entity.Status = dto.Status;
			entity.StaffId = dto.StaffId;
			entity.Activitydate = dto.Activitydate;
			entity.ActivityBy = dto.ActivityBy;
			entity.Diagnosis = dto.Diagnosis;
			entity.Prescription = dto.Prescription;
			entity.PaymentStatus = dto.Amount != null ? true : null;
			entity.Amount = dto.Amount;
			entity.PaymentDate = dto.Amount != null ? System.DateTime.Now : null;
			entity.PatientProblem = dto.PatientProblem;
			entity.TokenNo = dto.TokenNo;

			await _context.SaveChangesAsync();
			return new ResultDTO { status = true, result = entity, message = "Your appointment is updated" };
		}

		public async Task<ResultDTO> DeleteAsync(int id)
		{
			var entity = await _context.Visits.FindAsync(id);
			if (entity == null)
				return new ResultDTO { status = false, message = $"Appointment with ID {id} not found." };
			else
			{
				if (entity.Status == 2)
				{
					_context.Visits.Remove(entity);
					await _context.SaveChangesAsync();
					return new ResultDTO { status = true, message = "Appointment is deleted" };
				}
				else
				{
					return new ResultDTO { status = false, message = "Couldnot delete as Your appointment has been processed" };

				}
			}
		}

		public async Task<ResultDTO> addPrescription(PrescriptionDTO obj)
		{
			using var transaction = await _context.Database.BeginTransactionAsync();

			try
			{
				// Step 1: Get visit and update it
				var getVisit = await _context.Visits.SingleOrDefaultAsync(x => x.Id == obj.visitId);
				if (getVisit == null)
					return new ResultDTO { status = false, message = "Visit not found", result = null };

				getVisit.Status = obj.patientstatus;
				getVisit.Diagnosis = obj.Diagnosis;
				getVisit.VisitEndTime = TimeOnly.FromTimeSpan(DateTime.Now.TimeOfDay);
				getVisit.Prescription = obj.Prescription;

				_context.Visits.Update(getVisit);
				await _context.SaveChangesAsync();

				// Step 2: Update patient record
				var getPatient = await _context.Patients.SingleOrDefaultAsync(x => x.PId == obj.p_Id);
				if (getPatient == null)
					return new ResultDTO { status = false, message = "Patient not found" };

				getPatient.Status = obj.patientstatus;
				getPatient.Lastvisit = getVisit.VisitDate;

				await _context.SaveChangesAsync();

				// Step 3: Add medicines and tests
				if (obj.medicineList?.Count > 0)
					await _context.AddRangeAsync(obj.medicineList);

				if (obj.testList?.Count > 0)
					await _context.AddRangeAsync(obj.testList);

				await _context.SaveChangesAsync();

				// ✅ All succeeded - commit transaction
				await transaction.CommitAsync();

				return new ResultDTO { status = true, message = "Prescription added successfully." };
			}
			catch (Exception ex)
			{
				// ❌ Rollback transaction if any error
				await transaction.RollbackAsync();
				return new ResultDTO { status = false, message = $"Error occurred: {ex.Message}" };
			}
		}

	}
}
