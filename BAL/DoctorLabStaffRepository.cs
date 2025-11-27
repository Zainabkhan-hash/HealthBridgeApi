using API_Model.Interfaces;
using Azure.Core;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography.X509Certificates;

namespace BAL
{
	public class DoctorLabStaffRepository : IDoctorLabStaff
	{
		private readonly ComprehensiveHospitalManagementContext _context;
		private readonly IFileStorageRepository fileStorage;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public DoctorLabStaffRepository(ComprehensiveHospitalManagementContext context, IFileStorageRepository fileStorage, IHttpContextAccessor httpContextAccessor)
		{
			_context = context;
			this.fileStorage = fileStorage;
			_httpContextAccessor = httpContextAccessor;
		}

		public IList GetAllAsync()
		{
			try
			{
				var context = _httpContextAccessor.HttpContext;

				if (context == null)
					return null;

				var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
				var docLabStaff = (from x in _context.DoctorLabStaffs								   
								   select new
								   {
									   x.Id,
									   x.Name,
									   x.Email,
									   x.Phone,
									   x.Gender,
									   x.Picture,
									   x.PictureName,
									   x.PictureType,
									   x.Cnic,
									   x.Dob,
									   x.DocFee,
									   x.Address,
									   x.Availability,
									   statusdecode = _context.CodeStaffStatuses.Where(y=>y.Code==x.Availability).Select(y=>y.Decode).FirstOrDefault(),
									   x.Specialization,
									   x.CodeDepartment,
									   departmentName=_context.HospDepartments.Where(y=>y.Code==x.CodeDepartment && y.HospitalId==x.CodeHospital).Select(y=>y.Decode).FirstOrDefault(),
									   hospitalName=_context.Hospitals.Where(y=>y.Code ==  x.CodeHospital).Select(y=>y.Decode).FirstOrDefault(),
									   x.CodeHospital,
									   x.Experience,
									   x.JoiningDate,
									   x.Age,
									   x.IsDeleted,
									   type = x.Id.StartsWith("D") ? 1 : 2,
									   files = _context.HospitalStaffFiles
							  .Where(y => y.HstaffId == x.Id)
							  .Select(y => new
							  {
								  y.AttachmentName,
								  y.AttachmentType,
							  })
							  .ToList()

								   }).ToList();
				// URL banayenge query ke baad
				var result = docLabStaff.Select(p => new
				{
					p.Id,
					p.Name,
					p.Email,
					p.Phone,
					p.Gender,
					p.Picture,
					p.PictureName,
					p.PictureType,
					p.Cnic,
					p.Dob,
					p.DocFee,
					p.Address,
					p.Availability,
					p.statusdecode,
					p.Specialization,
					p.Age,
					p.IsDeleted,
					p.CodeDepartment,
					p.departmentName,
					p.hospitalName,
					p.CodeHospital,
					p.Experience,
					p.JoiningDate,
					p.type,
					files = p.files.Select(f => new
					{
						name = f.AttachmentName,
						type = f.AttachmentType,
						url = $"{baseUrl}/api/patientfiles/download?Id={p.Id}&fileName={Uri.EscapeDataString(f.AttachmentName)}"
					})
				}).ToList();

				return result;
			}
			catch (Exception ex)
			{
				return null;
			}
		}

		public IList GetByIdAsync(string id)
		{
			//return await _context.DoctorLabStaffs.FindAsync(id);
			try
			{
				var context = _httpContextAccessor.HttpContext;

				if (context == null)
					return null;

				var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
				var docLabStaff = (from x in _context.DoctorLabStaffs
								where id == "0" || x.Id == id
								select new
								{
									x.Id,
									x.Name,
									x.Email,
									x.Phone,
									x.Gender,
									x.Picture,
									x.PictureName,
									x.PictureType,
									x.Cnic,
									x.Dob,
									x.DocFee,
									x.Address,
									x.Availability,
									statusdecode = _context.CodeStaffStatuses.Where(y => y.Code == x.Availability).Select(y => y.Decode).FirstOrDefault(),
									x.Specialization,
									x.CodeDepartment,
									x.CodeHospital,
									departmentName = _context.HospDepartments.Where(y => y.Code == x.CodeDepartment && y.HospitalId == x.CodeHospital).Select(y => y.Decode).FirstOrDefault(),
									hospitalName = _context.Hospitals.Where(y => y.Code == x.CodeHospital).Select(y => y.Decode).FirstOrDefault(),
									x.Age,
									x.IsDeleted,
									type= x.Id.StartsWith("D") ? 1 : 2,
									files = _context.HospitalStaffFiles
						   .Where(y => y.HstaffId == x.Id)
						   .Select(y => new
						   {
							   y.AttachmentName,
							   y.AttachmentType,
						   })
						   .ToList()

								}).ToList();
				// URL banayenge query ke baad
				var result = docLabStaff.Select(p => new
				{
					p.Id,
					p.Name,
					p.Email,
					p.Phone,
					p.Gender,
					p.Picture,
					p.PictureName,
					p.PictureType,
					p.Cnic,
					p.Dob,
					p.DocFee,
					p.Address,
					p.Availability,
					p.statusdecode,
					p.Specialization,
					p.Age,
					p.CodeDepartment,
					p.departmentName,
					p.hospitalName,
					p.CodeHospital,
					p.type,
					p.IsDeleted,
					files = p.files.Select(f => new
					{
						name = f.AttachmentName,
						type = f.AttachmentType,
						url = $"{baseUrl}/api/patientfiles/download?Id={p.Id}&fileName={Uri.EscapeDataString(f.AttachmentName)}"
					})
				}).ToList();

				return result;
			}
			catch (Exception ex)
			{
				return null;
			}
		}

