using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public sealed class NoInstallmentPlansFoundExceptionForThisProperty(int id) :NotFoundException($"No InstallmentPlansFoun For Property With Id : {id}")
    {
    }
}
