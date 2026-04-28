using FluentValidation;
using Backend.Dto;

namespace Backend.Validations
{
    internal class AddCartItemValidation : AbstractValidator<AddRoomToCartDTO>
    {
        public AddCartItemValidation()
        {
            RuleFor(x => x.RoomId)
                .NotEmpty().WithMessage("RoomId is required");
        }
    }
    internal class AddCartValidation : AbstractValidator<CreateCartDTO>
    {
        public AddCartValidation()
        {
            RuleFor(x => x.CheckInDate)
                .NotEmpty().WithMessage("CheckInDate is required")
                .GreaterThanOrEqualTo(DateTime.UtcNow).WithMessage("CheckInDate must be in the future");
            RuleFor(x => x.CheckOutDate)
                .NotEmpty().WithMessage("CheckOutDate is required")
                .Must((dto, val) => dto.CheckInDate < val).WithMessage("CheckOutDate must be greater than CheckInDate");
        }
    }
    internal class RemoveCartItemValidation : AbstractValidator<RemoveCartItemDTO>
    {
        public RemoveCartItemValidation()
        {
            RuleFor(x => x.CartItemId)
                .NotEmpty().WithMessage("CartItemId is required");
        }
    }
}