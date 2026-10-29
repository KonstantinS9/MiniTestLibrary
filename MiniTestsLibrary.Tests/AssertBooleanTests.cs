
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertBooleanTests
    {
        [Test]
        public void IsTrueWithTrueCondition_ShouldNotThrow()
        {
            bool condition = 2 == 2;

            Assert.DoesNotThrow(() => Assert.IsTrue(condition));
        }

        [Test]
        public void IsTrueWithFalseCondition_ShouldThrow()
        {
            bool condition = 2 == 3;

            Assert.Throws<AssertionException>(() => Assert.IsTrue(condition));
        }

        [Test]
        public void IsFalseWithFalseCondition_ShouldNotThrow()
        {
            bool condition = 2 == 3;

            Assert.DoesNotThrow(() => Assert.IsFalse(condition));
        }

        [Test]
        public void IsFalseWithTrueCondition_ShouldThrow()
        {
            bool condition = 2 == 2;

            Assert.Throws<AssertionException>(() => Assert.IsFalse(condition));
        }
    }
}