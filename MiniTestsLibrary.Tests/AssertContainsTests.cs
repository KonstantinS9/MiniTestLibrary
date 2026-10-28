
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertContainsTests
    {
        [Test]
        public void CollectionContainsElement_ShouldNotThrow()
        {
            int[] array = [1, 11, 37];
            int elementToSearch = 11;

            Assert.DoesNotThrow(() => Assert.Contains(array, elementToSearch));
        }

        [Test]
        public void ColelctionDoesNotContainsElement_ShouldThrow()
        {
            int[] array = [1, 11, 37];
            int elementToSearch = 10;

            Assert.Throws<AssertionException>(() => Assert.Contains(array, elementToSearch));
        }

        [Test]
        public void EmptyCollection_ShouldThrow()
        {
            int[] array = [];
            int elementToSearch = 0;

            Assert.Throws<AssertionException>(() => Assert.Contains(array, elementToSearch));
        }
    }
}