		public async Task<string> GenerateStaffIdAsync(int typeCode)
		{
			string prefix = typeCode switch
			{
				1 => "D", // Doctor
				2 => "N", // Nurse
				3 => "L", // Lab Staff
				_ => throw new ArgumentException("Invalid staff type code")
			};

			// Generate staff ID (e.g., DOC-00001, NUR-00001, LAB-00001)
			//var staffCount = await _context.DoctorLabStaffs
			//							   .Where(s => s.Id.StartsWith(prefix))
			//							   .CountAsync();

			int staffCount = _context.DoctorLabStaffs
	.AsEnumerable()  // bring data to client
	.Select(x =>
	{
		if (x.Id != null && x.Id.Length > 2 && int.TryParse(x.Id.Substring(2), out var num))
			return num;
		return 0;
	})
	.DefaultIfEmpty(0)
	.Max();



			// The next staff ID will be the next number in sequence (e.g., DOC-00002)
			var newStaffId = $"{prefix}-{staffCount + 1:000}";

			return newStaffId;
		}

		public async Task<ResultDTO> AddAsync(DoctorData obj)
		{

			//	var entity = new DoctorLabStaff
			//	{
			//		Id = dto.Id,
			//		Cnic = dto.Cnic,
			//		Name = dto.Name,
			//		Dob = dto.Dob,
			//		Age = dto.Age,
			//		Phone = dto.Phone,
			//		Email = dto.Email,
			//		Gender = dto.Gender,
			//		Address = dto.Address,
			//		Experience = dto.Experience,
			//		Specialization = dto.Specialization,
			//		Availability = dto.Availability,
			//		Action = dto.Action,
			//		ActionBy = dto.ActionBy,
			//		CodeDepartment = dto.CodeDepartment,
			//		CodeHospital = dto.CodeHospital,
			//		JoiningDate = dto.JoiningDate,
			//		LeftDate = dto.LeftDate
			//	};


			//catch (Exception ex)
			//{
			//	var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
			//	Console.WriteLine($"Error adding DoctorLabStaff: {errorMessage}");
			//	return null;
			//}

			
				try
				{
					//var patientObj = JsonConvert.DeserializeObject<Patient>(obj.patientModel);
					string message = "There is something wrong!";
					bool result = false;
				var checkEntry = _context.DoctorLabStaffs.Where(x=>x.Id==obj.doctorModel.Id).Any();
					if (checkEntry == false)
					{
						var check = _context.UserLogins.Where(x => x.Cnic == obj.doctorModel.Cnic && x.Status == 1).FirstOrDefault();
						if (check != null)
						{
							return new ResultDTO { status = false, result = null, message = "You are already Registered, Please use existing account" };
						}
						else
						{


						//obj.doctorModel.Status = "1";
						obj.doctorModel.Availability = 1;
							_context.DoctorLabStaffs.Add(obj.doctorModel);
							var output = _context.SaveChanges();
							if (output > 0)
							{
								//now save all attachments if any
								if ((!obj.arrayObj.Any(x => x.attachment != null && x.attachment.Length > 0)))
								{

								}
								else
								{
									// Process and store each applicant result with attachments
									foreach (var row in obj.arrayObj)
									{
										// Create a new ApplicantResult entity and store the attachment (if any)
										HospitalStaffFile expFile = new HospitalStaffFile();
									expFile.HstaffId = obj.doctorModel.Id;
									expFile.AttachmentName = row.AttachmentName;
									expFile.AttachmentType = row.AttachmentType;
									expFile.Id = _context.HospitalStaffFiles.Any() ? _context.HospitalStaffFiles.Max(x => x.Id) + 1 : 1;


										_context.HospitalStaffFiles.Add(expFile); // Add new record for ApplicantResult														 // Save all changes in the context in one go
										_context.SaveChanges();

										//now save file in FileRepository too
										var filePath = await fileStorage.UploadFileAsync(row.attachment, row.Id, "Doctor/StaffFiles", row.AttachmentName);
										if (filePath != null)
										{
											message = "file Saved Successfully!";
											result = true;
										}
									}

								}
								UserLogin user = new UserLogin();
								user.Intno = _context.UserLogins.Max(x => x.Intno) + 1;
								user.EmployeeId = obj.doctorModel.Id;
								user.Depcode = obj.doctorModel.CodeDepartment;
								user.HospitalId = obj.doctorModel.CodeHospital;
								user.Cnic = obj.doctorModel.Cnic;
								user.FirstName = obj.doctorModel.Name.Split(' ')[0];
								user.LastName = obj.doctorModel.Name.Split(" ")[1];
								user.Email = obj.doctorModel.Email;
								user.Password = "Pakistan@123";
							char firstChar = obj.doctorModel.Id[0]; // ID ka pehla character

							if (firstChar == 'D')
								user.Role = 3;							
							else if (firstChar == 'N')
								user.Role = 4;
							else
								user.Role = 4; // ya koi default role
							user.Token = "1234";
								user.Status = 1;
								user.StatusdateFrom = DateTime.Now;

								_context.UserLogins.Add(user);
								_context.SaveChanges();

								return new ResultDTO { status = true, result = obj.doctorModel.Id, message = "Registered Sucessfully" };
							}

						}
						return new ResultDTO { status = true, result = obj.doctorModel.Id, message = "Registered Sucessfully" };

					}
					else
					{
						_context.DoctorLabStaffs.Update(obj.doctorModel);
						var output = _context.SaveChanges();
						if (output > 0)
						{
							result = true;
							message = "Updated Doctor/LabStaff Successfully!";
							//now save all attachments if any
							if ((!obj.arrayObj.Any(x => x.attachment != null && x.attachment.Length > 0)))
							{

							}
							else
							{
								// Process and store each applicant result with attachments
								foreach (var row in obj.arrayObj)
								{
									// Create a new ApplicantResult entity and store the attachment (if any)
									var checkFile = _context.HospitalStaffFiles.Where(y => y.AttachmentName == row.AttachmentName
									&& y.AttachmentType == row.AttachmentType && y.HstaffId == row.Id).FirstOrDefault();
									if (checkFile == null)
									{
										HospitalStaffFile expFile = new HospitalStaffFile();
									expFile.HstaffId = obj.doctorModel.Id;
									expFile.AttachmentName = row.AttachmentName;
									expFile.AttachmentType = row.AttachmentType;
									expFile.Id = _context.HospitalStaffFiles.Any() ? _context.HospitalStaffFiles.Max(x => x.Id) + 1 : 1;


										_context.HospitalStaffFiles.Add(expFile); // Add new record for ApplicantResult														 // Save all changes in the context in one go
										_context.SaveChanges();

										//now save file in FileRepository too
										var filePath = await fileStorage.UploadFileAsync(row.attachment, row.Id, "Doctor/StaffFiles", row.AttachmentName);
										if (filePath != null)
										{
											message = "file Saved Successfully!";
											result = true;
										}
									}
								}

							}
							var user = _context.UserLogins.Where(y => y.EmployeeId == obj.doctorModel.Id).SingleOrDefault();
							if (user != null)
							{
								user.Email = obj.doctorModel.Email;
								user.Depcode = obj.doctorModel.CodeDepartment;
								user.HospitalId = obj.doctorModel.CodeHospital;
							_context.SaveChanges();
							}

							return new ResultDTO { status = true, result = obj.doctorModel.Id, message = "Registered Sucessfully" };
						}
						return new ResultDTO { status = false, result = null, message = "You are already Registered, Please use existing account" };

					}
				}
				catch (Exception ex)
				{
					return new ResultDTO { status = false, result = null, message = "Internal server error: " + ex.Message };


				}

			}

