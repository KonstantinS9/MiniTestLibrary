
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertThrowsTests
    {
        [Test]
        public void ExpectedException_ShouldNotThrow()
        {
            Action action = () => throw new InvalidOperationException();

            Assert.DoesNotThrow(
                () => Assert.Throws<InvalidOperationException>(action));
        }

        [Test]
        public void NoException_ShouldThrow()
        {
            Action action = () => { };

            Assert.Throws<AssertionException>(
                () => Assert.Throws<InvalidOperationException>(action));
        }

        [Test]
        public void DifferentException_ShouldThrow()
        {
            Action action = () => throw new ArgumentException();

            Assert.Throws<AssertionException>(
                () => Assert.Throws<InvalidOperationException>(action));
        }

        [Test]
        public void DerivedException_ShouldNotThrow()
        {
            Action action = () => throw new InvalidOperationException();

            Assert.DoesNotThrow(
                () => Assert.Throws<Exception>(action));
        }
    }
}
