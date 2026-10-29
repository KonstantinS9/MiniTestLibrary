
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertFailTests
    {
        [Test]
        public void FailWithMessage_ShouldThrow()
        {
            Assert.Throws<AssertionException>(
                () => Assert.Fail("Something went wrong"));
        }

        [Test]
        public void FailWithMessage_ShouldPreserveMessage()
        {
            AssertionException exception = Assert.Throws<AssertionException>(
                () => Assert.Fail("Something went wrong"));

            Assert.AreEqual("Something went wrong", exception.Message);
        }

        [Test]
        public void FailWithoutMessage_ShouldThrow()
        {
            Assert.Throws<AssertionException>(
                () => Assert.Fail());
        }
    }
}
