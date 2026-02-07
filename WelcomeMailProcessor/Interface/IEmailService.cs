using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WelcomeMailProcessor.DTO;

namespace WelcomeMailProcessor.Interface
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(EmailPayload emailPayload);
    }
}
