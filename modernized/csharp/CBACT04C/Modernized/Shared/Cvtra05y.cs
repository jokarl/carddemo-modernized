namespace Modernized.Shared;

public sealed class Cvtra05y
{
    private const int RecordLength = 350;

    private const int TranIdLength = 16;
    private const int TranTypeCdLength = 2;
    private const int TranCatCdLength = 4;
    private const int TranSourceLength = 10;
    private const int TranDescLength = 100;
    private const int TranAmtLength = 11;
    private const int TranMerchantIdLength = 9;
    private const int TranMerchantNameLength = 50;
    private const int TranMerchantCityLength = 50;
    private const int TranMerchantZipLength = 10;
    private const int TranCardNumLength = 16;
    private const int TranOrigTsLength = 26;
    private const int TranProcTsLength = 26;
    private const int FillerLength = 20;

    private string _filler;

    public string TranId { get; set; }
    public string TranTypeCd { get; set; }
    public int TranCatCd { get; set; }
    public string TranSource { get; set; }
    public string TranDesc { get; set; }
    public decimal TranAmt { get; set; }
    public int TranMerchantId { get; set; }
    public string TranMerchantName { get; set; }
    public string TranMerchantCity { get; set; }
    public string TranMerchantZip { get; set; }
    public string TranCardNum { get; set; }
    public string TranOrigTs { get; set; }
    public string TranProcTs { get; set; }

    public Cvtra05y()
    {
        TranId = new string(' ', TranIdLength);
        TranTypeCd = new string(' ', TranTypeCdLength);
        TranCatCd = 0;
        TranSource = new string(' ', TranSourceLength);
        TranDesc = new string(' ', TranDescLength);
        TranAmt = 0m;
        TranMerchantId = 0;
        TranMerchantName = new string(' ', TranMerchantNameLength);
        TranMerchantCity = new string(' ', TranMerchantCityLength);
        TranMerchantZip = new string(' ', TranMerchantZipLength);
        TranCardNum = new string(' ', TranCardNumLength);
        TranOrigTs = new string(' ', TranOrigTsLength);
        TranProcTs = new string(' ', TranProcTsLength);
        _filler = new string(' ', FillerLength);
    }

    public string ToImage()
    {
        return
            FormatAlpha(TranId, TranIdLength) +
            FormatAlpha(TranTypeCd, TranTypeCdLength) +
            FormatUnsignedInt(TranCatCd, TranCatCdLength) +
            FormatAlpha(TranSource, TranSourceLength) +
            FormatAlpha(TranDesc, TranDescLength) +
            FormatSignedZonedDecimal(TranAmt, TranAmtLength, 2) +
            FormatUnsignedInt(TranMerchantId, TranMerchantIdLength) +
            FormatAlpha(TranMerchantName, TranMerchantNameLength) +
            FormatAlpha(TranMerchantCity, TranMerchantCityLength) +
            FormatAlpha(TranMerchantZip, TranMerchantZipLength) +
            FormatAlpha(TranCardNum, TranCardNumLength) +
            FormatAlpha(TranOrigTs, TranOrigTsLength) +
            FormatAlpha(TranProcTs, TranProcTsLength) +
            FormatAlpha(_filler, FillerLength);
    }

    public static Cvtra05y FromImage(string image)
    {
        if (image is null)
        {
            throw new System.ArgumentNullException(nameof(image));
        }

        if (image.Length != RecordLength)
        {
            throw new System.ArgumentException($"CVTRA05Y image must be exactly {RecordLength} characters.", nameof(image));
        }

        var record = new Cvtra05y();
        var offset = 0;

        record.TranId = image.Substring(offset, TranIdLength);
        offset += TranIdLength;

        record.TranTypeCd = image.Substring(offset, TranTypeCdLength);
        offset += TranTypeCdLength;

        record.TranCatCd = ParseUnsignedInt(image.Substring(offset, TranCatCdLength), nameof(TranCatCd));
        offset += TranCatCdLength;

        record.TranSource = image.Substring(offset, TranSourceLength);
        offset += TranSourceLength;

        record.TranDesc = image.Substring(offset, TranDescLength);
        offset += TranDescLength;

        record.TranAmt = ParseSignedZonedDecimal(image.Substring(offset, TranAmtLength), 2, nameof(TranAmt));
        offset += TranAmtLength;

        record.TranMerchantId = ParseUnsignedInt(image.Substring(offset, TranMerchantIdLength), nameof(TranMerchantId));
        offset += TranMerchantIdLength;

        record.TranMerchantName = image.Substring(offset, TranMerchantNameLength);
        offset += TranMerchantNameLength;

        record.TranMerchantCity = image.Substring(offset, TranMerchantCityLength);
        offset += TranMerchantCityLength;

        record.TranMerchantZip = image.Substring(offset, TranMerchantZipLength);
        offset += TranMerchantZipLength;

        record.TranCardNum = image.Substring(offset, TranCardNumLength);
        offset += TranCardNumLength;

        record.TranOrigTs = image.Substring(offset, TranOrigTsLength);
        offset += TranOrigTsLength;

        record.TranProcTs = image.Substring(offset, TranProcTsLength);
        offset += TranProcTsLength;

        record._filler = image.Substring(offset, FillerLength);

        return record;
    }

