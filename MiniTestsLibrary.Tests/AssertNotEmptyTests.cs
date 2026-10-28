
using MiniTestLibrary.Attributes;
using MiniTestLibrary;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertNotEmptyTests
    {
        [Test]
        public void NotEmptyCollection_ShouldNotThrow()
        {
            int[] array = [1, 11, 37];

            Assert.DoesNotThrow(() => Assert.NotEmpty(array));
        }
        [Test]
        public void EmptyCollection_ShouldThrow()
        {
            int[] array = [];

            Assert.Throws<AssertionException>(() => Assert.NotEmpty(array));
        }

        [Test]
        public void NullCollection_ShouldThrow()
        {
            int[] array = null!;

            Assert.Throws<AssertionException>(() => Assert.NotEmpty(array));
        }
    }
}