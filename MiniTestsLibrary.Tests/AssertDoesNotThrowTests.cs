
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertDoesNotThrowTests
    {
        [Test]
        public void DoesNotThrow_ShouldNotThrow()
        {
            Action action = () => { };

            Assert.DoesNotThrow(() => Assert.DoesNotThrow(action));
        }

        [Test]
        public void ThrowsException_ShouldThrow()
        {
            Action action = () => { throw new InvalidOperationException(); };

            Assert.Throws<AssertionException>(() => Assert.DoesNotThrow(action));
        }

        [Test]
        public void NullException_ShouldThrow()
        {
            Action action = null;

            Assert.Throws<ArgumentNullException>(() => Assert.DoesNotThrow(action));
        }
    }
}