			//public async Task<DoctorLabStaff> AddAsync(DoctorLabStaffDTO dto)
			//{
			//	var entity = new DoctorLabStaff
			//	{
			//		Id = dto.Id,
			//		Cnic = dto.Cnic,
			//		Name = dto.Name,
			//		Dob = dto.Dob,
			//		Age = dto.Age,
			//		Phone = dto.Phone,
			//		Email = dto.Email,
			//		Gender = dto.Gender,
			//		Address = dto.Address,
			//		Experience = dto.Experience,
			//		Specialization = dto.Specialization,
			//		Availability = dto.Availability,
			//		Action = dto.Action,
			//		ActionBy = dto.ActionBy,
			//		CodeDepartment = dto.CodeDepartment,
			//		CodeHospital = dto.CodeHospital,
			//		JoiningDate = dto.JoiningDate,
			//		LeftDate = dto.LeftDate
			//	};

			//	_context.DoctorLabStaffs.Add(entity);
			//	await _context.SaveChangesAsync();
			//	return entity;
			//}

			public async Task<DoctorLabStaff> UpdateAsync(string id, DoctorLabStaffDTO dto)
		{
			var entity = await _context.DoctorLabStaffs.FindAsync(id);
			if (entity == null) return null;

			entity.Cnic = dto.Cnic;
			entity.Name = dto.Name;
			entity.Dob = dto.Dob;
			entity.Age = dto.Age;
			entity.Phone = dto.Phone;
			entity.Email = dto.Email;
			entity.Gender = dto.Gender;
			entity.Address = dto.Address;
			entity.Experience = dto.Experience;
			entity.Specialization = dto.Specialization;
			entity.Availability = dto.Availability;
			entity.Action = dto.Action;
			entity.ActionBy = dto.ActionBy;
			entity.CodeDepartment = dto.CodeDepartment;
			entity.CodeHospital = dto.CodeHospital;
			entity.JoiningDate = dto.JoiningDate;
			entity.LeftDate = dto.LeftDate;

			await _context.SaveChangesAsync();
			return entity;
		}