    private static string FormatAlpha(string? value, int length)
    {
        value ??= string.Empty;

        if (value.Length == length)
        {
            return value;
        }

        if (value.Length > length)
        {
            return value.Substring(0, length);
        }

        return value.PadRight(length, ' ');
    }

    private static string FormatUnsignedInt(int value, int length)
    {
        if (value < 0)
        {
            throw new System.ArgumentOutOfRangeException(nameof(value), "Unsigned COBOL numeric DISPLAY fields cannot contain negative values.");
        }

        var maximumExclusive = 1;
        for (var i = 0; i < length; i++)
        {
            maximumExclusive *= 10;
        }

        if (value >= maximumExclusive)
        {
            throw new System.ArgumentOutOfRangeException(nameof(value), $"Value does not fit in PIC 9({length}).");
        }

        return value.ToString("D" + length, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static int ParseUnsignedInt(string image, string fieldName)
    {
        for (var i = 0; i < image.Length; i++)
        {
            if (image[i] < '0' || image[i] > '9')
            {
                throw new System.FormatException($"{fieldName} contains a non-numeric DISPLAY character.");
            }
        }

        return int.Parse(image, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static string FormatSignedZonedDecimal(decimal value, int totalDigits, int scale)
    {
        var rounded = decimal.Round(value, scale, System.MidpointRounding.AwayFromZero);
        var limit = Pow10Decimal(totalDigits - scale) - (1m / Pow10Decimal(scale));

        if (rounded > limit || rounded < -limit)
        {
            throw new System.ArgumentOutOfRangeException(nameof(value), $"Value does not fit in PIC S9({totalDigits - scale:D2})V9({scale:D2}).");
        }

        var scaled = (long)(decimal.Abs(rounded) * Pow10Decimal(scale));
        var digits = scaled.ToString("D" + totalDigits, System.Globalization.CultureInfo.InvariantCulture);
        var lastDigit = digits[^1] - '0';
        var overpunch = EncodeOverpunch(lastDigit, rounded < 0m);

        return digits.Substring(0, digits.Length - 1) + overpunch;
    }

    private static decimal ParseSignedZonedDecimal(string image, int scale, string fieldName)
    {
        if (image.Length == 0)
        {
            throw new System.FormatException($"{fieldName} is empty.");
        }

        for (var i = 0; i < image.Length - 1; i++)
        {
            if (image[i] < '0' || image[i] > '9')
            {
                throw new System.FormatException($"{fieldName} contains a non-numeric DISPLAY character.");
            }
        }

        var last = DecodeOverpunch(image[^1], out var isNegative);
        var normalizedDigits = image.Substring(0, image.Length - 1) + (char)('0' + last);
        var scaled = decimal.Parse(normalizedDigits, System.Globalization.CultureInfo.InvariantCulture);
        var value = scaled / Pow10Decimal(scale);

        return isNegative ? -value : value;
    }

    private static char EncodeOverpunch(int digit, bool isNegative)
    {
        if (digit < 0 || digit > 9)
        {
            throw new System.ArgumentOutOfRangeException(nameof(digit));
        }

        return isNegative
            ? digit switch
            {
                0 => '}',
                1 => 'J',
                2 => 'K',
                3 => 'L',
                4 => 'M',
                5 => 'N',
                6 => 'O',
                7 => 'P',
                8 => 'Q',
                9 => 'R',
                _ => throw new System.ArgumentOutOfRangeException(nameof(digit))
            }
            : digit switch
            {
                0 => '{',
                1 => 'A',
                2 => 'B',
                3 => 'C',
                4 => 'D',
                5 => 'E',
                6 => 'F',
                7 => 'G',
                8 => 'H',
                9 => 'I',
                _ => throw new System.ArgumentOutOfRangeException(nameof(digit))
            };
    }

    private static int DecodeOverpunch(char value, out bool isNegative)
    {
        switch (value)
        {
            case '{':
                isNegative = false;
                return 0;
            case 'A':
                isNegative = false;
                return 1;
            case 'B':
                isNegative = false;
                return 2;
            case 'C':
                isNegative = false;
                return 3;
            case 'D':
                isNegative = false;
                return 4;
            case 'E':
                isNegative = false;
                return 5;
            case 'F':
                isNegative = false;
                return 6;
            case 'G':
                isNegative = false;
                return 7;
            case 'H':
                isNegative = false;
                return 8;
            case 'I':
                isNegative = false;
                return 9;
            case '}':
                isNegative = true;
                return 0;
            case 'J':
                isNegative = true;
                return 1;
            case 'K':
                isNegative = true;
                return 2;
            case 'L':
                isNegative = true;
                return 3;
            case 'M':
                isNegative = true;
                return 4;
            case 'N':
                isNegative = true;
                return 5;
            case 'O':
                isNegative = true;
                return 6;
            case 'P':
                isNegative = true;
                return 7;
            case 'Q':
                isNegative = true;
                return 8;
            case 'R':
                isNegative = true;
                return 9;
            default:
                throw new System.FormatException("Signed zoned decimal field contains an invalid overpunch character.");
        }
    }

    private static decimal Pow10Decimal(int exponent)
    {
        var result = 1m;
        for (var i = 0; i < exponent; i++)
        {
            result *= 10m;
        }

        return result;
    }
}