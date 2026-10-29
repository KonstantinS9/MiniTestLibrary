
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertAreEqualTests
    {
        [Test]
        public void EqualIntegers_ShouldNotThrow()
        {
            int i = 5;
            int j = 5;

            Assert.DoesNotThrow(() => Assert.AreEqual(i, j));
        }

        [Test]
        public void DifferentIntegers_ShouldNotThrow()
        {
            int i = 4;
            int j = 5;

            Assert.Throws<AssertionException>(() => Assert.AreEqual(i, j));
        }

        [Test]
        public void EqualStrings_ShouldNotThrow()
        {
            string i = "text";
            string j = "text";

            Assert.DoesNotThrow(() => Assert.AreEqual(i, j));
        }

        [Test]
        public void DifferentStrings_ShouldThrow()
        {
            string i = "texts";
            string j = "text";

            Assert.Throws<AssertionException>(() => Assert.AreEqual(i, j));
        }

        [Test]
        public void BothValuesNull_ShouldNotThrow()
        {
            string i = null;
            string j = null;

            Assert.DoesNotThrow(() => Assert.AreEqual(i, j));
        }
    }
}