		public async Task<bool> DeleteAsync(string id)
		{

			var entity = _context.DoctorLabStaffs.Where(x => x.Id == id).SingleOrDefault();
			if (entity == null) return false;

			entity.IsDeleted = 4;
			_context.DoctorLabStaffs.Update(entity);
			await _context.SaveChangesAsync();
			//after that deelete its user too

			var userEntity = _context.UserLogins.Where(x => x.EmployeeId == entity.Id).SingleOrDefault();
			if (userEntity == null) return true;

			userEntity.Status = 4;
			_context.UserLogins.Update(userEntity);
			await _context.SaveChangesAsync();


			return true;
		}

		public async Task<bool> ArchiveAccount(string id)
		{
			var entity = _context.DoctorLabStaffs.Where(x => x.Id == id).SingleOrDefault();
			if (entity == null) return false;

			entity.IsDeleted = 2;
			 _context.DoctorLabStaffs.Update(entity);
			await _context.SaveChangesAsync();
			//after that deelete its user too

			var userEntity = _context.UserLogins.Where(x => x.EmployeeId == entity.Id).SingleOrDefault();
			if (userEntity == null) return true;

			userEntity.Status = 2;
			 _context.UserLogins.Update(userEntity);
			await _context.SaveChangesAsync();


			return true;
		}
		public IList getDoctorLabStaffByDep(int? depId, int? id)
		{
			try
			{
				var context = _httpContextAccessor.HttpContext;

				if (context == null)
					return null;

				var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
				var docLabStaff = (from x in _context.DoctorLabStaffs
								   where (id == 0 || x.CodeHospital == id)
								   && (depId==0 || x.CodeDepartment == depId)
								   select new
								   {
									   x.Id,
									   x.Name,
									   x.Email,
									   x.Phone,
									   x.Gender,
									   x.Picture,
									   x.PictureName,
									   x.PictureType,
									   x.Cnic,
									   x.Dob,
									   x.DocFee,
									   x.Address,
									   x.Availability,
									   statusdecode = _context.CodeStaffStatuses.Where(y => y.Code == x.Availability).Select(y => y.Decode).FirstOrDefault(),
									   x.Specialization,
									   x.CodeDepartment,
									   x.CodeHospital,
									   departmentName = _context.HospDepartments.Where(y => y.Code == x.CodeDepartment && y.HospitalId == x.CodeHospital).Select(y => y.Decode).FirstOrDefault(),
									   hospitalName = _context.Hospitals.Where(y => y.Code == x.CodeHospital).Select(y => y.Decode).FirstOrDefault(),
									   x.Age,
									   x.IsDeleted,
									   type = x.Id.StartsWith("D") ? 1 : 2,
									   files = _context.HospitalStaffFiles
							  .Where(y => y.HstaffId == x.Id)
							  .Select(y => new
							  {
								  y.AttachmentName,
								  y.AttachmentType,
							  })
							  .ToList()

								   }).ToList();
				// URL banayenge query ke baad
				var result = docLabStaff.Select(p => new
				{
					p.Id,
					p.Name,
					p.Email,
					p.Phone,
					p.Gender,
					p.Picture,
					p.PictureName,
					p.PictureType,
					p.Cnic,
					p.Dob,
					p.DocFee,
					p.Address,
					p.Availability,
					p.statusdecode,
					p.Specialization,
					p.Age,
					p.CodeDepartment,
					p.departmentName,
					p.hospitalName,
					p.CodeHospital,
					p.type,
					p.IsDeleted,
					files = p.files.Select(f => new
					{
						name = f.AttachmentName,
						type = f.AttachmentType,
						url = $"{baseUrl}/api/patientfiles/download?Id={p.Id}&fileName={Uri.EscapeDataString(f.AttachmentName)}"
					})
				}).ToList();

				return result;
			}
			catch (Exception ex)
			{
				return null;
			}

		}

