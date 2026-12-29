namespace TextUtilsLib.Tests;

public class TextUtilsTests
{
    [Fact]
    public void ReverseString_ReversesText()
    {
        Assert.Equal("olleh", TextUtils.ReverseString("hello"));
    }

    [Fact]
    public void ReverseString_EmptyString_ReturnsEmptyString()
    {
        Assert.Equal("", TextUtils.ReverseString(""));
    }

    [Fact]
    public void ReverseString_KeepsCombiningCharactersTogether()
    {
        Assert.Equal("🙂A\u030A", TextUtils.ReverseString("A\u030A🙂"));
    }

    [Fact]
    public void ReverseString_Null_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => TextUtils.ReverseString(null!));
    }
}
