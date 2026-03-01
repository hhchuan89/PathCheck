using Xunit;
using PathCheck.Lib;

namespace PathCheck.Tests
{
    public class PathUtilTests
    {
        [Fact]
        public void GivenExamples()
        {
            Assert.True(PathUtil.IsSameOrSubdirectory("/a", "/a/b"));
            Assert.False(PathUtil.IsSameOrSubdirectory("/a", "/b"));
            Assert.False(PathUtil.IsSameOrSubdirectory("/ab", "/cd"));
            Assert.True(PathUtil.IsSameOrSubdirectory("/", "/very/very/deep/path/"));
        }

        [Theory]
        [InlineData("/a", "/a", true)]
        [InlineData("/a/", "/a", true)]
        [InlineData("/a", "/a/", true)]
        [InlineData("/a", "/a/b/c", true)]
        [InlineData("/a", "/ab", false)]
        [InlineData("/a/b", "/a/c", false)]
        [InlineData("/a", "/", false)]
        [InlineData("/", "/", true)]
        [InlineData("/", "/x", true)]
        public void PathBoundaryAndRootCases(string s1, string s2, bool expected)
        {
            Assert.Equal(expected, PathUtil.IsSameOrSubdirectory(s1, s2));
        }

        [Theory]
        [InlineData("/app", "/apple", false)]
        [InlineData("/a/b", "/a/b", true)]
        [InlineData("/a/b/", "/a/b", true)]
        [InlineData("/a", "/A/b", false)]
        [InlineData("/app", "/Apple", false)]
        [InlineData("/a", "/a//b", true)]
        public void RequestedCornerCases(string s1, string s2, bool expected)
        {
            Assert.Equal(expected, PathUtil.IsSameOrSubdirectory(s1, s2));
        }

        [Fact]
        public void NullOrEmptyInput_ReturnsFalseWithoutThrowing()
        {
            bool nullCaseResult = true;
            var nullCaseException = Record.Exception(() =>
                nullCaseResult = PathUtil.IsSameOrSubdirectory(null!, "/a"));
            Assert.Null(nullCaseException);
            Assert.False(nullCaseResult);

            bool emptyCaseResult = true;
            var emptyCaseException = Record.Exception(() =>
                emptyCaseResult = PathUtil.IsSameOrSubdirectory("", ""));
            Assert.Null(emptyCaseException);
            Assert.False(emptyCaseResult);
        }
    }
}
