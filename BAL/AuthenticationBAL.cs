using Models.DTO;
using Models.Interfaces;
using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
	public class AuthenticationBAL : IAuthentication
	{
		private readonly ComprehensiveHospitalManagementContext _context;
		public AuthenticationBAL(ComprehensiveHospitalManagementContext context)
		{
			_context = context;
		}

		public object AuthUser(string username, string password)
		{

			UserLoginDTO result = new UserLoginDTO();
			bool status = false;
			string message = "User not found";
			try
			{
				var user = _context.UserLogins
							.FirstOrDefault(x => x.Email == username);

				if (user == null)
				{
					return new
					{
						Result = result,
						Status = status,
						Message = message
					};
				}
				else
				{

					// Assuming password hashing is used (e.g., BCrypt)
					if (!VerifyPassword(password, user.Password))
					{
						return new
						{
							result = result,
							status = false,
							message = "Invalid credentials"
						};
					}
					else
					{
						if (user.Status!= null && user.Status!=1)
						{
							return new
							{
								Result = result,
								Status = false,
								Message = $"You can't login as your Account is  { _context.CodeStatuses.Where(st=>st.Code==user.Status).Select(st=>st.Decode).FirstOrDefault()}"
							};
						}

						// Constructing DTO to return safe user data
						var userDto = new UserLoginDTO
						{
							id = user.Intno,
							email = user.Email,
							firstName = user.FirstName,
							lastName = user.LastName,
							role = _context.Roles.Where(y => y.Code == user.Role).Select(y => y.Decode).FirstOrDefault(),
							token = user.Token,
							cnic = user.Cnic,
							avatar = "",
							depcode = user.Depcode,
							depname = _context.HospDepartments.Where(y=>y.Code==user.Depcode && y.HospitalId==user.HospitalId).Select(y => y.Decode).FirstOrDefault(),
					        isreset = user.Isreset,
							employeeId = user.EmployeeId,
							codeDesignation = user.CodeDesignation,
							designation = _context.CodeDesignations.Where(y => y.Code == user.CodeDesignation)
												.Select(y => y.Decode) // Ensure you get a valid value
												.FirstOrDefault(),
							isEmailSent = user.IsEmailSent,
							userProfile = user.UserProfile,
							HospitalId=user.HospitalId,
							HospitalName= _context.Hospitals.Where(y=>y.Code==user.HospitalId).Select(y=>y.Decode).FirstOrDefault()
						};

						return new
						{
							result = userDto,
							status = true,
							message = "Login Successfully"
						};
					}
				}

			}
			catch (Exception ex)
			{
				return new
				{
					result = result,
					status = false,
					message = "An error occurred",
					errorDetails = ex.Message
				};
			}
		}

		// Example function to verify hashed password
		private bool VerifyPassword(string inputPassword, string storedPassword)
		{
			if(storedPassword == inputPassword)
				return true;
			else
				return false;
		}

	}
}
