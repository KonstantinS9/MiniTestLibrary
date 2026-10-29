
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertNullTests
    {
        [Test]
        public void IsNullWithNull_ShouldNotThrow()
        {
            string nullString = null!;
            Assert.DoesNotThrow(() => Assert.IsNull(nullString)); 
        }

        [Test]
        public void IsNullWithNotNull_ShouldThrow()
        {
            string notNullString = "Test";
            Assert.Throws<AssertionException>(() => Assert.IsNull(notNullString));
        }

        [Test]
        public void IsNotNullWithNotNull_ShouldNotThrow()
        {
            string notNullString = "Test";
            Assert.DoesNotThrow(() => Assert.IsNotNull(notNullString));
        }

        [Test]
        public void IsNotNullWithNull_ShouldThrow()
        {
            string nullString = null!;
            Assert.Throws<AssertionException>(() => Assert.IsNotNull(nullString));
        }
    }
}