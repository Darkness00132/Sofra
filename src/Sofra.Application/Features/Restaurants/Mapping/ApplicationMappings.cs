using Mapster;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Restaurants.Mapping;

public class ApplicationMappings : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config
            .NewConfig<RestaurantApplication, ApplicationResponse>()
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(
                d => d.ApplicantEmail,
                s => s.Applicant != null ? s.Applicant.Email : string.Empty);
    }
}


