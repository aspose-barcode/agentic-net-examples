using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        // Create Swiss QR Code text
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 250m;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Reference = "76543210";
        swissQr.Bill.Creditor = new Address
        {
            Name = "Creditor Name",
            Street = "Main Street",
            HouseNo = "1A",
            PostalCode = "8000",
            Town = "Zurich",
            CountryCode = "CH"
        };

        // Generate the barcode
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 3f;
            generator.Save("qr_ref_rf987.png", BarCodeImageFormat.Png);
        }

        Console.WriteLine("Swiss QR code generated: qr_ref_rf987.png");
    }
}