
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertThrowsExactlyTests
    {
        [Test]
        public void ExactException_ShouldNotThrow()
        {
            Action action = () => { throw new InvalidOperationException(); };

            Assert.DoesNotThrow(() => Assert.ThrowsExactly<InvalidOperationException>(action));
        }

        [Test]
        public void NoException_ShouldThrow()
        {
            Action action = () => { };

            Assert.Throws<AssertionException>(() => Assert.ThrowsExactly<InvalidOperationException>(action));
        }

        [Test]
        public void DifferentException_ShouldThrow()
        {
            Action action = () => { throw new InvalidOperationException(); };

            Assert.Throws<AssertionException>(() => Assert.ThrowsExactly<ArgumentException>(action));
        }

        [Test]
        public void DeliveredException_ShouldThrow()
        {
            Action action = () => { throw new Exception(); };

            Assert.Throws<AssertionException>(() => Assert.ThrowsExactly<InvalidOperationException>(action));
        }
    }
}