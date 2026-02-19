using CreateX2026.Data;
using CreateX2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CreateX2026.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public IndexModel(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Registration Registration { get; set; } = new();

        [BindProperty]
        public IFormFile? UploadFile { get; set; }

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public List<SelectListItem> States { get; set; } = new();
        public List<SelectListItem> Districts { get; set; } = new();

        private void LoadStateDistricts()
        {
            States = LocationData.GetStates()
                .Select(s => new SelectListItem(s, s))
                .ToList();

            // If a state is already selected (e.g. on post-back), load its districts
            if (!string.IsNullOrEmpty(Registration.State))
            {
                Districts = LocationData.GetDistricts(Registration.State)
                    .Select(d => new SelectListItem(d, d))
                    .ToList();
            }
        }

        public void OnGet()
        {
            LoadStateDistricts();
        }

        // AJAX endpoint: GET /Index?handler=Districts&state=Tamil+Nadu
        public JsonResult OnGetDistricts(string state)
        {
            var districts = LocationData.GetDistricts(state);
            return new JsonResult(districts);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Remove empty team member rows before validation
            Registration.TeamMembers = Registration.TeamMembers
                .Where(m => !string.IsNullOrWhiteSpace(m.Name) || !string.IsNullOrWhiteSpace(m.Gender) || !string.IsNullOrWhiteSpace(m.Mobile))
                .ToList();

            // Check for Duplicate Email
            if (await _context.Registrations.AnyAsync(r => r.Email == Registration.Email))
            {
                ModelState.AddModelError("Registration.Email", "This email address is already registered.");
                ErrorMessage = "This email address is already registered.";
                LoadStateDistricts();
                return Page();
            }

            // Clear ModelState errors for removed (empty) team member indices
            var keysToRemove = ModelState.Keys
                .Where(k => k.StartsWith("Registration.TeamMembers"))
                .ToList();
            foreach (var key in keysToRemove)
                ModelState.Remove(key);

            // Re-validate remaining team members
            for (int i = 0; i < Registration.TeamMembers.Count; i++)
            {
                var m = Registration.TeamMembers[i];
                if (string.IsNullOrWhiteSpace(m.Name))
                    ModelState.AddModelError($"Registration.TeamMembers[{i}].Name", "Member Name is required");
                if (string.IsNullOrWhiteSpace(m.Gender))
                    ModelState.AddModelError($"Registration.TeamMembers[{i}].Gender", "Gender is required");
                if (string.IsNullOrWhiteSpace(m.Mobile))
                    ModelState.AddModelError($"Registration.TeamMembers[{i}].Mobile", "Mobile is required");

                // Check for duplicates within the list
                var duplicate = Registration.TeamMembers.Where((tm, idx) => idx != i && tm.Name.Equals(m.Name, StringComparison.OrdinalIgnoreCase) && tm.Mobile == m.Mobile).FirstOrDefault();
                if (duplicate != null)
                {
                    ModelState.AddModelError($"Registration.TeamMembers[{i}].Name", "Duplicate member details found.");
                    ModelState.AddModelError($"Registration.TeamMembers[{i}].Mobile", "Duplicate member details found.");
                }
            }

            // Validate Accommodation Count
            if (Registration.Accommodation == "Yes")
            {
                var femaleCount = Registration.TeamMembers.Count(m => m.Gender == "Female");
                if (Registration.AccomCount > femaleCount)
                {
                    ModelState.AddModelError("Registration.AccomCount", $"Accommodation count cannot exceed the number of female team members ({femaleCount}).");
                }
            }

            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please correct the errors in the form.";
                LoadStateDistricts();
                return Page();
            }

            try
            {
                // File Upload Logic
                if (UploadFile != null)
                {
                    if (UploadFile.Length > 10 * 1024 * 1024) // 10MB
                    {
                        ModelState.AddModelError("UploadFile", "File size cannot exceed 10MB.");
                        ErrorMessage = "File size cannot exceed 10MB.";
                        LoadStateDistricts();
                        return Page();
                    }

                    var allowedExtensions = Registration.Track == "Idea" ? new[] { ".pdf", ".ppt", ".pptx" } : new[] { ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(UploadFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("UploadFile", $"Invalid file type. Allowed: {string.Join(", ", allowedExtensions)}");
                        ErrorMessage = $"Invalid file type. Allowed: {string.Join(", ", allowedExtensions)}";
                        LoadStateDistricts();
                        return Page();
                    }

                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await UploadFile.CopyToAsync(stream);
                    }

                    Registration.FilePath = $"/uploads/{fileName}";
                }
                else if (Registration.Track != null)
                {
                     if (string.IsNullOrEmpty(Registration.FilePath))
                     {
                         ModelState.AddModelError("UploadFile", "File upload is required.");
                         ErrorMessage = "File upload is required.";
                         LoadStateDistricts();
                         return Page();
                     }
                }

                _context.Registrations.Add(Registration);
                await _context.SaveChangesAsync();

                // Generate Unique Registration Number
                // Format: First 2 letters of Team Name (Upper) + 2600000 + Id
                string prefix = (Registration.TeamName.Length >= 2 
                    ? Registration.TeamName.Substring(0, 2) 
                    : Registration.TeamName.PadRight(2, 'X')).ToUpper();
                
                Registration.RegistrationNumber = $"{prefix}{2600000 + Registration.Id}";
                
                _context.Registrations.Update(Registration);
                await _context.SaveChangesAsync();

                // Clear form
                ModelState.Clear();
                Registration = new Registration();
                SuccessMessage = "Registration successful! We will contact you soon.";
                LoadStateDistricts();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                LoadStateDistricts();
                return Page();
            }
        }
    }
}
