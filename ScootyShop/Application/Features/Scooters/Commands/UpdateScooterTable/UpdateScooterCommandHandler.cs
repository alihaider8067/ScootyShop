using MediatR;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Features.Scooters.Commands.UpdateScooterTable;
using ScootyShop.Application.Responses;

public class UpdateScooterCommandHandler
    : IRequestHandler<UpdateScooterCommand, BaseCommandResponse>
{
    private readonly IScooterTableRepository _scooterTableRepository;

    public UpdateScooterCommandHandler(
        IScooterTableRepository scooterTableRepository)
    {
        _scooterTableRepository = scooterTableRepository;
    }

    public async Task<BaseCommandResponse> Handle(
    UpdateScooterCommand request,
    CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.UpdateScooterDto;

        if (dto == null)
        {
            response.Success = false;
            response.Message = "Invalid request data.";
            return response;
        }

        
        var scooterToUpdate = await _scooterTableRepository
            .GetScooterTableByIdAsync(request.Id);

        if (scooterToUpdate == null)
        {
            response.Success = false;
            response.Message = "Scooter not found.";
            return response;
        }

        var name = dto.Name?.Trim() ?? string.Empty;

        var slug = string.IsNullOrWhiteSpace(dto.Slug)
            ? name
            : dto.Slug.Trim().ToLowerInvariant();

        if (name.Length == 0 || slug.Length == 0)
        {
            response.Success = false;
            response.Message = "Name and Slug must be provided.";
            return response;
        }

 

        scooterToUpdate.Name = name;
        scooterToUpdate.Slug = slug;

    
        if (!string.IsNullOrEmpty(dto.ImageUrl))
            scooterToUpdate.ImageUrl = dto.ImageUrl;

        var result = await _scooterTableRepository.UpdateScooterTableAsync(scooterToUpdate);

   

        response.Success = result;
        response.Message = result
            ? "Scooter updated successfully."
            : "Failed to update scooter.";
        return response;
    }
}