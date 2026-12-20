namespace Modernized.Shared;

public sealed record class Cvact01y
{
    public Cvact01y()
    {
        AcctId = 0;
        AcctActiveStatus = " ";
        AcctCurrBal = 0m;
        AcctCreditLimit = 0m;
        AcctCashCreditLimit = 0m;
        AcctOpenDate = new string(' ', 10);
        AcctExpiraionDate = new string(' ', 10);
        AcctReissueDate = new string(' ', 10);
        AcctCurrCycCredit = 0m;
        AcctCurrCycDebit = 0m;
        AcctAddrZip = new string(' ', 10);
        AcctGroupId = new string(' ', 10);
    }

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

    public string ToImage()
    {
        static string FormatUnsignedLong(long value, int length)
        {
            if (value < 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(value), "Unsigned COBOL numeric fields cannot contain negative values.");
            }

            string text = value.ToString(System.Globalization.CultureInfo.InvariantCulture);

            if (text.Length > length)
            {
                throw new System.OverflowException($"Value '{value}' exceeds PIC 9({length}).");
            }

            return text.PadLeft(length, '0');
        }

        static string FormatFixedString(string? value, int length)
        {
            string text = value ?? string.Empty;

            return text.Length > length
                ? text[..length]
                : text.PadRight(length, ' ');
        }

        static string FormatSignedDecimal(decimal value, int totalDigits, int scale)
        {
            decimal factor = 1m;

            for (int i = 0; i < scale; i++)
            {
                factor *= 10m;
            }

            bool negative = value < 0m;
            decimal scaledDecimal = decimal.Truncate(decimal.Abs(value) * factor);

            if (scaledDecimal > 999999999999m)
            {
                throw new System.OverflowException($"Value '{value}' exceeds PIC S9(10)V99.");
            }

            long scaled = checked((long)scaledDecimal);
            string digits = scaled.ToString($"D{totalDigits}", System.Globalization.CultureInfo.InvariantCulture);

            if (digits.Length > totalDigits)
            {
                throw new System.OverflowException($"Value '{value}' exceeds PIC S9(10)V99.");
            }

            char lastDigit = digits[^1];
            char overpunch = negative
                ? lastDigit switch
                {
                    '0' => '}',
                    '1' => 'J',
                    '2' => 'K',
                    '3' => 'L',
                    '4' => 'M',
                    '5' => 'N',
                    '6' => 'O',
                    '7' => 'P',
                    '8' => 'Q',
                    '9' => 'R',
                    _ => throw new System.FormatException("Invalid numeric digit.")
                }
                : lastDigit switch
                {
                    '0' => '{',
                    '1' => 'A',
                    '2' => 'B',
                    '3' => 'C',
                    '4' => 'D',
                    '5' => 'E',
                    '6' => 'F',
                    '7' => 'G',
                    '8' => 'H',
                    '9' => 'I',
                    _ => throw new System.FormatException("Invalid numeric digit.")
                };

            return digits[..^1] + overpunch;
        }

        var image = new System.Text.StringBuilder(300);

        image.Append(FormatUnsignedLong(AcctId, 11));
        image.Append(FormatFixedString(AcctActiveStatus, 1));
        image.Append(FormatSignedDecimal(AcctCurrBal, 12, 2));
        image.Append(FormatSignedDecimal(AcctCreditLimit, 12, 2));
        image.Append(FormatSignedDecimal(AcctCashCreditLimit, 12, 2));
        image.Append(FormatFixedString(AcctOpenDate, 10));
        image.Append(FormatFixedString(AcctExpiraionDate, 10));
        image.Append(FormatFixedString(AcctReissueDate, 10));
        image.Append(FormatSignedDecimal(AcctCurrCycCredit, 12, 2));
        image.Append(FormatSignedDecimal(AcctCurrCycDebit, 12, 2));
        image.Append(FormatFixedString(AcctAddrZip, 10));
        image.Append(FormatFixedString(AcctGroupId, 10));
        image.Append(' ', 178);

        return image.ToString();
    }

    public static Cvact01y FromImage(string image)
    {
        static long ParseUnsignedLong(string text)
        {
            if (text.Length == 0)
            {
                return 0;
            }

            return long.Parse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture);
        }

        static decimal ParseSignedDecimal(string text, int scale)
        {
            if (text.Length == 0)
            {
                return 0m;
            }

            char last = text[^1];

            bool negative;
            char lastDigit = last switch
            {
                '{' => SetSign(false, '0'),
                'A' => SetSign(false, '1'),
                'B' => SetSign(false, '2'),
                'C' => SetSign(false, '3'),
                'D' => SetSign(false, '4'),
                'E' => SetSign(false, '5'),
                'F' => SetSign(false, '6'),
                'G' => SetSign(false, '7'),
                'H' => SetSign(false, '8'),
                'I' => SetSign(false, '9'),
                '}' => SetSign(true, '0'),
                'J' => SetSign(true, '1'),
                'K' => SetSign(true, '2'),
                'L' => SetSign(true, '3'),
                'M' => SetSign(true, '4'),
                'N' => SetSign(true, '5'),
                'O' => SetSign(true, '6'),
                'P' => SetSign(true, '7'),
                'Q' => SetSign(true, '8'),
                'R' => SetSign(true, '9'),
                >= '0' and <= '9' => SetSign(false, last),
                _ => throw new System.FormatException($"Invalid signed zoned decimal overpunch character '{last}'.")
            };

            string digits = text[..^1] + lastDigit;
            long scaled = long.Parse(digits, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture);

            decimal divisor = 1m;

            for (int i = 0; i < scale; i++)
            {
                divisor *= 10m;
            }

            decimal value = scaled / divisor;
            return negative ? -value : value;

            char SetSign(bool isNegative, char digit)
            {
                negative = isNegative;
                return digit;
            }
        }

        if (image is null)
        {
            throw new System.ArgumentNullException(nameof(image));
        }

        if (image.Length != 300)
        {
            throw new System.ArgumentException("CVACT01Y ACCOUNT-RECORD image must be exactly 300 characters.", nameof(image));
        }

        return new Cvact01y
        {
            AcctId = ParseUnsignedLong(image.Substring(0, 11)),
            AcctActiveStatus = image.Substring(11, 1),
            AcctCurrBal = ParseSignedDecimal(image.Substring(12, 12), 2),
            AcctCreditLimit = ParseSignedDecimal(image.Substring(24, 12), 2),
            AcctCashCreditLimit = ParseSignedDecimal(image.Substring(36, 12), 2),
            AcctOpenDate = image.Substring(48, 10),
            AcctExpiraionDate = image.Substring(58, 10),
            AcctReissueDate = image.Substring(68, 10),
            AcctCurrCycCredit = ParseSignedDecimal(image.Substring(78, 12), 2),
            AcctCurrCycDebit = ParseSignedDecimal(image.Substring(90, 12), 2),
            AcctAddrZip = image.Substring(102, 10),
            AcctGroupId = image.Substring(112, 10)
        };
    }
}