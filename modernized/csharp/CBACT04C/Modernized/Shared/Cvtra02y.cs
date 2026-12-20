namespace Modernized.Shared;

public sealed class Cvtra02y
{
    public Cvtra02y()
    {
        DisAcctGroupId = new string(' ', 10);
        DisTranTypeCd = new string(' ', 2);
        DisTranCatCd = 0;
        DisIntRate = 0M;
    }

    public string DisGroupKey
    {
        get
        {
            if (DisTranCatCd is < 0 or > 9999)
            {
                throw new System.ArgumentOutOfRangeException(nameof(DisTranCatCd), "DIS-TRAN-CAT-CD must be between 0 and 9999.");
            }

            var accountGroupIdImage = (DisAcctGroupId ?? string.Empty).PadRight(10).Substring(0, 10);
            var transactionTypeCodeImage = (DisTranTypeCd ?? string.Empty).PadRight(2).Substring(0, 2);
            var transactionCategoryCodeImage = DisTranCatCd.ToString("D4");

            return accountGroupIdImage + transactionTypeCodeImage + transactionCategoryCodeImage;
        }
        set
        {
            var image = (value ?? string.Empty).PadRight(16).Substring(0, 16);

            DisAcctGroupId = image.Substring(0, 10);
            DisTranTypeCd = image.Substring(10, 2);
            DisTranCatCd = int.Parse(image.Substring(12, 4), System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    public string DisAcctGroupId { get; set; }

    public string DisTranTypeCd { get; set; }

    public int DisTranCatCd { get; set; }

    public decimal DisIntRate { get; set; }

    public string ToImage()
    {
        if (DisTranCatCd is < 0 or > 9999)
        {
            throw new System.ArgumentOutOfRangeException(nameof(DisTranCatCd), "DIS-TRAN-CAT-CD must be between 0 and 9999.");
        }

        var scaledInterestRate = decimal.Round(
            System.Math.Abs(DisIntRate) * 100M,
            0,
            System.MidpointRounding.AwayFromZero);

        if (scaledInterestRate > 999999M)
        {
            throw new System.ArgumentOutOfRangeException(nameof(DisIntRate), "DIS-INT-RATE must fit PIC S9(04)V99.");
        }

        var interestRateDigits = ((long)scaledInterestRate).ToString("D6", System.Globalization.CultureInfo.InvariantCulture).ToCharArray();
        var lastDigit = interestRateDigits[5] - '0';
        interestRateDigits[5] = DisIntRate < 0M
            ? "}JKLMNOPQR"[lastDigit]
            : "{ABCDEFGHI"[lastDigit];

        return DisGroupKey
            + new string(interestRateDigits)
            + new string(' ', 28);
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
            DisAcctGroupId = image.Substring(0, 10),
            DisTranTypeCd = image.Substring(10, 2),
            DisTranCatCd = int.Parse(image.Substring(12, 4), System.Globalization.CultureInfo.InvariantCulture)
        };

        var interestRateImage = image.Substring(16, 6).ToCharArray();
        var lastCharacter = interestRateImage[5];

        var lastDigit = lastCharacter switch
        {
            '{' => 0,
            'A' => 1,
            'B' => 2,
            'C' => 3,
            'D' => 4,
            'E' => 5,
            'F' => 6,
            'G' => 7,
            'H' => 8,
            'I' => 9,
            '}' => 0,
            'J' => 1,
            'K' => 2,
            'L' => 3,
            'M' => 4,
            'N' => 5,
            'O' => 6,
            'P' => 7,
            'Q' => 8,
            'R' => 9,
            >= '0' and <= '9' => lastCharacter - '0',
            _ => throw new System.FormatException("DIS-INT-RATE has an invalid signed zoned-decimal overpunch character.")
        };

        var sign = lastCharacter switch
        {
            '}' or 'J' or 'K' or 'L' or 'M' or 'N' or 'O' or 'P' or 'Q' or 'R' => -1,
            _ => 1
        };

        interestRateImage[5] = (char)('0' + lastDigit);
        var scaledInterestRate = long.Parse(new string(interestRateImage), System.Globalization.CultureInfo.InvariantCulture);
        record.DisIntRate = sign * (scaledInterestRate / 100M);

        return record;
    }
}