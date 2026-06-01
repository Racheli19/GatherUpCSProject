using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.core.DO
{
    

    [Flags]
    public enum MailingPreferences
    {
        None = 0,
        ChangesEventDetails = 1,      
        ManagerMessages = 2,        
        newSurveys = 4
    }
}