		public async Task<string> GetTokenNo(int hospitalId, int departmentId, string docId, int visitType, DateTime visitDate)
		{
			try
			{
				// Get relevant visits from the DB
				var visits = await _context.Visits
					.Where(x => x.HospitalId == hospitalId 
					  && x.VisitDate.Date == visitDate.Date &&
							   ((x.VisitDepartment == departmentId && x.DocId == docId && (x.VisitType == visitType || visitType ==7)
							   //|| visitType == 1 || visitType == 8)
							   )))
					.ToListAsync();

				if (!visits.Any())
				{
					return $"001";
				}

				// Now safely extract and parse the numeric token part
				var max = visits
					.Select(v => {
						var tokenPart = v.TokenNo?.Split('-').LastOrDefault();
						return int.TryParse(tokenPart, out var num) ? num : 0;
					})
					.DefaultIfEmpty(0)
					.Max();

				return $"{max + 1:000}";
			}
			catch (Exception ex)
			{
				// Consider logging ex here
				return null;
			}
		}

		public async Task<bool> IsSlotAvailable(int hospitalId, int departmentId, string docId, int visitType, DateTime visitDate, TimeOnly? requestedTime)
		{
			
				try
				{
				var overlappingVisit = await _context.Visits
					.Where(v => v.DocId == docId
						&& v.VisitDate.Date == visitDate.Date
						&& (
							(v.VisitEndTime.HasValue && requestedTime >= v.VisitTime && requestedTime < v.VisitEndTime)
							||
							(!v.VisitEndTime.HasValue && requestedTime == v.VisitTime)
						)
					).FirstOrDefaultAsync();


				return overlappingVisit == null?true:false; // If null, slot is available
				}
				catch (Exception ex)
				{
					// Optional: log exception
					return false;
				}
			

		}

		public IList GetAppointedPatients(string docId, string? pId,int hospitalId)
		{
			try
			{
				var result =( from x in _context.Visits
							 join y in _context.Patients on x.PId equals y.PId
							 join z in _context.DoctorLabStaffs on x.DocId equals z.Id
							 where (x.PId == pId ||pId == "0") && 
							 (x.DocId==docId || (docId=="null" && x.HospitalId == hospitalId)
							 )
							 select new
							 {
								 x.PId,
								 full_name = y.Name,
								 doc_name=z.Name,
								 y.Email,
								 y.Phone,
								 y.Gender,
								 y.Picture,
								 y.Cnic,
								 x.Status,
								 x.Diagnosis,
								 y.Dob,
								 docId= z.Id ,
								 y.Address,
								 statusdecode = _context.CodeAppointStatuses.Where(a => a.Code == x.Status).Select(a => a.Decode).FirstOrDefault(),
								 y.Lastvisit,
								 y.Age,
								 PatientProblem = x.PatientProblem,
								 files = _context.PatientFiles
										 .Where(a => a.PId == x.PId)
										 .Select(a => new
										 {
											 a.AttachmentName,
											 a.AttachmentType,
										 })
										 .ToList()

							 }).ToList();

				return result;

			}catch(Exception ex)
			{
				throw ex;
				return null;
			}
		}
	}
}
