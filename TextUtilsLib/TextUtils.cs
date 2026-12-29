using System.Globalization;
using System.Text;

namespace TextUtilsLib;
public static class TextUtils
{
    // 請於此處輸入下方繁體中文註解
    // 反轉字串的靜態方法 ReverseString，接收 string 參數並回傳反轉後的字串
    public static string ReverseString(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var textElementIndexes = StringInfo.ParseCombiningCharacters(input);
        var reversed = new StringBuilder(input.Length);
        for (var i = textElementIndexes.Length - 1; i >= 0; i--)
        {
            var start = textElementIndexes[i];
            var end = i == textElementIndexes.Length - 1
                ? input.Length
                : textElementIndexes[i + 1];
            reversed.Append(input, start, end - start);
        }

        return reversed.ToString();
    }

    /// <summary>
    /// 判斷指定字串是否為迴文，忽略英文字母大小寫及非英數字元。
    /// </summary>
    /// <param name="text">要檢查的字串。</param>
    /// <returns>若忽略大小寫及非英數字元後，字串正讀與反讀相同則為 <see langword="true"/>；否則為 <see langword="false"/>。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> 為 <see langword="null"/>。</exception>
    public static bool IsPalindrome(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        // 移除非英數字元並轉換為小寫
        var cleanedInput = new string(text.Where(char.IsLetterOrDigit).ToArray()).ToLower();

        // 反轉字串並比較
        var reversedInput = ReverseString(cleanedInput);
        return cleanedInput == reversedInput;
    }

    /// <summary>
    /// 計算指定字串中英文字母母音（a、e、i、o、u）的出現次數，不區分大小寫。
    /// </summary>
    /// <param name="text">要計算母音的字串。</param>
    /// <returns>字串中英文字母母音的出現次數。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> 為 <see langword="null"/>。</exception>
    public static int CountVowels(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var count = 0;
        foreach (var character in text)
        {
            if (character is 'a' or 'A'
                or 'e' or 'E'
                or 'i' or 'I'
                or 'o' or 'O'
                or 'u' or 'U')
            {
                count++;
            }
        }

        return count;
    }

// 計算句子中各單字出現次數的靜態方法 WordFrequency，忽略大小寫與標點符號，並回傳依出現次數由高到低排序的 Dictionary<string, int>
    public static Dictionary<string, int> WordFrequency(string input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
        }

        // 移除標點符號並轉換為小寫
        var cleanedInput = new string(input.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)).ToArray()).ToLower();

        // 分割單字
        var words = cleanedInput.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        // 計算單字出現次數
        var frequencyDict = new Dictionary<string, int>();
        foreach (var word in words)
        {
            if (frequencyDict.ContainsKey(word))
            {
                frequencyDict[word]++;
            }
            else
            {
                frequencyDict[word] = 1;
            }
        }

        // 依出現次數由高到低排序
        return frequencyDict.OrderByDescending(kvp => kvp.Value).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
    }



}
