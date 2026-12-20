namespace Modernized.Shared;

public class Cvact01y
{
    public const int RecordLength = 300;

    private const int AcctIdLength = 11;
    private const int AcctActiveStatusLength = 1;
    private const int MonetaryLength = 12;
    private const int AcctOpenDateLength = 10;
    private const int AcctExpiraionDateLength = 10;
    private const int AcctReissueDateLength = 10;
    private const int AcctAddrZipLength = 10;
    private const int AcctGroupIdLength = 10;
    private const int FillerLength = 178;
    private const int MonetaryScale = 2;

    public long AcctId { get; set; }
    public string AcctActiveStatus { get; set; }
    public decimal AcctCurrBal { get; set; }
    public decimal AcctCreditLimit { get; set; }
    public decimal AcctCashCreditLimit { get; set; }
    public string AcctOpenDate { get; set; }
    public string AcctExpiraionDate { get; set; }
    public string AcctReissueDate { get; set; }
    public decimal AcctCurrCycCredit { get; set; }
    public decimal AcctCurrCycDebit { get; set; }
    public string AcctAddrZip { get; set; }
    public string AcctGroupId { get; set; }

    public Cvact01y()
    {
        AcctId = 0;
        AcctActiveStatus = new string(' ', AcctActiveStatusLength);
        AcctCurrBal = 0m;
        AcctCreditLimit = 0m;
        AcctCashCreditLimit = 0m;
        AcctOpenDate = new string(' ', AcctOpenDateLength);
        AcctExpiraionDate = new string(' ', AcctExpiraionDateLength);
        AcctReissueDate = new string(' ', AcctReissueDateLength);
        AcctCurrCycCredit = 0m;
        AcctCurrCycDebit = 0m;
        AcctAddrZip = new string(' ', AcctAddrZipLength);
        AcctGroupId = new string(' ', AcctGroupIdLength);
    }

    public string ToImage()
    {
        return string.Concat(
            FormatUnsignedDisplay(AcctId, AcctIdLength),
            FormatAlphanumeric(AcctActiveStatus, AcctActiveStatusLength),
            FormatSignedDisplayDecimal(AcctCurrBal, MonetaryLength, MonetaryScale),
            FormatSignedDisplayDecimal(AcctCreditLimit, MonetaryLength, MonetaryScale),
            FormatSignedDisplayDecimal(AcctCashCreditLimit, MonetaryLength, MonetaryScale),
            FormatAlphanumeric(AcctOpenDate, AcctOpenDateLength),
            FormatAlphanumeric(AcctExpiraionDate, AcctExpiraionDateLength),
            FormatAlphanumeric(AcctReissueDate, AcctReissueDateLength),
            FormatSignedDisplayDecimal(AcctCurrCycCredit, MonetaryLength, MonetaryScale),
            FormatSignedDisplayDecimal(AcctCurrCycDebit, MonetaryLength, MonetaryScale),
            FormatAlphanumeric(AcctAddrZip, AcctAddrZipLength),
            FormatAlphanumeric(AcctGroupId, AcctGroupIdLength),
            new string(' ', FillerLength));
    }

    public static Cvact01y FromImage(string image)
    {
        if (image is null)
        {
            throw new System.ArgumentNullException(nameof(image));
        }

        if (image.Length != RecordLength)
        {
            throw new System.ArgumentException($"CVACT01Y image must be exactly {RecordLength} characters.", nameof(image));
        }

        var record = new Cvact01y();
        var offset = 0;

        record.AcctId = ParseUnsignedDisplay(Read(image, ref offset, AcctIdLength));
        record.AcctActiveStatus = Read(image, ref offset, AcctActiveStatusLength);
        record.AcctCurrBal = ParseSignedDisplayDecimal(Read(image, ref offset, MonetaryLength), MonetaryScale);
        record.AcctCreditLimit = ParseSignedDisplayDecimal(Read(image, ref offset, MonetaryLength), MonetaryScale);
        record.AcctCashCreditLimit = ParseSignedDisplayDecimal(Read(image, ref offset, MonetaryLength), MonetaryScale);
        record.AcctOpenDate = Read(image, ref offset, AcctOpenDateLength);
        record.AcctExpiraionDate = Read(image, ref offset, AcctExpiraionDateLength);
        record.AcctReissueDate = Read(image, ref offset, AcctReissueDateLength);
        record.AcctCurrCycCredit = ParseSignedDisplayDecimal(Read(image, ref offset, MonetaryLength), MonetaryScale);
        record.AcctCurrCycDebit = ParseSignedDisplayDecimal(Read(image, ref offset, MonetaryLength), MonetaryScale);
        record.AcctAddrZip = Read(image, ref offset, AcctAddrZipLength);
        record.AcctGroupId = Read(image, ref offset, AcctGroupIdLength);

        return record;
    }

