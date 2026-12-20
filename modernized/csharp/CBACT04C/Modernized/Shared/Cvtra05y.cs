namespace Modernized.Shared;

public sealed class Cvtra05y
{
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
        TranId = new string(' ', 16);
        TranTypeCd = new string(' ', 2);
        TranCatCd = 0;
        TranSource = new string(' ', 10);
        TranDesc = new string(' ', 100);
        TranAmt = 0m;
        TranMerchantId = 0;
        TranMerchantName = new string(' ', 50);
        TranMerchantCity = new string(' ', 50);
        TranMerchantZip = new string(' ', 10);
        TranCardNum = new string(' ', 16);
        TranOrigTs = new string(' ', 26);
        TranProcTs = new string(' ', 26);
        _filler = new string(' ', 20);
    }

    public string ToImage()
    {
        string FixedAlpha(string? value, int length)
        {
            value ??= string.Empty;
            return value.Length > length
                ? value[..length]
                : value.PadRight(length, ' ');
        }

        string FormatUnsignedDisplay(int value, int length)
        {
            if (value < 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(value), "Unsigned DISPLAY numeric fields cannot contain negative values.");
            }

            string formatted = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            if (formatted.Length > length)
            {
                throw new System.OverflowException($"Value {value} exceeds PIC 9({length}).");
            }

            return formatted.PadLeft(length, '0');
        }

        string FormatSignedAmount(decimal value)
        {
            decimal rounded = decimal.Round(value, 2, System.MidpointRounding.AwayFromZero);
            bool negative = rounded < 0m;
            decimal scaledDecimal = decimal.Abs(rounded) * 100m;

            if (scaledDecimal > 99999999999m)
            {
                throw new System.OverflowException("Value exceeds PIC S9(09)V99.");
            }

            long scaled = (long)scaledDecimal;
            string digits = scaled.ToString("D11", System.Globalization.CultureInfo.InvariantCulture);
            char[] chars = digits.ToCharArray();
            int lastDigit = chars[^1] - '0';

            chars[^1] = (negative, lastDigit) switch
            {
                (false, 0) => '{',
                (false, 1) => 'A',
                (false, 2) => 'B',
                (false, 3) => 'C',
                (false, 4) => 'D',
                (false, 5) => 'E',
                (false, 6) => 'F',
                (false, 7) => 'G',
                (false, 8) => 'H',
                (false, 9) => 'I',
                (true, 0) => '}',
                (true, 1) => 'J',
                (true, 2) => 'K',
                (true, 3) => 'L',
                (true, 4) => 'M',
                (true, 5) => 'N',
                (true, 6) => 'O',
                (true, 7) => 'P',
                (true, 8) => 'Q',
                (true, 9) => 'R',
                _ => throw new System.FormatException("Invalid overpunch digit.")
            };

            return new string(chars);
        }

        return string.Concat(
            FixedAlpha(TranId, 16),
            FixedAlpha(TranTypeCd, 2),
            FormatUnsignedDisplay(TranCatCd, 4),
            FixedAlpha(TranSource, 10),
            FixedAlpha(TranDesc, 100),
            FormatSignedAmount(TranAmt),
            FormatUnsignedDisplay(TranMerchantId, 9),
            FixedAlpha(TranMerchantName, 50),
            FixedAlpha(TranMerchantCity, 50),
            FixedAlpha(TranMerchantZip, 10),
            FixedAlpha(TranCardNum, 16),
            FixedAlpha(TranOrigTs, 26),
            FixedAlpha(TranProcTs, 26),
            FixedAlpha(_filler, 20));
    }

    public static Cvtra05y FromImage(string image)
    {
        if (image is null)
        {
            throw new System.ArgumentNullException(nameof(image));
        }

        if (image.Length != 350)
        {
            throw new System.ArgumentException("CVTRA05Y fixed-width image must be exactly 350 characters.", nameof(image));
        }

        int offset = 0;

        string Take(int length)
        {
            string value = image.Substring(offset, length);
            offset += length;
            return value;
        }

        int ParseUnsignedDisplay(string value)
        {
            int result = 0;

            foreach (char c in value)
            {
                if (c < '0' || c > '9')
                {
                    throw new System.FormatException($"Invalid unsigned DISPLAY numeric value: '{value}'.");
                }

                checked
                {
                    result = (result * 10) + (c - '0');
                }
            }

            return result;
        }

        decimal ParseSignedAmount(string value)
        {
            if (value.Length != 11)
            {
                throw new System.FormatException("PIC S9(09)V99 image must be exactly 11 characters.");
            }

            char overpunch = value[^1];

            (bool negative, int lastDigit) = overpunch switch
            {
                '{' => (false, 0),
                'A' => (false, 1),
                'B' => (false, 2),
                'C' => (false, 3),
                'D' => (false, 4),
                'E' => (false, 5),
                'F' => (false, 6),
                'G' => (false, 7),
                'H' => (false, 8),
                'I' => (false, 9),
                '}' => (true, 0),
                'J' => (true, 1),
                'K' => (true, 2),
                'L' => (true, 3),
                'M' => (true, 4),
                'N' => (true, 5),
                'O' => (true, 6),
                'P' => (true, 7),
                'Q' => (true, 8),
                'R' => (true, 9),
                _ => throw new System.FormatException($"Invalid signed DISPLAY overpunch character: '{overpunch}'.")
            };

            long scaled = 0;

            for (int i = 0; i < value.Length - 1; i++)
            {
                char c = value[i];
                if (c < '0' || c > '9')
                {
                    throw new System.FormatException($"Invalid signed DISPLAY numeric value: '{value}'.");
                }

                scaled = (scaled * 10) + (c - '0');
            }

            scaled = (scaled * 10) + lastDigit;
            decimal amount = scaled / 100m;

            return negative ? -amount : amount;
        }

        var record = new Cvtra05y
        {
            TranId = Take(16),
            TranTypeCd = Take(2),
            TranCatCd = ParseUnsignedDisplay(Take(4)),
            TranSource = Take(10),
            TranDesc = Take(100),
            TranAmt = ParseSignedAmount(Take(11)),
            TranMerchantId = ParseUnsignedDisplay(Take(9)),
            TranMerchantName = Take(50),
            TranMerchantCity = Take(50),
            TranMerchantZip = Take(10),
            TranCardNum = Take(16),
            TranOrigTs = Take(26),
            TranProcTs = Take(26)
        };

        record._filler = Take(20);

        return record;
    }
}