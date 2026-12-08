// Title: Generate Swiss QR Code with Custom Foreground and Background Colors
// Description: Demonstrates how to create a Swiss QR bill barcode and set its foreground (barcode) and background colors before saving the image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with SwissQRCodetext to produce QR‑Bill images. Developers often need to customize visual aspects such as barcode color and background for branding or readability, and then export the result to common image formats like PNG.
// Prompt: Customize barcode foreground and background colors via ComplexBarcodeGenerator properties before generating the image.
// Tags: swissqr, barcode, color, complexbarcodegenerator, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Swiss QR bill barcode, applies custom colors,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output directory and file path
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "SwissQR.png");

        // --------------------------------------------------------------------
        // Build the Swiss QR code text with required bill information
        // --------------------------------------------------------------------
        var swissQr = new SwissQRCodetext();
        swissQr.Bill.Creditor.Name = "John Doe";
        swissQr.Bill.Creditor.CountryCode = "CH";
        swissQr.Bill.Account = "CH9300762011623852957";
        swissQr.Bill.Amount = 199.95m;
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        // --------------------------------------------------------------------
        // Generate the barcode, applying custom foreground (BarColor) and
        // background (BackColor) colors, then save it as PNG
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(swissQr))
        {
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;   // Set barcode (foreground) color
            generator.Parameters.BackColor = Aspose.Drawing.Color.Yellow;       // Set image background color
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}