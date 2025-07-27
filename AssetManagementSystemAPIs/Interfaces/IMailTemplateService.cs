using AssetManagementSystemAPIs.Entities;
using System.Collections.Generic;

namespace AssetManagementSystemAPIs.Interfaces
{
    public interface IMailTemplateService
    {
        IEnumerable<MailTemplate> GetAllTemplates();
        MailTemplate GetTemplateById(int id);
        bool AddTemplate(MailTemplate template);
        bool UpdateTemplate(MailTemplate template);
        bool DeleteTemplate(int id); 
    }
}

//Pragya