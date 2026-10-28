
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertEmptyTests
    {
        [Test]
        public void EmptyCollection_ShouldNotThrow()
        {
            int[] array = [];

            Assert.DoesNotThrow(() => Assert.Empty(array));
        }
        [Test]
        public void NotEmptyCollection_ShouldThrow()
        {
            int[] array = [1];

            Assert.Throws<AssertionException>(() => Assert.Empty(array));
        }

        [Test]
        public void NullCollection_ShouldThrow()
        {
            int[] array = null!;

            Assert.Throws<AssertionException>(() => Assert.Empty(array));
        }
    }
}