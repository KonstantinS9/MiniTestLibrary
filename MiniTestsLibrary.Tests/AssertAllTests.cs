
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertAllTests
    {
        [Test]
        public void AllElementsPassTheAssertion_ShouldNotThrow()
        {
            int[] array = [2, 4, 6];
            Action<int> assertion = (int num) => { Assert.IsTrue(num > 0); };


            Assert.DoesNotThrow(() => Assert.All(array, assertion));
        }

        [Test]
        public void NotAllElementsPassTheAssertion_ShouldNotThrow()
        {
            int[] array = [2, -4, 6];
            Action<int> assertion = (int num) => { Assert.IsTrue(num > 0); };

            Assert.Throws<AssertionException>(() => Assert.All(array, assertion));
        }

        [Test]
        public void EmptyCollection_ShouldNotThrow()
        {
            int[] array = [];
            Action<int> assertion = (int num) => { Assert.IsTrue(num > 0); };

            Assert.DoesNotThrow(() => Assert.All(array, assertion));
        }

        [Test]
        public void NullCollection_ShouldThrow()
        {
            int[] array = null!;
            Action<int> assertion = (int num) => { Assert.IsTrue(num > 0); };

            Assert.Throws<AssertionException>(() => Assert.All(array, assertion));
        }
    }
}