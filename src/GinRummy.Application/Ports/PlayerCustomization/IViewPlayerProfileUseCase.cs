using GinRummy.Application.UseCases.PlayerCustomization;

namespace GinRummy.Application.Ports.PlayerCustomization
{
    public interface IViewPlayerProfileUseCase
    {
        ViewedPlayerProfile GetPlayerProfile(string accessToken, int publicTag);
    }
}
