// Title: Generate Swiss QR Code with High Error Correction Level
// Description: Demonstrates how to create a Swiss QR Code (QR‑Bill) using Aspose.BarCode and set the QR error correction level to improve readability under distortion.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR Codes (QR‑Bill). It showcases the use of ComplexBarcodeGenerator, SwissQRCodetext, and QR error correction settings. Developers working with payment QR codes, financial documents, or any scenario requiring robust QR code generation can refer to this pattern for configuring error correction levels and exporting the barcode as an image.
// Prompt: Set a specific QR error correction level for Swiss QR Code generation to ensure readability under distortion.
// Tags: swiss qr code,qr bill,barcode generation,error correction level,aspose.barcode,complexbarcodegenerator,png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Swiss QR Code (QR‑Bill) with a high error correction level.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a Swiss QR Code, configures error correction, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "SwissQR.png");

        // Create Swiss QR Code codetext and populate required fields for a QR‑Bill.
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Creditor.Name = "John Doe";
        swissQr.Bill.Creditor.CountryCode = "CH";
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 199.95m;
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // Initialize the complex barcode generator with the Swiss QR Code data.
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Set QR error correction level to Level H (approximately 30% recovery capacity).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                // Write the PNG bytes to the output file.
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        // Inform the user where the PNG file was saved.
        Console.WriteLine($"Swiss QR Code generated at: {outputPath}");
    }
}