namespace Modernized.Shared;

public sealed class Cvtra01y
{
    private const int RecordLength = 50;
    private const int TranCatKeyLength = 17;
    private const int TrancatAcctIdLength = 11;
    private const int TrancatTypeCdLength = 2;
    private const int TrancatCdLength = 4;
    private const int TranCatBalLength = 11;
    private const int TranCatBalScale = 2;
    private const int FillerLength = 22;

    public Cvtra01y()
    {
        TrancatAcctId = 0L;
        TrancatTypeCd = new string(' ', TrancatTypeCdLength);
        TrancatCd = 0;
        TranCatBal = 0m;
    }

    public string TranCatKey
    {
        get => FormatUnsignedNumber(TrancatAcctId, TrancatAcctIdLength)
             + FormatAlpha(TrancatTypeCd, TrancatTypeCdLength)
             + FormatUnsignedNumber(TrancatCd, TrancatCdLength);
        set
        {
            var image = Normalize(value, TranCatKeyLength);
            TrancatAcctId = ParseLong(image.Substring(0, TrancatAcctIdLength));
            TrancatTypeCd = image.Substring(TrancatAcctIdLength, TrancatTypeCdLength);
            TrancatCd = ParseInt(image.Substring(TrancatAcctIdLength + TrancatTypeCdLength, TrancatCdLength));
        }
    }

    public long TrancatAcctId { get; set; }

    public string TrancatTypeCd { get; set; }

    public int TrancatCd { get; set; }

    public decimal TranCatBal { get; set; }

    public string ToImage()
    {
        return TranCatKey
             + FormatSignedDisplayDecimal(TranCatBal, TranCatBalLength, TranCatBalScale)
             + new string(' ', FillerLength);
    }

    public static Cvtra01y FromImage(string image)
    {
        var normalized = Normalize(image, RecordLength);

        return new Cvtra01y
        {
            TranCatKey = normalized.Substring(0, TranCatKeyLength),
            TranCatBal = ParseSignedDisplayDecimal(
                normalized.Substring(TranCatKeyLength, TranCatBalLength),
                TranCatBalScale)
        };
    }

    private static string Normalize(string? value, int length)
    {
        value ??= string.Empty;

        return value.Length == length
            ? value
            : value.Length > length
                ? value.Substring(0, length)
                : value.PadRight(length, ' ');
    }

    private static string FormatAlpha(string? value, int length)
    {
        return Normalize(value, length);
    }

    private static string FormatUnsignedNumber(long value, int length)
    {
        if (value < 0)
        {
            throw new OverflowException("Unsigned COBOL numeric field cannot contain a negative value.");
        }

        var text = value.ToString();
        if (text.Length > length)
        {
            throw new OverflowException("Numeric value exceeds COBOL field length.");
        }

        return text.PadLeft(length, '0');
    }

    private static long ParseLong(string image)
    {
        var digits = image.Trim();
        return digits.Length == 0 ? 0L : long.Parse(digits);
    }

    private static int ParseInt(string image)
    {
        var digits = image.Trim();
        return digits.Length == 0 ? 0 : int.Parse(digits);
    }

    private static string FormatSignedDisplayDecimal(decimal value, int length, int scale)
    {
        var isNegative = value < 0m;
        var factor = Pow10(scale);
        var scaled = decimal.ToInt64(Math.Round(Math.Abs(value) * factor, 0, MidpointRounding.AwayFromZero));
        var digits = scaled.ToString().PadLeft(length, '0');

        if (digits.Length > length)
        {
            throw new OverflowException("Decimal value exceeds COBOL signed display field length.");
        }

        var lastDigit = digits[^1];
        var overpunched = EncodeOverpunch(lastDigit, isNegative);

        return digits[..^1] + overpunched;
    }

    private static decimal ParseSignedDisplayDecimal(string image, int scale)
    {
        image = Normalize(image, TranCatBalLength);

        var last = image[^1];
        var (digit, isNegative) = DecodeOverpunch(last);
        var digits = image[..^1] + digit;

        var unscaled = digits.Trim().Length == 0 ? 0m : decimal.Parse(digits);
        var value = unscaled / Pow10(scale);

        return isNegative ? -value : value;
    }

    private static decimal Pow10(int scale)
    {
        var result = 1m;
        for (var i = 0; i < scale; i++)
        {
            result *= 10m;
        }

        return result;
    }

    private static char EncodeOverpunch(char digit, bool isNegative)
    {
        return digit switch
        {
            '0' => isNegative ? '}' : '{',
            '1' => isNegative ? 'J' : 'A',
            '2' => isNegative ? 'K' : 'B',
            '3' => isNegative ? 'L' : 'C',
            '4' => isNegative ? 'M' : 'D',
            '5' => isNegative ? 'N' : 'E',
            '6' => isNegative ? 'O' : 'F',
            '7' => isNegative ? 'P' : 'G',
            '8' => isNegative ? 'Q' : 'H',
            '9' => isNegative ? 'R' : 'I',
            _ => throw new FormatException("Invalid digit for COBOL overpunch encoding.")
        };
    }

    private static (char Digit, bool IsNegative) DecodeOverpunch(char value)
    {
        return value switch
        {
            '{' => ('0', false),
            'A' => ('1', false),
            'B' => ('2', false),
            'C' => ('3', false),
            'D' => ('4', false),
            'E' => ('5', false),
            'F' => ('6', false),
            'G' => ('7', false),
            'H' => ('8', false),
            'I' => ('9', false),
            '}' => ('0', true),
            'J' => ('1', true),
            'K' => ('2', true),
            'L' => ('3', true),
            'M' => ('4', true),
            'N' => ('5', true),
            'O' => ('6', true),
            'P' => ('7', true),
            'Q' => ('8', true),
            'R' => ('9', true),
            '0' => ('0', false),
            '1' => ('1', false),
            '2' => ('2', false),
            '3' => ('3', false),
            '4' => ('4', false),
            '5' => ('5', false),
            '6' => ('6', false),
            '7' => ('7', false),
            '8' => ('8', false),
            '9' => ('9', false),
            _ => throw new FormatException("Invalid COBOL signed display numeric overpunch character.")
        };
    }
}