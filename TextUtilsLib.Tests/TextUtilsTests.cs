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

    [Fact]
    public void CountVowels_Null_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => TextUtils.CountVowels(null!));
    }

    [Fact]
    public void CountVowels_EmptyString_ReturnsZero()
    {
        Assert.Equal(0, TextUtils.CountVowels(""));
    }

    [Fact]
    public void CountVowels_NoVowels_ReturnsZero()
    {
        Assert.Equal(0, TextUtils.CountVowels("rhythm"));
    }

    [Fact]
    public void CountVowels_UppercaseVowels_CountsAllVowels()
    {
        Assert.Equal(5, TextUtils.CountVowels("AEIOU"));
    }

    [Fact]
    public void CountVowels_IgnoresNonVowelsAndCountsRepeatedVowels()
    {
        Assert.Equal(6, TextUtils.CountVowels("Aeiou! 123 café"));
    }
}
