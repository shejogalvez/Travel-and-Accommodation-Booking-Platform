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
[Route("api/admin/hotels")]
[Authorize(Policy = "IsAdminUser")]
public class AdminHotelsController : ControllerBase
{
    private readonly IRepository<Hotel> _repository;

    public AdminHotelsController(IRepository<Hotel> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IResult> Get([FromQuery] AdminHotelQueryDto query)
    {
        var filters = new List<Expression<Func<Hotel, bool>>>();
        if (!string.IsNullOrEmpty(query.Name))
            filters.Add(h => h.Name.Contains(query.Name));
        if (query.CityId.HasValue)
            filters.Add(h => h.City.Id == query.CityId.Value);
        if (query.StarRating.HasValue)
            filters.Add(h => h.StarRating == query.StarRating.Value);
        if (!string.IsNullOrEmpty(query.ThumbnailImage))
            filters.Add(h => h.ThumbnailImage != null && h.ThumbnailImage.Contains(query.ThumbnailImage));
        if (!string.IsNullOrEmpty(query.Description))
            filters.Add(h => h.Description != null && h.Description.Contains(query.Description));
        if (!string.IsNullOrEmpty(query.Owner))
            filters.Add(h => h.Owner != null && h.Owner.Contains(query.Owner));


        var items = await _repository.GetFilteredPaginatedAsync(
            query.PageSize, 
            query.LastId,
            filters: [.. filters],
            includeProperties: nameof(Hotel.City));
        
        foreach (var hotel in items)
        {
            // for some reason, Handler.IgnoreCycles didn't work
            hotel.City.Hotels = null!;
        }
        
        return TypedResults.Ok(new
        {
            Items = items,
            NextLastId = items.Any() ? items.Last().Id : query.LastId
        });
    }

    [HttpGet("{id}")]
    public async Task<IResult> Get(int id)
    {
        var hotel = await _repository.GetAsync(
            filter: r => r.Id == id,
            includeProperties: nameof(Hotel.City));
        if (hotel.Count == 0) return TypedResults.NotFound();
        return TypedResults.Ok(hotel.First());
    }

    [HttpPost]
    public async Task<IResult> Create([FromBody] AddHotelDto dto)
    {
        var hotel = AddDtoToHotel(dto);
        await _repository.AddAsync(hotel);
        await _repository.SaveAsync();
        return TypedResults.Created();
    }

    [HttpPut("{id}")]
    public async Task<IResult> Update(int id, [FromBody] UpdateHotelDto dto)
    {
        if (id != dto.HotelId) return TypedResults.BadRequest();
        var hotel = UpdateDtoToHotel(dto);
        _repository.Update(hotel);
        await _repository.SaveAsync();
        return TypedResults.Ok(hotel);
    }

    [HttpDelete("{id}")]
    public async Task<IResult> Delete(int id)
    {
        var hotel = await _repository.GetByIdAsync(id);
        if (hotel == null) return TypedResults.NotFound();
        _repository.Delete(hotel);
        await _repository.SaveAsync();
        return TypedResults.Ok();
    }

    

    private static Hotel AddDtoToHotel(AddHotelDto dto)
    {
        return new Hotel
        {
            Name = dto.Name,
            CityId = dto.CityId,
            Owner = dto.Owner,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
        };
    }
    private static Hotel UpdateDtoToHotel(UpdateHotelDto dto)
    {
        return new Hotel
        {
            Id = dto.HotelId,
            Name = dto.Name,
            CityId = dto.CityId,
            Owner = dto.Owner,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
        };
    }
}