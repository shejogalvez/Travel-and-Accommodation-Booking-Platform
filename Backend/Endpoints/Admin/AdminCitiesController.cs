using System.Linq.Expressions;
using Backend.Db.Models;
using Backend.Db.Repository;
using Backend.Dto;
using Backend.Dto.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Endpoints.Admin;

[ApiController]
[Route("api/admin/cities")]
[Authorize(Policy = "IsAdminUser")]
public class AdminCitiesController : ControllerBase
{
    private readonly IRepository<City> _repository;

    public AdminCitiesController(IRepository<City> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IResult> Get([FromQuery] AdminCityQueryDto query)
    {
        var filters = new List<Expression<Func<City, bool>>>();
        if (!string.IsNullOrEmpty(query.Name))
            filters.Add(c => c.Name.Contains(query.Name));
        if (!string.IsNullOrEmpty(query.Country))
            filters.Add(c => c.Country.Contains(query.Country));
        if (!string.IsNullOrEmpty(query.PostOffice))
            filters.Add(c => c.PostOffice != null && c.PostOffice.Contains(query.PostOffice));

        var items = await _repository.GetFilteredPaginatedAsync(query.PageSize, query.LastId, filters: [.. filters]);

        return TypedResults.Ok(new
        {
            Items = items,
            NextLastId = items.Any() ? items.Last().Id : query.LastId
        });
    }

    [HttpGet("{id}")]
    public async Task<IResult> Get(int id)
    {
        var city = await _repository.GetByIdAsync(id);
        if (city == null) return TypedResults.NotFound();
        return TypedResults.Ok(city);
    }

    [HttpPost]
    public async Task<IResult> Create([FromBody] AddCityDto dto)
    {
        var city = AddDtoToCity(dto);
        await _repository.AddAsync(city);
        await _repository.SaveAsync();
        return TypedResults.Created();
    }

    [HttpPut("{id}")]
    public async Task<IResult> Update(int id, [FromBody] UpdateCityDto dto)
    {
        var city = UpdateDtoToCity(dto);
        if (id != city.Id) return TypedResults.BadRequest();
        _repository.Update(city);
        await _repository.SaveAsync();
        return TypedResults.Ok(city);
    }

    [HttpDelete("{id}")]
    public async Task<IResult> Delete(int id)
    {
        var city = await _repository.GetByIdAsync(id);
        if (city == null) return TypedResults.NotFound();
        _repository.Delete(city);
        await _repository.SaveAsync();
        return TypedResults.Ok();
    }

    private static City AddDtoToCity(AddCityDto dto)
    {
        return new City
        {
            Name = dto.Name,
            Country = dto.Country,
            PostOffice = dto.PostOffice,
        };
    }
    private static City UpdateDtoToCity(UpdateCityDto dto)
    {
        return new City
        {
            Id = dto.CityId,
            Name = dto.Name,
            Country = dto.Country,
            PostOffice = dto.PostOffice,
        };
    }
}