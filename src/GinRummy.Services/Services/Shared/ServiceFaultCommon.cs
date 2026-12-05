using System.ServiceModel;

using GinRummy.Contracts.Faults.Shared;

namespace GinRummy.Services.Services.Shared
{
    public static class ServiceFaultCommon
    {
        public static FaultException<ServiceFault> CreateServiceFault(ServiceFaultCode code)
        {
            return new FaultException<ServiceFault>(new ServiceFault { Code = code });
        }
    }
}
