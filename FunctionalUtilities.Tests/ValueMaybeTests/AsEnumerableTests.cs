using System.Linq;
using Xunit;

namespace FunctionalUtilities.Tests.ValueMaybeTests
{
    public class AsEnumerableTests
    {
        [Fact]
        public void AsEnumerable_should_return_empty_enumerable_for_none()
        {
            var subject = ValueMaybe.None<object>();

            var result = subject.AsEnumerable();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void AsEnumerable_should_return_enumerable_with_single_item_for_some()
        {
            var item = new object();
            var subject = ValueMaybe.Some(item);

            var result = subject.AsEnumerable();

            Assert.NotNull(result);
            var resultItem = Assert.Single(result);
            Assert.Same(item, resultItem);
        }
    }
}