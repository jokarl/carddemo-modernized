namespace Modernized.Shared;

public sealed record class Cvtra02y
{
    private string _disAcctGroupId;
    private string _disTranTypeCd;
    private int _disTranCatCd;
    private decimal _disIntRate;
    private string _filler;

    public Cvtra02y()
    {
        _disAcctGroupId = new string(' ', 10);
        _disTranTypeCd = new string(' ', 2);
        _disTranCatCd = 0;
        _disIntRate = 0m;
        _filler = new string(' ', 28);
    }

    public string DisGroupKey
    {
        get
        {
            var category = DisTranCatCd.ToString("D4", System.Globalization.CultureInfo.InvariantCulture);
            if (category.Length > 4)
            {
                throw new System.OverflowException("DIS-TRAN-CAT-CD exceeds PIC 9(04).");
            }

            return DisAcctGroupId + DisTranTypeCd + category;
        }
        set
        {
            var image = value ?? string.Empty;
            image = image.Length > 16 ? image.Substring(0, 16) : image.PadRight(16, ' ');

            DisAcctGroupId = image.Substring(0, 10);
            DisTranTypeCd = image.Substring(10, 2);

            var categoryImage = image.Substring(12, 4);
            if (!int.TryParse(categoryImage, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var category))
            {
                throw new System.FormatException("DIS-TRAN-CAT-CD must contain four numeric display digits.");
            }

            DisTranCatCd = category;
        }
    }

    public string DisAcctGroupId
    {
        get => _disAcctGroupId;
        set
        {
            var image = value ?? string.Empty;
            _disAcctGroupId = image.Length > 10 ? image.Substring(0, 10) : image.PadRight(10, ' ');
        }
    }

    public string DisTranTypeCd
    {
        get => _disTranTypeCd;
        set
        {
            var image = value ?? string.Empty;
            _disTranTypeCd = image.Length > 2 ? image.Substring(0, 2) : image.PadRight(2, ' ');
        }
    }

    public int DisTranCatCd
    {
        get => _disTranCatCd;
        set
        {
            if (value < 0 || value > 9999)
            {
                throw new System.ArgumentOutOfRangeException(nameof(value), value, "DIS-TRAN-CAT-CD must fit PIC 9(04).");
            }

            _disTranCatCd = value;
        }
    }

    public decimal DisIntRate
    {
        get => _disIntRate;
        set
        {
            if (value < -9999.99m || value > 9999.99m)
            {
                throw new System.ArgumentOutOfRangeException(nameof(value), value, "DIS-INT-RATE must fit PIC S9(04)V99.");
            }

            _disIntRate = value;
        }
    }

    public string ToImage()
    {
        var roundedRate = decimal.Round(DisIntRate, 2, System.MidpointRounding.AwayFromZero);
        var scaledRate = (long)(decimal.Abs(roundedRate) * 100m);

        if (scaledRate > 999999L)
        {
            throw new System.OverflowException("DIS-INT-RATE exceeds PIC S9(04)V99.");
        }

        var rateDigits = scaledRate.ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
        var lastDigit = rateDigits[5] - '0';
        var overpunchedLastDigit = roundedRate < 0m
            ? "}JKLMNOPQR"[lastDigit]
            : "{ABCDEFGHI"[lastDigit];

        var fillerImage = _filler ?? string.Empty;
        fillerImage = fillerImage.Length > 28 ? fillerImage.Substring(0, 28) : fillerImage.PadRight(28, ' ');

        return DisGroupKey + rateDigits.Substring(0, 5) + overpunchedLastDigit + fillerImage;
    }

    public static Cvtra02y FromImage(string image)
    {
        if (image is null)
        {
            throw new System.ArgumentNullException(nameof(image));
        }

        if (image.Length != 50)
        {
            throw new System.ArgumentException("CVTRA02Y image must be exactly 50 characters.", nameof(image));
        }

        var record = new Cvtra02y
        {
            DisGroupKey = image.Substring(0, 16)
        };

        var rateImage = image.Substring(16, 6);
        var rateLastCharacter = rateImage[5];
        var sign = 1;
        var lastDigit = "{ABCDEFGHI".IndexOf(rateLastCharacter);

        if (lastDigit < 0)
        {
            lastDigit = "}JKLMNOPQR".IndexOf(rateLastCharacter);
            if (lastDigit >= 0)
            {
                sign = -1;
            }
        }

        if (lastDigit < 0)
        {
            if (char.IsDigit(rateLastCharacter))
            {
                lastDigit = rateLastCharacter - '0';
            }
            else
            {
                throw new System.FormatException("DIS-INT-RATE has an invalid signed zoned-decimal overpunch.");
            }
        }

        var normalizedRateDigits = rateImage.Substring(0, 5) + (char)('0' + lastDigit);
        if (!long.TryParse(normalizedRateDigits, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var scaledRate))
        {
            throw new System.FormatException("DIS-INT-RATE must contain numeric display digits.");
        }

        record.DisIntRate = sign * (scaledRate / 100m);
        record._filler = image.Substring(22, 28);

        return record;
    }
}