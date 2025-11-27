using API_Model.Interfaces;
using Azure.Core;
using Microsoft.AspNetCore.Http;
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

namespace BAL
{
	public class PatientRepository : IPatient
	{

		private readonly ComprehensiveHospitalManagementContext _context;
		private readonly IFileStorageRepository fileStorage;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public PatientRepository(ComprehensiveHospitalManagementContext context, IFileStorageRepository _fileStorageRepository
			, IHttpContextAccessor httpContextAccessor)
		{
			_context = context;
			fileStorage = _fileStorageRepository;
			_httpContextAccessor = httpContextAccessor;
		}
		public async Task<ResultDTO> AddPatient(PatienData obj)
		{
			try
			{
				//var patientObj = JsonConvert.DeserializeObject<Patient>(obj.patientModel);
				string message = "There is something wrong!";
				bool result = false;
				if (obj.patientModel.PId == "0")
				{
					var check = _context.UserLogins.Where(x => x.Cnic == obj.patientModel.Cnic && x.Status == 1).FirstOrDefault();
					if (check != null)
					{
						return new ResultDTO { status = false, result = null, message = "You are already Registered, Please use existing account" };
					}
					else
					{
						int? maxId = int.Parse(_context.Patients.Max(x => x.PId.Substring(2)) ?? "0");


						//patient.PId = "P-" + (maxId == null ? 1 : maxId + 1);
						//var maxId = _context.Patients
						//	.Select(p => System.Text.RegularExpressions.Regex.Match(p.PId, @"\d+"))
						//	.Where(m => m.Success)
						//	.Select(m => int.Parse(m.Value))
						//	.DefaultIfEmpty(0)
						//	.Max();

						obj.patientModel.PId = "P-" + (maxId + 1);
						obj.patientModel.Status = 1;
						_context.Patients.Add(obj.patientModel);
						var output = _context.SaveChanges();
						if (output > 0)
						{
							if (obj.arrayObj != null)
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
										PatientFile patientFile = new PatientFile();
										patientFile.PId = obj.patientModel.PId;
										patientFile.AttachmentName = row.AttachmentName;
										patientFile.AttachmentType = row.AttachmentType;
										patientFile.Id = _context.PatientFiles.Any() ? _context.PatientFiles.Max(x => x.Id) + 1 : 1;


										_context.PatientFiles.Add(patientFile); // Add new record for ApplicantResult														 // Save all changes in the context in one go
										_context.SaveChanges();

										//now save file in FileRepository too
										var filePath = await fileStorage.UploadFileAsync(row.attachment, row.P_Id, "PatientFiles", row.AttachmentName);
										if (filePath != null)
										{
											message = "file Saved Successfully!";
											result = true;
										}
									}

								}
							}
							UserLogin user = new UserLogin();
							user.Intno = _context.UserLogins.Max(x => x.Intno) + 1;
							user.EmployeeId = obj.patientModel.PId;
							user.Cnic = obj.patientModel.Cnic;
							user.FirstName = obj.patientModel.Name.Split(' ')[0];
							user.LastName = obj.patientModel.Name.Split(" ")[1];
							user.Email = obj.patientModel.Email;
							user.Password = "Pakistan@123";
							user.Role = 2;
							user.Token = "1234";
							user.Status = 1;
							user.StatusdateFrom = DateTime.Now;

							_context.UserLogins.Add(user);
							_context.SaveChanges();

							return new ResultDTO { status = true, result = obj.patientModel.PId, message = "Registered Sucessfully" };
						}

					}
					return new ResultDTO { status = true, result = obj.patientModel.PId, message = "Registered Sucessfully" };

				}
				else
				{
					_context.Patients.Update(obj.patientModel);
					var output = _context.SaveChanges();
					if (output > 0)
					{
						result = true;
						message = "Update Patient Successfully!";
						//now save all attachments if any
						if (obj.arrayObj != null)
						{

							if ((!obj.arrayObj.Any(x => x.attachment != null && x.attachment.Length > 0)))
							{

							}
							else
							{
								// Process and store each applicant result with attachments
								foreach (var row in obj.arrayObj)
								{
									// Create a new ApplicantResult entity and store the attachment (if any)
									var checkFile = _context.PatientFiles.Where(y => y.AttachmentName == row.AttachmentName
									&& y.AttachmentType == row.AttachmentType && y.PId == row.P_Id).FirstOrDefault();
									if (checkFile == null)
									{
										PatientFile patientFile = new PatientFile();
										patientFile.PId = obj.patientModel.PId;
										patientFile.AttachmentName = row.AttachmentName;
										patientFile.AttachmentType = row.AttachmentType;
										patientFile.Id = _context.PatientFiles.Any() ? _context.PatientFiles.Max(x => x.Id) + 1 : 1;


										_context.PatientFiles.Add(patientFile); // Add new record for ApplicantResult														 // Save all changes in the context in one go
										_context.SaveChanges();

										//now save file in FileRepository too
										var filePath = await fileStorage.UploadFileAsync(row.attachment, row.P_Id, "PatientFiles", row.AttachmentName);
										if (filePath != null)
										{
											message = "file Saved Successfully!";
											result = true;
										}
									}
								}

							}
						}
						var user = _context.UserLogins.Where(y => y.EmployeeId == obj.patientModel.PId).SingleOrDefault();
						if (user != null)
						{
							user.Email = obj.patientModel.Email;
							_context.SaveChanges();
						}

						return new ResultDTO { status = true, result = obj.patientModel.PId, message = "Registered Sucessfully" };
					}
					return new ResultDTO { status = false, result = null, message = "You are already Registered, Please use existing account" };

				}
			}
			catch (Exception ex)
			{
				return new ResultDTO { status = false, result = null, message = "Internal server error: " + ex.Message };


			}
		}

		public IList GetPatients(string? p_id)
		{
			try
			{
				var context = _httpContextAccessor.HttpContext;

				if (context == null)
					return null;

				var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
				var patients = (from x in _context.Patients
								where p_id == "0" || x.PId == p_id
								select new
								{
									x.PId,
									x.Name,
									x.Email,
									x.Phone,
									x.Gender,
									x.Picture,
									x.Cnic,
									x.IsDeleted,
									x.Dob,
									x.Address,
									x.Status,
									statusdecode = _context.CodePatientsStatuses.Where(a => a.Code == x.Status).Select(a => a.Decode).FirstOrDefault(),
									x.Lastvisit,
									x.Age,
									problem = _context.Visits.Where(y => y.PId == x.PId && y.VisitDate == x.Lastvisit).Select(y => y.Diagnosis).FirstOrDefault(),
									files = _context.PatientFiles
						   .Where(y => y.PId == x.PId)
						   .Select(y => new
						   {
							   y.AttachmentName,
							   y.AttachmentType,
						   })
						   .ToList()

								}).ToList();
				// URL banayenge query ke baad
				var result = patients.Select(p => new
				{
					p.PId,
					p.Name,
					p.Email,
					p.Phone,
					p.Gender,
					p.Picture,
					p.Cnic,
					p.Dob,
					p.Address,
					p.Status,
					p.statusdecode,
					p.IsDeleted,
					p.Lastvisit,
					p.Age,
					p.problem,
					files = p.files.Select(f => new
					{
						name = f.AttachmentName,
						type = f.AttachmentType,
						url = $"{baseUrl}/api/patientfiles/download?patientId={p.PId}&fileName={Uri.EscapeDataString(f.AttachmentName)}"
					})
				}).ToList();

				return result;
			}
			catch (Exception ex)
			{
				return null;
			}
		}
		public async Task<bool> DeleteAsync(string id)
		{
			var entity = await _context.Patients.FindAsync(id);
			if (entity == null) return false;

			_context.Patients.Remove(entity);
			await _context.SaveChangesAsync();
			//after that deelete its user too

			var userEntity = _context.UserLogins.Where(x => x.EmployeeId == entity.PId).SingleOrDefault();
			if (userEntity == null) return true;

			_context.UserLogins.Remove(userEntity);
			await _context.SaveChangesAsync();


			return true;
		}

		public async Task<bool> ArchiveAccount(string id)
		{
			var entity = _context.Patients.Where(x => x.PId == id).SingleOrDefault();
			if (entity == null) return false;

			entity.IsDeleted = 2;
			_context.Patients.Update(entity);
			await _context.SaveChangesAsync();
			//after that deelete its user too

			var userEntity = _context.UserLogins.Where(x => x.EmployeeId == entity.PId).SingleOrDefault();
			if (userEntity == null) return true;

			userEntity.Status = 2;
			_context.UserLogins.Update(userEntity);
			await _context.SaveChangesAsync();


			return true;
		}

		public IList GetExternalPatientHistory(string p_id)
		{
			var output = (from p in _context.Patients

						  where p.PId == p_id
						  select new
						  {
							  p.PId,
							  p.Name,
							  p.PictureName,
							  p.PictureType
						  }).ToList();
			return output;
		}
	}
}
