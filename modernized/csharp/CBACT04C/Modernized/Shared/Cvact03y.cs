namespace Modernized.Shared;

public sealed record class Cvact03y
{
    private string _filler;

    public string XrefCardNum { get; set; }

    public int XrefCustId { get; set; }

    public long XrefAcctId { get; set; }

    public Cvact03y()
    {
        XrefCardNum = new string(' ', 16);
        XrefCustId = 0;
        XrefAcctId = 0;
        _filler = new string(' ', 14);
    }

    public string ToImage()
    {
        if (XrefCustId < 0 || XrefCustId > 999999999)
        {
            throw new System.ArgumentOutOfRangeException(nameof(XrefCustId), "XrefCustId must fit PIC 9(09).");
        }

        if (XrefAcctId < 0 || XrefAcctId > 99999999999L)
        {
            throw new System.ArgumentOutOfRangeException(nameof(XrefAcctId), "XrefAcctId must fit PIC 9(11).");
        }

        var xrefCardNumImage = XrefCardNum ?? string.Empty;
        if (xrefCardNumImage.Length > 16)
        {
            xrefCardNumImage = xrefCardNumImage.Substring(0, 16);
        }
        else
        {
            xrefCardNumImage = xrefCardNumImage.PadRight(16, ' ');
        }

        var xrefCustIdImage = XrefCustId.ToString("D9", System.Globalization.CultureInfo.InvariantCulture);
        var xrefAcctIdImage = XrefAcctId.ToString("D11", System.Globalization.CultureInfo.InvariantCulture);

        var fillerImage = _filler ?? string.Empty;
        if (fillerImage.Length > 14)
        {
            fillerImage = fillerImage.Substring(0, 14);
        }
        else
        {
            fillerImage = fillerImage.PadRight(14, ' ');
        }

        return xrefCardNumImage + xrefCustIdImage + xrefAcctIdImage + fillerImage;
    }

    public static Cvact03y FromImage(string image)
    {
        if (image is null)
        {
            throw new System.ArgumentNullException(nameof(image));
        }

        if (image.Length != 50)
        {
            throw new System.ArgumentException("CVACT03Y image must be exactly 50 characters.", nameof(image));
        }

        return new Cvact03y
        {
            XrefCardNum = image.Substring(0, 16),
            XrefCustId = int.Parse(image.Substring(16, 9), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture),
            XrefAcctId = long.Parse(image.Substring(25, 11), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture),
            _filler = image.Substring(36, 14)
        };
    }
}