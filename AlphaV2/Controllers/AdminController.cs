using AlphaV2.Models;
using Business.Services;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using System.Security.Claims;
using System.Diagnostics;
using Domain.CommonModels;

namespace AlphaV2.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ITeamMemberService _teamMemberService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly INotificationService _notificationService;
        private readonly IProjectService _projectService;
        private readonly IClientService _clientService;
        private readonly IMemberService _memberService;
        private readonly IStatusService _statusService;
        private readonly ILogger<AdminController> _logger;
        private readonly IRoleService _roleService;

        public AdminController(
            ITeamMemberService teamMemberService,
            IWebHostEnvironment webHostEnvironment,
            INotificationService notificationService,
            IProjectService projectService,
            IClientService clientService,
            IMemberService memberService,
            IStatusService statusService,
            ILogger<AdminController> logger,
            IRoleService roleService)
        {
            _teamMemberService = teamMemberService;
            _webHostEnvironment = webHostEnvironment;
            _notificationService = notificationService;
            _projectService = projectService;
            _clientService = clientService;
            _memberService = memberService;
            _statusService = statusService;
            _logger = logger;
            _roleService = roleService;
        }

        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Index()
        {
            var projectsResult = await _projectService.GetProjectsAsync();
            var members = await _memberService.GetAllMembers();
            var clientsResult = await _clientService.GetClientsAsync();

            var viewModel = new ProjectViewModel
            {
                Projects = projectsResult,
                TeamMembers = members.Select(m => new Member
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    Phone = m.PhoneNumber,
                    JobTitle = m.JobTitle,
                    Address = new MemberAddress
                    {
                        StreetName = m.Address?.StreetName,
                        PostalCode = m.Address?.PostalCode,
                        City = m.Address?.City
                    }
                }).ToList(),
                Clients = clientsResult.Result?.ToList() ?? new List<Client>()
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> TeamMembers()
        {
            try
            {
                var result = await _teamMemberService.GetAllAsync();
                if (!result.Succeeded || result.Result == null)
                {
                    TempData["Error"] = "Failed to load team members";
                    return View("Members", new List<Member>());
                }

                var members = result.Result.Select(e => new Member
                {
                    Id = e.Id.ToString(),
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    JobTitle = e.JobTitle,
                    ProfileImage = e.ProfileImage,
                    Address = new MemberAddress
                    {
                        StreetName = e.Address?.StreetName,
                        PostalCode = e.Address?.PostalCode,
                        City = e.Address?.City
                    }
                }).ToList();

                return View("Members", members);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading team members");
                TempData["Error"] = "An error occurred while loading team members";
                return View("Members", new List<Member>());
            }
        }

        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Members()
        {
            var result = await _teamMemberService.GetAllAsync();

            var viewModel = result.Result?
                .Select(e => new Member
                {
                    Id = e.Id.ToString(),
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    JobTitle = e.JobTitle,
                    ProfileImage = e.ProfileImage,
                    Address = new MemberAddress
                    {
                        StreetName = e.Address?.StreetName,
                        PostalCode = e.Address?.PostalCode,
                        City = e.Address?.City
                    }
                });

            return View(viewModel);
        }

        public async Task<IActionResult> Projects()
        {
            try
            {
                var membersResult = await _teamMemberService.GetAllAsync();
                var projectsResult = await _projectService.GetProjectsAsync();
                var clientsResult = await _clientService.GetClientsAsync();
                var statusesResult = await _statusService.GetStatusesAsync();

                if (!projectsResult.Succeeded || projectsResult.Result == null)
                {
                    TempData["Error"] = "Failed to load projects";
                    return View(new ProjectViewModel());
                }

                var allProjects = projectsResult.Result;
                var startedProjects = allProjects.Where(p => p.EndDate >= DateTime.Today).ToList();
                var completedProjects = allProjects.Where(p => p.EndDate < DateTime.Today).ToList();

                ViewBag.ProjectCounts = new
                {
                    All = allProjects.Count(),
                    Started = startedProjects.Count(),
                    Completed = completedProjects.Count()
                };

                var viewModel = new ProjectViewModel
                {
                    Projects = projectsResult,
                    TeamMembers = membersResult.Result?.Select(m => new Member
                    {
                        Id = m.Id.ToString(),
                        FirstName = m.FirstName,
                        LastName = m.LastName,
                        Email = m.Email,
                        Phone = m.Phone,
                        JobTitle = m.JobTitle,
                        ProfileImage = m.ProfileImage,
                        Address = new MemberAddress
                        {
                            StreetName = m.Address?.StreetName,
                            PostalCode = m.Address?.PostalCode,
                            City = m.Address?.City
                        }
                    }).ToList() ?? new(),
                    Clients = clientsResult.Result?.ToList() ?? new(),
                    AddProject = new AddProjectForm
                    {
                        StartDate = DateTime.Today,
                        EndDate = DateTime.Today.AddDays(30),
                        StatusId = 1,
                        TeamMemberIds = new List<string>()
                    }
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while loading the projects page";
                return View(new ProjectViewModel());
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddProject(ProjectViewModel model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please check your input and try again.";
                return RedirectToAction(nameof(Projects));
            }

            try
            {
                var newClient = new Client
                {
                    Name = model.AddProject.ClientName,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                
                var clientResult = await _clientService.CreateClientAsync(newClient);
                if (!clientResult.Succeeded || clientResult.Result == null)
                {
                    TempData["Error"] = "Failed to create client";
                    return RedirectToAction(nameof(Projects));
                }

                string? imagePath = null;
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadDir);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadDir, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await imageFile.CopyToAsync(stream);

                    imagePath = "/uploads/" + fileName;
                }

                var projectFormData = new AddProjectFormData
                {
                    Id = Guid.NewGuid().ToString(),
                    ProjectName = model.AddProject.ProjectName,
                    Description = model.AddProject.Description,
                    StartDate = model.AddProject.StartDate,
                    EndDate = model.AddProject.EndDate,
                    Image = imagePath,
                    StatusId = model.AddProject.StatusId,
                    ClientId = clientResult.Result.Id,
                    Budget = model.AddProject.Budget,
                    TeamMemberIds = model.AddProject.TeamMemberIds
                };

                var result = await _projectService.CreateProjectAsync(projectFormData);
                if (!result.Succeeded)
                {
                    TempData["Error"] = "Failed to create project";
                    return RedirectToAction(nameof(Projects));
                }

                if (model.AddProject.TeamMemberIds?.Any() == true)
                {
                    foreach (var memberId in model.AddProject.TeamMemberIds)
                    {
                        var memberResult = await _projectService.AddProjectMemberAsync(projectFormData.Id, memberId);
                        if (!memberResult.Succeeded)
                        {
                            _logger?.LogError($"Failed to add member {memberId} to project: {memberResult.Error}");
                        }
                    }
                }
                await _notificationService.AddAsync(new NotificationModel
                {
                    Message = $"New project '{model.AddProject.ProjectName}' has been created.",
                    Timestamp = DateTime.Now
                });

                TempData["Success"] = "Project created successfully";
                return RedirectToAction(nameof(Projects));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An unexpected error occurred while creating the project";
                _logger?.LogError($"Error creating project: {ex.Message}");
                return RedirectToAction(nameof(Projects));
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProject(ProjectViewModel model, IFormFile? imageFile)
        {
            if (model?.AddProject == null)
            {
                TempData["ProjectError"] = "Missing project data.";
                return RedirectToAction("Projects");
            }

            string? imagePath = model.AddProject.Image;
            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadDir);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadDir, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await imageFile.CopyToAsync(stream);

                imagePath = "/uploads/" + fileName;
            }

            if (!string.IsNullOrEmpty(model.AddProject.ClientId) && !string.IsNullOrEmpty(model.AddProject.ClientName))
            {
                var clientResult = await _clientService.GetClientAsync(model.AddProject.ClientId);
                if (clientResult.Succeeded && clientResult.Result != null)
                {
                    var client = clientResult.Result;
                    if (client.Name != model.AddProject.ClientName)
                    {
                        client.Name = model.AddProject.ClientName;
                        await _clientService.UpdateClientAsync(client);
                    }
                }
            }

            var formData = new AddProjectFormData
            {
                Id = model.AddProject.Id,
                ProjectName = model.AddProject.ProjectName,
                Description = model.AddProject.Description,
                StartDate = model.AddProject.StartDate,
                EndDate = model.AddProject.EndDate,
                Image = imagePath,
                StatusId = model.AddProject.StatusId,
                TeamMemberIds = model.AddProject.TeamMemberIds,
                ClientId = model.AddProject.ClientId ?? string.Empty,
                Budget = model.AddProject.Budget
            };

            var result = await _projectService.UpdateProjectAsync(formData);

            if (result.Succeeded)
                return RedirectToAction("Projects");

            TempData["ProjectError"] = result.Error;
            return RedirectToAction("Projects");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProject(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ProjectError"] = "Missing project ID.";
                return RedirectToAction("Projects");
            }

            var result = await _projectService.DeleteProjectAsync(id);

            if (result.Succeeded)
                return RedirectToAction("Projects");

            TempData["ProjectError"] = result.Error;
            return RedirectToAction("Projects");
        }

        [HttpGet]
        public async Task<IActionResult> GetProjectForEdit(string id)
        {
            var result = await _projectService.GetProjectAsync(id);

            if (!result.Succeeded || result.Result == null)
                return NotFound();

            var model = new ProjectViewModel
            {
                AddProject = new AddProjectForm
                {
                    Id = result.Result.Id,
                    ProjectName = result.Result.ProjectName,
                    Description = result.Result.Description,
                    StartDate = result.Result.StartDate,
                    EndDate = result.Result.EndDate,
                    StatusId = result.Result.Status?.Id ?? 0,
                    Status = result.Result.Status?.StatusName,
                    Image = result.Result.Image,
                    TeamMemberIds = (result.Result.Members ?? Enumerable.Empty<Member>()).Select(m => m.Id).Where(id => id != null).Select(id => id!).ToList(),
                    ClientId = result.Result.Client?.Id ?? string.Empty,
                    ClientName = result.Result.Client?.Name ?? string.Empty,
                    Budget = result.Result.Budget
                }
            };

            var teamMembersResult = await _teamMemberService.GetAllAsync();
            if (teamMembersResult.Succeeded && teamMembersResult.Result != null)
            {
                model.TeamMembers = teamMembersResult.Result.Select(e => new Member
                {
                    Id = e.Id.ToString(),
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    JobTitle = e.JobTitle,
                    ProfileImage = e.ProfileImage
                }).ToList();
            }

            var clientsResult = await _clientService.GetClientsAsync();
            if (clientsResult.Succeeded && clientsResult.Result != null)
            {
                model.Clients = clientsResult.Result.ToList();
            }

            ViewBag.ProjectId = id;
            return PartialView("Partials/_EditProjectPartial", model);
        }

        private async Task<List<Member>> GetMappedTeamMembersAsync()
        {
            var teamMembersResult = await _teamMemberService.GetAllAsync();

            if (!teamMembersResult.Succeeded || teamMembersResult.Result == null)
                return new List<Member>();

            return teamMembersResult.Result.Select(t => new Member
            {
                Id = t.Id.ToString(),
                FirstName = t.FirstName,
                LastName = t.LastName,
                Email = t.Email,
                Phone = t.Phone,
                JobTitle = t.JobTitle,
                ProfileImage = t.ProfileImage
            }).ToList();
        }

        [HttpPost]
        public async Task<IActionResult> AddMember(AddMemberFormModel model, IFormFile? imageFile)
        {
            var result = await _teamMemberService.AddMemberAsync(model, imageFile, _webHostEnvironment.WebRootPath);

            if (result.Succeeded)
            {
                await _notificationService.AddAsync(new NotificationModel
                {
                    Message = $"New member '{model.FirstName} {model.LastName}' added.",
                    Timestamp = DateTime.Now
                });

                return RedirectToAction("Members");
            }

            ViewBag.ShowAddMemberModal = true;
            var teamMembers = await GetMappedTeamMembersAsync();
            return View("Members", teamMembers);
        }

        [HttpGet]
        public async Task<IActionResult> GetMemberForEdit(int id)
        {
            var result = await _teamMemberService.GetByIdAsync(id);
            if (!result.Succeeded || result.Result == null)
                return NotFound();

            var model = new AddMemberFormModel
            {
                FirstName = result.Result.FirstName,
                LastName = result.Result.LastName,
                Email = result.Result.Email,
                Phone = result.Result.Phone,
                JobTitle = result.Result.JobTitle,
                DateOfBirth = result.Result.DateOfBirth,
                ProfileImage = string.IsNullOrEmpty(result.Result.ProfileImage) ? "/images/default-avatar.png" : "/uploads/" + result.Result.ProfileImage,
                Address = new MemberAddressModel
                {
                    StreetName = result.Result.Address?.StreetName ?? "",
                    PostalCode = result.Result.Address?.PostalCode ?? "",
                    City = result.Result.Address?.City ?? ""
                }
            };

            model.SetBirthFields();

            ViewBag.MemberId = id;
            return PartialView("Partials/_EditMemberPartial", model);
        }

        [HttpPost]
        public async Task<IActionResult> EditMember(int id, AddMemberFormModel model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please check your input and try again.";
                return RedirectToAction(nameof(Members));
            }

            try
            {
                var result = await _teamMemberService.UpdateMemberAsync(id, model, imageFile, _webHostEnvironment.WebRootPath);

                if (result.Succeeded)
                {
                    await _notificationService.AddAsync(new NotificationModel
                    {
                        Message = $"Member '{model.FirstName} {model.LastName}' has been updated.",
                        Timestamp = DateTime.Now
                    });
                    TempData["Success"] = "Member updated successfully";
                    return RedirectToAction(nameof(Members));
                }

                TempData["Error"] = result.Error ?? "Failed to update member";
                return RedirectToAction(nameof(Members));
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error updating member: {ex.Message}");
                TempData["Error"] = "An unexpected error occurred while updating the member";
                return RedirectToAction(nameof(Members));
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var result = await _teamMemberService.DeleteMemberAsync(id);
            return result.Succeeded ? RedirectToAction("Members") : BadRequest(result.Error);
        }

        [HttpPost]
        public async Task<IActionResult> ClearNotifications()
        {
            await _notificationService.ClearAdminNotificationsAsync();
            return Ok();
        }

        [HttpGet]
        public IActionResult GetNotifications()
        {
            return ViewComponent("Notification");
        }

        [HttpGet]
        public async Task<IActionResult> GetClients()
        {
            var result = await _clientService.GetClientsAsync();
            return Json(result.Result);
        }

        [HttpGet]
        public async Task<IActionResult> GetTeamMembers()
        {
            var result = await _teamMemberService.GetAllAsync();
            
            if (!result.Succeeded || result.Result == null)
                return Json(new List<object>());
                
            var members = result.Result.Select(e => new
            {
                id = e.Id.ToString(),
                firstName = e.FirstName,
                lastName = e.LastName,
                email = e.Email,
                phone = e.Phone,
                jobTitle = e.JobTitle,
                profileImage = e.ProfileImage ?? "/images/avatar-male.svg"
            }).ToList();
            
            return Json(members);
        }

        [HttpGet]
        public async Task<IActionResult> TeamMemberSelector(string projectId)
        {
            var projectResult = await _projectService.GetProjectAsync(projectId);
            if (!projectResult.Succeeded || projectResult.Result == null)
                return NotFound();

            var currentMemberIds = projectResult.Result.Members?.Select(m => m.Id).ToHashSet() ?? new HashSet<string>();

            var teamMembersResult = await _teamMemberService.GetAllAsync();
            if (!teamMembersResult.Succeeded || teamMembersResult.Result == null)
                return NotFound();

            var availableMembers = teamMembersResult.Result
                .Where(t => !currentMemberIds.Contains(t.Id.ToString()))
                .Select(t => new Member
                {
                    Id = t.Id.ToString(),
                    FirstName = t.FirstName,
                    LastName = t.LastName,
                    Email = t.Email,
                    Phone = t.Phone,
                    JobTitle = t.JobTitle,
                    ProfileImage = t.ProfileImage
                })
                .ToList();

            ViewBag.ProjectId = projectId;
            return PartialView("Partials/_TeamMemberSelector", availableMembers);
        }

        [HttpPost]
        public async Task<IActionResult> AddProjectMember(string projectId, string memberId)
        {
            if (string.IsNullOrEmpty(projectId) || string.IsNullOrEmpty(memberId))
                return BadRequest("Project ID and Member ID are required");

            var result = await _projectService.AddProjectMemberAsync(projectId, memberId);
            
            if (result.Succeeded)
            {
                await _notificationService.AddAsync(new NotificationModel
                {
                    Message = $"Team member added to project.",
                    Timestamp = DateTime.Now
                });
                return Ok();
            }

            return BadRequest(result.Error);
        }

        [HttpGet]
        public async Task<IActionResult> SearchProjects(string query, string status = "all")
        {
            try
            {
                _logger?.LogInformation($"SearchProjects called with query: '{query}', status: {status}");

                var projectsResult = await _projectService.GetProjectsAsync();
                if (!projectsResult.Succeeded || projectsResult.Result == null)
                {
                    _logger?.LogError("Failed to load projects for search");
                    return Json(new { success = false, error = "Failed to load projects" });
                }

                var projects = projectsResult.Result?.ToList() ?? new List<Project>();
                _logger?.LogInformation($"Found {projects.Count} total projects");
                
                if (!string.IsNullOrEmpty(query))
                {
                    query = query.ToLower();
                    projects = projects.Where(p => 
                        (p.ProjectName?.ToLower() ?? string.Empty).Contains(query) ||
                        (p.Description?.ToLower() ?? string.Empty).Contains(query) ||
                        (p.Client?.Name?.ToLower() ?? string.Empty).Contains(query)
                    ).ToList();
                    _logger?.LogInformation($"After query filter: {projects.Count} projects match");
                }

                if (status != "all")
                {
                    var today = DateTime.Today;
                    projects = status switch
                    {
                        "started" => projects.Where(p => p.EndDate >= today).ToList(),
                        "completed" => projects.Where(p => p.EndDate < today).ToList(),
                        _ => projects
                    };
                    _logger?.LogInformation($"After status filter: {projects.Count} projects match");
                }

                var result = projects.Select(p => new
                {
                    id = p.Id,
                    name = p.ProjectName,
                    description = p.Description,
                    client = p.Client?.Name,
                    startDate = p.StartDate.ToString("yyyy-MM-dd"),
                    endDate = p.EndDate.ToString("yyyy-MM-dd"),
                    status = p.EndDate >= DateTime.Today ? "started" : "completed",
                    image = p.Image ?? "/images/default-project.png",
                    members = p.Members?.Select(m => new
                    {
                        id = m.Id,
                        name = $"{m.FirstName} {m.LastName}",
                        image = m.ProfileImage ?? "/images/default-avatar.png"
                    })
                });

                _logger?.LogInformation($"Returning {result.Count()} projects in search results");
                return Json(new { success = true, projects = result });
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error searching projects: {ex.Message}");
                return Json(new { success = false, error = "An error occurred while searching projects" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchMembers(string query)
        {
            try
            {
                _logger?.LogInformation($"SearchMembers called with query: '{query}'");

                var membersResult = await _teamMemberService.GetAllAsync();
                if (!membersResult.Succeeded || membersResult.Result == null)
                {
                    _logger?.LogError("Failed to load members for search");
                    return Json(new List<object>());
                }

                var members = membersResult.Result;
                _logger?.LogInformation($"Found {members.Count()} total members");

                if (!string.IsNullOrEmpty(query))
                {
                    query = query.ToLower();
                    members = members.Where(m =>
                        m.FirstName.ToLower().Contains(query) ||
                        m.LastName.ToLower().Contains(query) ||
                        m.JobTitle?.ToLower().Contains(query) == true ||
                        m.Email.ToLower().Contains(query)
                    );
                    _logger?.LogInformation($"After query filter: {members.Count()} members match");
                }

                var result = members.Select(m => new
                {
                    id = m.Id.ToString(),
                    firstName = m.FirstName,
                    lastName = m.LastName,
                    jobTitle = m.JobTitle,
                    email = m.Email,
                    phone = m.Phone,
                    profileImage = string.IsNullOrEmpty(m.ProfileImage) ? "/images/avatar-male.svg" : "/uploads/" + m.ProfileImage
                });

                _logger?.LogInformation($"Returning {result.Count()} members in search results");
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error searching members: {ex.Message}");
                return Json(new List<object>());
            }
        }

        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Settings()
        {
            var members = await _memberService.GetAllMembers();
            var viewModel = members.Select(m => new Member
            {
                Id = m.Id,
                FirstName = m.FirstName,
                LastName = m.LastName,
                Email = m.Email
            });

            return View(viewModel);
        }


        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> PromoteToAdmin(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return BadRequest("Email is required");
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return BadRequest("Invalid email format");
            }

            var user = await _memberService.GetMemberByEmailAsync(email);
            if (!user.Succeeded || user.Result == null)
            {
                return NotFound("User not found");
            }

            var currentRoles = await _roleService.GetUserRolesAsync(user.Result?.Id ?? string.Empty);
            if (currentRoles.Succeeded && (currentRoles.Result?.Contains("Administrator") ?? false))
            {
                return BadRequest("User is already an administrator");
            }

            var result = await _roleService.AssignRoleAsync(user.Result?.Id ?? string.Empty, "Administrator");
            if (!result.Succeeded)
            {
                _logger.LogError($"Failed to promote user {email} to admin: {result.Error}");
                return BadRequest(result.Error ?? "Failed to promote user to admin");
            }

            return Ok(new { message = "User promoted to administrator successfully" });
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DemoteFromAdmin(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User ID is required");
            }

            var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUser == userId)
            {
                return BadRequest("You cannot demote yourself from administrator");
            }

            var currentRoles = await _roleService.GetUserRolesAsync(userId);
            if (!currentRoles.Succeeded || !(currentRoles.Result?.Contains("Administrator") ?? false))
            {
                return BadRequest("User is not an administrator");
            }

            var result = await _roleService.RemoveRoleAsync(userId, "Administrator");
            if (!result.Succeeded)
            {
                _logger.LogError($"Failed to demote user {userId} from admin: {result.Error}");
                return BadRequest(result.Error ?? "Failed to demote user from admin");
            }

            return Ok(new { message = "User demoted from administrator successfully" });
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAdministrators()
        {
            try
            {
                var allMembers = await _memberService.GetAllMembers();
                if (allMembers == null)
                {
                    return Json(new List<object>());
                }

                var administrators = new List<object>();
                foreach (var member in allMembers)
                {
                    var roles = await _roleService.GetUserRolesAsync(member.Id);
                    if (roles.Succeeded && (roles.Result?.Contains("Administrator") ?? false))
                    {
                        administrators.Add(new
                        {
                            id = member.Id,
                            fullName = $"{member.FirstName} {member.LastName}",
                            email = member.Email
                        });
                    }
                }

                return Json(administrators);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting administrators: {ex.Message}");
                return Json(new List<object>());
            }
        }
    }
}