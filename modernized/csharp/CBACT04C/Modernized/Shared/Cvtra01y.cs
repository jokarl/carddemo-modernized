namespace Modernized.Shared;

public sealed class Cvtra01y
{
    private string _trancatTypeCd;
    private string _filler;

    public Cvtra01y()
    {
        TrancatAcctId = 0;
        _trancatTypeCd = new string(' ', 2);
        TrancatCd = 0;
        TranCatBal = 0m;
        _filler = new string(' ', 22);
    }

    public string TranCatKey
    {
        get
        {
            if (TrancatAcctId is < 0 or > 99_999_999_999L)
            {
                throw new OverflowException("TRANCAT-ACCT-ID must fit PIC 9(11).");
            }

            if (TrancatCd is < 0 or > 9_999)
            {
                throw new OverflowException("TRANCAT-CD must fit PIC 9(04).");
            }

            var typeCode = TrancatTypeCd ?? string.Empty;
            if (typeCode.Length > 2)
            {
                typeCode = typeCode.Substring(0, 2);
            }

            typeCode = typeCode.PadRight(2, ' ');

            return TrancatAcctId.ToString("D11", System.Globalization.CultureInfo.InvariantCulture)
                   + typeCode
                   + TrancatCd.ToString("D4", System.Globalization.CultureInfo.InvariantCulture);
        }
        set
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (value.Length != 17)
            {
                throw new ArgumentException("TRAN-CAT-KEY image must be exactly 17 characters.", nameof(value));
            }

            TrancatAcctId = long.Parse(
                value.Substring(0, 11),
                System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture);

            TrancatTypeCd = value.Substring(11, 2);

            TrancatCd = int.Parse(
                value.Substring(13, 4),
                System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    public long TrancatAcctId { get; set; }

    public string TrancatTypeCd
    {
        get => _trancatTypeCd;
        set
        {
            var image = value ?? string.Empty;
            if (image.Length > 2)
            {
                image = image.Substring(0, 2);
            }

            _trancatTypeCd = image.PadRight(2, ' ');
        }
    }

    public int TrancatCd { get; set; }

    public decimal TranCatBal { get; set; }

    public string ToImage()
    {
        static string FormatSignedOverpunch(decimal value)
        {
            var scaledDecimal = decimal.Round(value * 100m, 0, System.MidpointRounding.AwayFromZero);

            if (scaledDecimal is < -99_999_999_999m or > 99_999_999_999m)
            {
                throw new OverflowException("TRAN-CAT-BAL must fit PIC S9(09)V99.");
            }

            var isNegative = scaledDecimal < 0m;
            var absoluteScaled = (long)System.Math.Abs(scaledDecimal);
            var digits = absoluteScaled.ToString("D11", System.Globalization.CultureInfo.InvariantCulture);
            var lastDigit = digits[10] - '0';

            const string positiveOverpunch = "{ABCDEFGHI";
            const string negativeOverpunch = "}JKLMNOPQR";

            var overpunch = isNegative
                ? negativeOverpunch[lastDigit]
                : positiveOverpunch[lastDigit];

            return digits.Substring(0, 10) + overpunch;
        }

        static string FixedAlpha(string value, int length)
        {
            value ??= string.Empty;

            if (value.Length > length)
            {
                return value.Substring(0, length);
            }

            return value.PadRight(length, ' ');
        }

        return TranCatKey
               + FormatSignedOverpunch(TranCatBal)
               + FixedAlpha(_filler, 22);
    }

    public static Cvtra01y FromImage(string image)
    {
        static decimal ParseSignedOverpunch(string value)
        {
            if (value.Length != 11)
            {
                throw new ArgumentException("TRAN-CAT-BAL image must be exactly 11 characters.", nameof(value));
            }

            var last = value[10];

            const string positiveOverpunch = "{ABCDEFGHI";
            const string negativeOverpunch = "}JKLMNOPQR";

            var positiveIndex = positiveOverpunch.IndexOf(last);
            var negativeIndex = negativeOverpunch.IndexOf(last);

            bool isNegative;
            int lastDigit;

            if (positiveIndex >= 0)
            {
                isNegative = false;
                lastDigit = positiveIndex;
            }
            else if (negativeIndex >= 0)
            {
                isNegative = true;
                lastDigit = negativeIndex;
            }
            else if (last is >= '0' and <= '9')
            {
                isNegative = false;
                lastDigit = last - '0';
            }
            else
            {
                throw new FormatException("Invalid signed DISPLAY overpunch digit in TRAN-CAT-BAL.");
            }

            var normalizedDigits = value.Substring(0, 10)
                                   + lastDigit.ToString(System.Globalization.CultureInfo.InvariantCulture);

            var scaled = long.Parse(
                normalizedDigits,
                System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture);

            var amount = scaled / 100m;
            return isNegative ? -amount : amount;
        }

        if (image is null)
        {
            throw new ArgumentNullException(nameof(image));
        }

        if (image.Length != 50)
        {
            throw new ArgumentException("CVTRA01Y image must be exactly 50 characters.", nameof(image));
        }

        var record = new Cvtra01y
        {
            TranCatKey = image.Substring(0, 17),
            TranCatBal = ParseSignedOverpunch(image.Substring(17, 11))
        };

        record._filler = image.Substring(28, 22);

        return record;
    }
}