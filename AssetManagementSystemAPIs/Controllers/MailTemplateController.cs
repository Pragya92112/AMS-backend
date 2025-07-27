using Microsoft.AspNetCore.Mvc;
using AssetManagementSystemAPIs.Entities;
using AssetManagementSystemAPIs.Interfaces;
using AssetManagementSystemAPIs.Helpers;

namespace AssetManagementSystemAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailTemplateController : ControllerBase
    {
        private readonly IMailTemplateService _mailTemplateService;

        public MailTemplateController(IMailTemplateService mailTemplateService)
        {
            _mailTemplateService = mailTemplateService;
        }

        [HttpGet("GetAllMailTemplates")]
        [PermissionAuthorize("Mail Template", "View")]
        public IActionResult GetAllMailTemplates()
        {
            var templates = _mailTemplateService.GetAllTemplates();
            return Ok(new { success = true, data = templates });
        }

        [HttpGet("GetMailTemplateById/{id}")]
        [PermissionAuthorize("Mail Template", "View")]
        public IActionResult GetMailTemplateById(int id)
        {
            var template = _mailTemplateService.GetTemplateById(id);
            if (template == null)
                return NotFound(new { success = false, message = "Mail template not found" });

            return Ok(new { success = true, data = template });
        }

        [HttpPost("AddMailTemplate")]
        [PermissionAuthorize("Mail Template", "Add")]
        public IActionResult AddMailTemplate([FromBody] MailTemplate template)
        {
            if (string.IsNullOrWhiteSpace(template.Title))
                return BadRequest(new { success = false, message = "Title is required" });

            bool result = _mailTemplateService.AddTemplate(template);
            return result
                ? Ok(new { success = true, message = "Mail template added successfully" })
                : BadRequest(new { success = false, message = "Failed to add mail template" });
        }

        [HttpPut("UpdateMailTemplate")]
        [PermissionAuthorize("Mail Template", "Edit")]
        public IActionResult UpdateMailTemplate([FromBody] MailTemplate template)
        {
            if (template.ID <= 0)
                return BadRequest(new { success = false, message = "Invalid Mail Template ID" });

            bool result = _mailTemplateService.UpdateTemplate(template);
            return result
                ? Ok(new { success = true, message = "Mail template updated successfully" })
                : BadRequest(new { success = false, message = "Failed to update mail template" });
        }

        [HttpDelete("DeleteMailTemplate/{id}")]
        [PermissionAuthorize("Mail Template", "Delete")]
        public IActionResult DeleteMailTemplate(int id)
        {
            bool result = _mailTemplateService.DeleteTemplate(id);
            return result
                ? Ok(new { success = true, message = "Mail template deleted successfully" })
                : BadRequest(new { success = false, message = "Failed to delete mail template" });
        }
    }
}

//Pragya