    private static string Read(string image, ref int offset, int length)
    {
        var value = image.Substring(offset, length);
        offset += length;
        return value;
    }

    private static string FormatAlphanumeric(string? value, int width)
    {
        value ??= string.Empty;

        if (value.Length > width)
        {
            return value[..width];
        }

        return value.PadRight(width, ' ');
    }

    private static string FormatUnsignedDisplay(long value, int width)
    {
        if (value < 0)
        {
            throw new System.OverflowException("Unsigned DISPLAY numeric value cannot be negative.");
        }

        var maximum = 1L;
        for (var i = 0; i < width; i++)
        {
            maximum *= 10;
        }

        if (value >= maximum)
        {
            throw new System.OverflowException($"Value {value} does not fit in PIC 9({width}).");
        }

        return value.ToString("D" + width, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static long ParseUnsignedDisplay(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        var chars = text.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] == ' ')
            {
                chars[i] = '0';
            }

            if (chars[i] < '0' || chars[i] > '9')
            {
                throw new System.FormatException($"Invalid unsigned DISPLAY numeric character '{chars[i]}'.");
            }
        }

        return long.Parse(new string(chars), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static string FormatSignedDisplayDecimal(decimal value, int width, int scale)
    {
        var rounded = System.Math.Round(value, scale, System.MidpointRounding.AwayFromZero);
        var negative = rounded < 0m;
        var scaled = System.Math.Abs(rounded) * PowerOf10(scale);

        if (scaled != decimal.Truncate(scaled))
        {
            throw new System.FormatException("Scaled DISPLAY decimal value is not an integer.");
        }

        if (scaled > MaxDisplayValue(width))
        {
            throw new System.OverflowException($"Value {value} does not fit in signed DISPLAY decimal field of width {width}.");
        }

        var longValue = decimal.ToInt64(scaled);
        var digits = longValue.ToString("D" + width, System.Globalization.CultureInfo.InvariantCulture);
        var lastDigit = digits[^1];
        var overpunchedLastDigit = EncodeOverpunch(lastDigit, negative);

        return digits[..^1] + overpunchedLastDigit;
    }

    private static decimal ParseSignedDisplayDecimal(string text, int scale)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0m;
        }

        var last = text[^1];
        var decoded = DecodeOverpunch(last);

        var chars = text[..^1].ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] == ' ')
            {
                chars[i] = '0';
            }

            if (chars[i] < '0' || chars[i] > '9')
            {
                throw new System.FormatException($"Invalid signed DISPLAY numeric character '{chars[i]}'.");
            }
        }

        var digits = new string(chars) + decoded.Digit;
        var scaled = decimal.Parse(digits, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture);
        var value = scaled / PowerOf10(scale);

        return decoded.IsNegative && scaled != 0m ? -value : value;
    }

    private static char EncodeOverpunch(char digit, bool negative)
    {
        return digit switch
        {
            '0' => negative ? '}' : '{',
            '1' => negative ? 'J' : 'A',
            '2' => negative ? 'K' : 'B',
            '3' => negative ? 'L' : 'C',
            '4' => negative ? 'M' : 'D',
            '5' => negative ? 'N' : 'E',
            '6' => negative ? 'O' : 'F',
            '7' => negative ? 'P' : 'G',
            '8' => negative ? 'Q' : 'H',
            '9' => negative ? 'R' : 'I',
            _ => throw new System.FormatException($"Invalid digit '{digit}' for overpunch encoding.")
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
            ' ' => ('0', false),
            _ => throw new System.FormatException($"Invalid signed DISPLAY overpunch character '{value}'.")
        };
    }

    private static decimal PowerOf10(int exponent)
    {
        var value = 1m;
        for (var i = 0; i < exponent; i++)
        {
            value *= 10m;
        }

        return value;
    }

    private static decimal MaxDisplayValue(int width)
    {
        var value = 1m;
        for (var i = 0; i < width; i++)
        {
            value *= 10m;
        }

        return value - 1m;
    }
}