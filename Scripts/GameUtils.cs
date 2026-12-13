using System;

public static class GameUtils
{
    // Copied from https://stackoverflow.com/questions/1555397/formatting-large-numbers-with-net
    public static string TruncateNumber(long num)
    {
        int mag = (int)(Math.Floor(Math.Log10(num))/3);
        double divisor = Math.Pow(10, mag*3);

        double shortNumber = num / divisor;

        string suffix;
        switch(mag)
        {
        case 0:
            suffix = string.Empty;
        break;
        case 1:
            suffix = "K";
        break;
        case 2:
            suffix = "M";
        break;
        case 3:
            suffix = "B";
        break;
        default:
            suffix = string.Empty;
        break;
        }
        string result;
        if (shortNumber - (int)shortNumber == 0 && num != 0)
            result = shortNumber.ToString("N0") + suffix;
        else if (num != 0)
            result = shortNumber.ToString("N1") + suffix;
        else
            result = "0";
        return result;
    }
}
