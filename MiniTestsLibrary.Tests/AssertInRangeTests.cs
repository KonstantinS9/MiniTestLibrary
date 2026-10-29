
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertInRangeTests
    {
        [Test]
        public void ValueInTheMiddleOfTheRange_ShouldNotThrow()
        {
            int min = 1;
            int max = 10;
            int actual = 5;

            Assert.DoesNotThrow(() => Assert.InRange(actual, min, max));
        }

        [Test]
        public void ValueInTheBottomOfTheRange_ShouldNotThrow()
        {
            int min = 1;
            int max = 10;
            int actual = 1;

            Assert.DoesNotThrow(() => Assert.InRange(actual, min, max));
        }

        [Test]
        public void ValueInTheTopOfTheRange_ShouldNotThrow()
        {
            int min = 1;
            int max = 10;
            int actual = 10;

            Assert.DoesNotThrow(() => Assert.InRange(actual, min, max));
        }

        [Test]
        public void ValueOutsideOfTheRange_ShouldNotThrow()
        {
            int min = 1;
            int max = 10;
            int actual = 11;

            Assert.Throws<AssertionException>(() => Assert.InRange(actual, min, max));
        }

        [Test]
        public void InvalidParameters_ShouldNotThrow()
        {
            int min = 10;
            int max = 1;
            int actual = 11;

            Assert.Throws<ArgumentException>(() => Assert.InRange(actual, min, max));
        }
    }
}