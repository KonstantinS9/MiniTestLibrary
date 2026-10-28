
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertSingleTests
    {
        [Test]
        public void CollectionContainsOneElement_ShouldNotThrow()
        {
            int[] array = [11];

            Assert.DoesNotThrow(() => Assert.Single(array));
        }

        [Test]
        public void EmptyCollection_ShouldThrow()
        {
            int[] array = [];

            Assert.Throws<AssertionException>(() => Assert.Single(array));
        }

        [Test]
        public void CollectionContainsMoreThanOneElement_ShouldThrow()
        {
            int[] array = [1, 2];

            Assert.Throws<AssertionException>(() => Assert.Single(array));
        }

        [Test]
        public void NullCollection_ShouldThrow()
        {
            int[] array = null!;

            Assert.Throws<AssertionException>(() => Assert.Single(array));
        }
    }
}