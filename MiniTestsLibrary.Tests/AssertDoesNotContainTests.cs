
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertDoesNotContainTests
    {
        [Test]
        public void CollectionDoesNotContainElement_ShouldNotThrow()
        {
            int[] array = [1, 11, 37];
            int element = 0;

            Assert.DoesNotThrow(() => Assert.DoesNotContain(array, element));
        }

        [Test]
        public void CollectionDoesContainsElement_ShouldThrow()
        {
            int[] array = [1, 11, 37];
            int element = 1;

            Assert.Throws<AssertionException>(() => Assert.DoesNotContain(array, element));
        }

        [Test]
        public void EmptyCollection_ShouldNotThrow()
        {
            int[] array = [];
            int element = 0;

            Assert.DoesNotThrow(() => Assert.DoesNotContain(array, element));
        }
    }
}