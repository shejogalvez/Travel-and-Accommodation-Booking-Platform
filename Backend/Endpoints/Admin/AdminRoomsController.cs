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
[Route("api/admin/rooms")]
[Authorize(Policy = "IsAdminUser")]
public class AdminRoomsController : ControllerBase
{
    private readonly IRepository<Room> _repository;

    public AdminRoomsController(IRepository<Room> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IResult> Get([FromQuery] AdminRoomQueryDto query)
    {
        var filters = new List<Expression<Func<Room, bool>>>();
        if (query.HotelId.HasValue)
            filters.Add(r => r.HotelId == query.HotelId.Value);
        if (query.CapacityAdults.HasValue)
            filters.Add(r => r.CapacityAdults == query.CapacityAdults.Value);
        if (query.CapacityChildren.HasValue)
            filters.Add(r => r.CapacityChildren == query.CapacityChildren.Value);
        if (query.PriceFrom.HasValue)
            filters.Add(r => r.Price >= query.PriceFrom.Value);
        if (query.PriceTo.HasValue)
            filters.Add(r => r.Price <= query.PriceTo.Value);
        if (query.DiscountPercentage.HasValue)
            filters.Add(r => r.DiscountPercentage == query.DiscountPercentage.Value);


        var items = await _repository.GetFilteredPaginatedAsync(
            query.PageSize, 
            query.LastId,
            filters: [.. filters]);

        return TypedResults.Ok(new
        {
            Items = items,
            NextLastId = items.Any() ? items.Last().Id : query.LastId
        });
    }

    [HttpGet("{id}")]
    public async Task<IResult> Get(int id)
    {
        var room = await _repository.GetAsync(
            filter: r => r.Id == id,
            includeProperties: nameof(Room.Hotel));
        if (room.Count == 0) return TypedResults.NotFound();
        return TypedResults.Ok(room.First());
    }

    [HttpPost]
    public async Task<IResult> Create([FromBody] AddRoomDto dto)
    {
        var room = AddDtoToRoom(dto);
        await _repository.AddAsync(room);
        await _repository.SaveAsync();
        return TypedResults.Created();
    }

    [HttpPut("{id}")]
    public async Task<IResult> Update(int id, [FromBody] UpdateRoomDto dto)
    {
        var room = UpdateDtoToRoom(dto);
        if (id != room.Id) return TypedResults.BadRequest();
        _repository.Update(room);
        await _repository.SaveAsync();
        return TypedResults.Ok(room);
    }

    [HttpDelete("{id}")]
    public async Task<IResult> Delete(int id)
    {
        var room = await _repository.GetByIdAsync(id);
        if (room == null) return TypedResults.NotFound();
        _repository.Delete(room);
        await _repository.SaveAsync();
        return TypedResults.Ok();
    }

    private static Room AddDtoToRoom(AddRoomDto dto)
    {
        return new Room
        {
            HotelId = dto.HotelId,
            Number = dto.Number,
            Description = dto.Description,
            CapacityAdults = dto.Adults,
            CapacityChildren = dto.Children,
            Price = dto.Price,
            DiscountPercentage = dto.DiscountPercentage,
        };
    }
    private static Room UpdateDtoToRoom(UpdateRoomDto dto)
    {
        var room = AddDtoToRoom(dto);
        room.Id = dto.RoomId;
        return room;
    }
}