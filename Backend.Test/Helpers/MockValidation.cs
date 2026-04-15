using FluentValidation;
using FluentValidation.Results;
using Moq;

namespace Backend.Test.Helpers
{
    public static class MockValidation
    {
        private static ValidationResult _resultSuccess = new();
        private static ValidationResult _resultFail = new([new ValidationFailure("testprop", "test message")]);
        public static IValidator<T> GetPassingValidator<T>()
        {
            Mock<IValidator<T>> mock = new ();
            mock.Setup(x => x.Validate(It.IsAny<T>())).Returns(_resultSuccess);
            return mock.Object;
        }
        public static IValidator<T> GetFailingValidator<T>()
        {
            Mock<IValidator<T>> mock = new ();
            mock.Setup(x => x.Validate(It.IsAny<T>())).Returns(_resultFail);
            return mock.Object;
        }
    }
}