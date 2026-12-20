namespace Modernized.Shared;

public sealed record Cvact03y
{
    private string _filler;

    public string XrefCardNum { get; set; }
    public int XrefCustId { get; set; }
    public long XrefAcctId { get; set; }

    public Cvact03y()
    {
        XrefCardNum = new string(' ', 16);
        XrefCustId = 0;
        XrefAcctId = 0L;
        _filler = new string(' ', 14);
    }

    public string ToImage()
    {
        if (XrefCustId is < 0 or > 999_999_999)
        {
            throw new global::System.InvalidOperationException("XrefCustId is outside the PIC 9(09) range.");
        }

        if (XrefAcctId is < 0 or > 99_999_999_999L)
        {
            throw new global::System.InvalidOperationException("XrefAcctId is outside the PIC 9(11) range.");
        }

        var cardNumber = XrefCardNum ?? string.Empty;
        if (cardNumber.Length > 16)
        {
            cardNumber = cardNumber[..16];
        }
        else if (cardNumber.Length < 16)
        {
            cardNumber = cardNumber.PadRight(16, ' ');
        }

        var filler = _filler ?? string.Empty;
        if (filler.Length > 14)
        {
            filler = filler[..14];
        }
        else if (filler.Length < 14)
        {
            filler = filler.PadRight(14, ' ');
        }

        return
            cardNumber +
            XrefCustId.ToString("D9", global::System.Globalization.CultureInfo.InvariantCulture) +
            XrefAcctId.ToString("D11", global::System.Globalization.CultureInfo.InvariantCulture) +
            filler;
    }

    public static Cvact03y FromImage(string image)
    {
        if (image is null)
        {
            throw new global::System.ArgumentNullException(nameof(image));
        }

        if (image.Length != 50)
        {
            throw new global::System.ArgumentException("CARD-XREF-RECORD image must be exactly 50 characters.", nameof(image));
        }

        return new Cvact03y
        {
            XrefCardNum = image.Substring(0, 16),
            XrefCustId = int.Parse(image.Substring(16, 9), global::System.Globalization.NumberStyles.None, global::System.Globalization.CultureInfo.InvariantCulture),
            XrefAcctId = long.Parse(image.Substring(25, 11), global::System.Globalization.NumberStyles.None, global::System.Globalization.CultureInfo.InvariantCulture),
            _filler = image.Substring(36, 14)
        };
    }
}