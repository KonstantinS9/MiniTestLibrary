
using MiniTestLibrary;
using MiniTestLibrary.Attributes;
using MiniTestLibrary_GCommon.Exceptions;

namespace MiniTestsLibrary.Tests
{
    public class AssertCollectionTests
    {
        [Test]
        public void Collection_AllAssertsPass_DoesNotthrow()
        {
            int[] array = [1, 10, 37];

            Action<int>[] assertions =
            {
            x => Assert.IsTrue(x > 0),
            x => Assert.IsFalse(x < 0),
            x => Assert.IsTrue(x > 36)
        };

            Assert.DoesNotThrow(() => Assert.Collection(array, assertions));
        }

        [Test]
        public void Collection_OneOrMoreAssertsFail_Throw()
        {
            string[] array = ["udfis", "paco", "aco"];

            Action<string>[] assertions =
            {
            x => Assert.IsTrue(x.Length > 2),
            x => Assert.IsNotNull(x),
            x => Assert.IsNull(x)
        };

            Assert.Throws<AssertionException>(() => Assert.Collection(array, assertions));
        }

        [Test]
        public void Collection_NotEqualCountElementsToAssertions_ShouldThrow()
        {
            int[] array = [1, 11, 37];

            Action<int>[] assertions =
            {
            x => Assert.IsTrue(x > 0),
            x => Assert.IsTrue(x > 9)
        };

            Assert.Throws<AssertionException>(() => Assert.Collection(array, assertions));
        }

        [Test]
        public void Collection_EmptyCollections_DoesNotThrow()
        {
            int[] array = new int[0];
            Action<int>[] assertions = new Action<int>[0];

            Assert.DoesNotThrow(() => Assert.Collection(array, assertions));
        }
    }
}
