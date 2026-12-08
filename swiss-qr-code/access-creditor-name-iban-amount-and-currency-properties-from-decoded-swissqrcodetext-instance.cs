// Title: Generate and Decode Swiss QR Code Barcode with Aspose.BarCode
// Description: Demonstrates creating a Swiss QR‑Bill barcode, saving it as an image, then decoding it to retrieve creditor name, IBAN, amount, and currency.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on complex barcode types such as Swiss QR‑Bill. It showcases the use of ComplexBarcodeGenerator, BarCodeReader, and SwissQRCodetext classes to produce a QR code, persist it, and extract structured payment data. Developers working with financial QR codes, bill payments, or QR‑based data exchange will find this pattern useful for creating and validating Swiss QR‑Bill barcodes.
// Prompt: Access creditor name, IBAN, amount, and currency properties from the decoded SwissQRCodetext instance.
// Tags: swissqr, barcode, generation, recognition, aspose.barcode, qr, complexbarcode, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Swiss QR‑Bill barcode, saves it as an image,
/// reads the image back, decodes the QR code and prints creditor information.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, decoding and cleanup.
    /// </summary>
    static void Main()
    {
        // Ensure Unicode characters (e.g., umlauts) are displayed correctly in the console.
        Console.OutputEncoding = Encoding.Unicode;

        // Create a temporary folder for the sample barcode image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQR_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "SwissQRBill.png");

        // Prepare Swiss QR Code data.
        SwissQRCodetext swissData = new SwissQRCodetext();
        swissData.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissData.Bill.Account = "CH4431999123000889012";
        swissData.Bill.Amount = 199.95m;
        swissData.Bill.Currency = "CHF";
        swissData.Bill.Creditor = new Address
        {
            Name = "Muster & Söhne",
            CountryCode = "CH"
        };

        // Generate the Swiss QR Code barcode image.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissData))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath);
        }

        // Verify the image was created.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read and decode the Swiss QR Code from the saved image.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (decoded == null)
                {
                    continue;
                }

                // Output the decoded payment details.
                Console.WriteLine($"Creditor Name: {decoded.Bill.Creditor.Name}");
                Console.WriteLine($"IBAN (Account): {decoded.Bill.Account}");
                Console.WriteLine($"Amount: {decoded.Bill.Amount}");
                Console.WriteLine($"Currency: {decoded.Bill.Currency}");
            }
        }

        // Clean up temporary files.
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome.
        }
    }
}