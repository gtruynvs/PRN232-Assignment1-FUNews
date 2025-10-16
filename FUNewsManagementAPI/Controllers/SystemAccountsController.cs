using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Services;
using FUNewsManagementAPI.DTOs;
using BusinessObjects;
using DataAccessObjects;

namespace FUNewsManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemAccountsController : ControllerBase
    {
        private readonly ISystemAccountService _systemAccountService;
        private readonly FunewsManagementContext _context;

        public SystemAccountsController(ISystemAccountService systemAccountService, FunewsManagementContext context)
        {
            _systemAccountService = systemAccountService;
            _context = context;
        }

        /// <summary>
        /// Get all system accounts (OData enabled)
        /// </summary>
        [HttpGet]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        public IQueryable<SystemAccount> GetSystemAccounts()
        {
            return _context.SystemAccounts
                .Include(s => s.NewsArticles);
        }

        /// <summary>
        /// Get all system accounts (legacy DTO list)
        /// </summary>
        [HttpGet("legacy")]
        public ActionResult<IEnumerable<SystemAccountDTO>> GetSystemAccountsLegacy()
        {
            try
            {
                var accounts = _systemAccountService.GetAll();
                var accountDTOs = accounts.Select(a => new SystemAccountDTO
                {
                    AccountId = a.AccountId,
                    AccountName = a.AccountName,
                    AccountEmail = a.AccountEmail,
                    AccountRole = a.AccountRole,
                    RoleName = GetRoleName(a.AccountRole)
                }).ToList();

                return Ok(accountDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Get system account by ID
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<SystemAccountDTO> GetSystemAccount(short id)
        {
            try
            {
                var account = _systemAccountService.GetById(id);
                if (account == null)
                {
                    return NotFound(new { message = "System account not found" });
                }

                var accountDTO = new SystemAccountDTO
                {
                    AccountId = account.AccountId,
                    AccountName = account.AccountName,
                    AccountEmail = account.AccountEmail,
                    AccountRole = account.AccountRole,
                    RoleName = GetRoleName(account.AccountRole)
                };

                return Ok(accountDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new system account
        /// </summary>
        [HttpPost]
        public ActionResult<SystemAccountDTO> CreateSystemAccount([FromBody] CreateSystemAccountDTO createAccountDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if email already exists
                var existingAccount = _systemAccountService.GetByEmail(createAccountDTO.AccountEmail);
                if (existingAccount != null)
                {
                    return Conflict(new { message = "An account with this email already exists" });
                }

                var account = new SystemAccount
                {
                    AccountName = createAccountDTO.AccountName,
                    AccountEmail = createAccountDTO.AccountEmail,
                    AccountPassword = createAccountDTO.AccountPassword, // In production, hash this password
                    AccountRole = createAccountDTO.AccountRole
                };

                _systemAccountService.Add(account);

                var accountDTO = new SystemAccountDTO
                {
                    AccountId = account.AccountId,
                    AccountName = account.AccountName,
                    AccountEmail = account.AccountEmail,
                    AccountRole = account.AccountRole,
                    RoleName = GetRoleName(account.AccountRole)
                };

                return CreatedAtAction(nameof(GetSystemAccount), new { id = account.AccountId }, accountDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing system account
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult UpdateSystemAccount(short id, [FromBody] UpdateSystemAccountDTO updateAccountDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingAccount = _systemAccountService.GetById(id);
                if (existingAccount == null)
                {
                    return NotFound(new { message = "System account not found" });
                }

                // Check if email is being changed and if it already exists
                if (updateAccountDTO.AccountEmail != null && updateAccountDTO.AccountEmail != existingAccount.AccountEmail)
                {
                    var emailExists = _systemAccountService.GetByEmail(updateAccountDTO.AccountEmail);
                    if (emailExists != null)
                    {
                        return Conflict(new { message = "An account with this email already exists" });
                    }
                }

                if (updateAccountDTO.AccountName != null)
                    existingAccount.AccountName = updateAccountDTO.AccountName;
                if (updateAccountDTO.AccountEmail != null)
                    existingAccount.AccountEmail = updateAccountDTO.AccountEmail;
                if (updateAccountDTO.AccountPassword != null)
                    existingAccount.AccountPassword = updateAccountDTO.AccountPassword; // In production, hash this password
                if (updateAccountDTO.AccountRole.HasValue)
                    existingAccount.AccountRole = updateAccountDTO.AccountRole;

                _systemAccountService.Update(existingAccount);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete a system account
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult DeleteSystemAccount(short id)
        {
            try
            {
                var account = _systemAccountService.GetById(id);
                if (account == null)
                {
                    return NotFound(new { message = "System account not found" });
                }

                _systemAccountService.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Search system accounts
        /// </summary>
        [HttpGet("search")]
        public ActionResult<IEnumerable<SystemAccountDTO>> SearchSystemAccounts([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    return BadRequest(new { message = "Search keyword is required" });
                }

                var accounts = _systemAccountService.Search(keyword);
                var accountDTOs = accounts.Select(a => new SystemAccountDTO
                {
                    AccountId = a.AccountId,
                    AccountName = a.AccountName,
                    AccountEmail = a.AccountEmail,
                    AccountRole = a.AccountRole,
                    RoleName = GetRoleName(a.AccountRole)
                }).ToList();

                return Ok(accountDTOs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Login system account
        /// </summary>
        [HttpPost("login")]
        public ActionResult<LoginResponseDTO> Login([FromBody] LoginDTO loginDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var account = _systemAccountService.Login(loginDTO.UsernameOrEmail, loginDTO.Password);
                if (account == null)
                {
                    return Unauthorized(new LoginResponseDTO
                    {
                        Success = false,
                        Message = "Invalid username/email or password"
                    });
                }

                var accountDTO = new SystemAccountDTO
                {
                    AccountId = account.AccountId,
                    AccountName = account.AccountName,
                    AccountEmail = account.AccountEmail,
                    AccountRole = account.AccountRole,
                    RoleName = GetRoleName(account.AccountRole)
                };

                return Ok(new LoginResponseDTO
                {
                    Success = true,
                    Message = "Login successful",
                    Account = accountDTO,
                    Token = "dummy-token" // In production, generate a real JWT token
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = "Internal server error",
                    Account = null
                });
            }
        }

        /// <summary>
        /// Authenticate system account
        /// </summary>
        [HttpPost("authenticate")]
        public ActionResult<LoginResponseDTO> Authenticate([FromBody] LoginDTO loginDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var account = _systemAccountService.Authenticate(loginDTO.UsernameOrEmail, loginDTO.Password);
                if (account == null)
                {
                    return Unauthorized(new LoginResponseDTO
                    {
                        Success = false,
                        Message = "Invalid email or password"
                    });
                }

                var accountDTO = new SystemAccountDTO
                {
                    AccountId = account.AccountId,
                    AccountName = account.AccountName,
                    AccountEmail = account.AccountEmail,
                    AccountRole = account.AccountRole,
                    RoleName = GetRoleName(account.AccountRole)
                };

                return Ok(new LoginResponseDTO
                {
                    Success = true,
                    Message = "Authentication successful",
                    Account = accountDTO,
                    Token = "dummy-token" // In production, generate a real JWT token
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new LoginResponseDTO
                {
                    Success = false,
                    Message = "Internal server error",
                    Account = null
                });
            }
        }

        private string GetRoleName(int? role)
        {
            return role switch
            {
                0 => "Admin",
                1 => "Staff", 
                2 => "Lecturer",
                _ => "Unknown"
            };
        }

        // Removed extra OData-prefixed endpoints and SingleResult; base GET already supports OData
    }
}
