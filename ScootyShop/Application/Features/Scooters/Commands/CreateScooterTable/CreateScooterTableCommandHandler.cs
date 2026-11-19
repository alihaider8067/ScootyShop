using MediatR;
using ScootyShop.Application.Contracts.Persistence;
using ScootyShop.Application.Responses;
using ScootyShop.Domain.Entities;
using System.Text.RegularExpressions;

namespace ScootyShop.Application.Features.Scooters.Commands.CreateScooterTable;

public class CreateScooterTableCommandHandler : IRequestHandler<CreateScooterTableCommand, BaseCommandResponse>
{
    private readonly IScooterTableRepository _scooterTableRepository;

    public CreateScooterTableCommandHandler(IScooterTableRepository scooterTableRepository)
    {
        _scooterTableRepository = scooterTableRepository;
    }

    public async Task<BaseCommandResponse> Handle(CreateScooterTableCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var dto = request.ScooterDto;

        if (dto is null)
        {
            response.Success = false;
            response.Message = "Cannot Find Any Scooter";
            return response;
        }

        var name = dto.Name?.Trim() ?? string.Empty;

       
        var slug = string.IsNullOrWhiteSpace(dto.Slug)
            ? Slugify(name)
            : dto.Slug.Trim().ToLowerInvariant();

        if (name.Length == 0 || slug.Length == 0)
        {
            response.Success = false;
            response.Message = "Name and Slug must be provided.";
            return response;
        }

        if (await _scooterTableRepository.SlugExistsAsync(slug, cancellationToken))
        {
            response.Success = false;
            response.Message = "A scooter with this slug already exists.";
            return response;
        }

        var scooter = new ScooterTable
        {
            Id = Guid.NewGuid(),
            Name = name,
            Slug = slug,
            ImageUrl = dto.ImageUrl
        };

        await _scooterTableRepository.AddScooterTableAsync(scooter, cancellationToken);
        await _scooterTableRepository.SaveChangesAsync();

        response.Success = true;
        response.Id = scooter.Id;
        response.Message = "Scooter create Successful.";
        return response;
    }
    private static string Slugify(string text)
    {
        var s = text.Trim().ToLowerInvariant();
        s = Regex.Replace(s, @"[^a-z0-9\s-]", "");
        s = Regex.Replace(s, @"[\s-]+", "-").Trim('-');
        return s;
    }
}