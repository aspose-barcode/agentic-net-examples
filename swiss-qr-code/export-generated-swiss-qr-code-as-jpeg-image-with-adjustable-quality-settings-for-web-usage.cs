// Title: Generate Swiss QR Code and Export as JPEG with Adjustable Quality
// Description: Demonstrates creating a Swiss QR Code using Aspose.BarCode and saving it as a JPEG image with configurable resolution and anti‑aliasing for web use.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Swiss QR Codes. It showcases the ComplexBarcodeGenerator and SwissQRCodetext classes, illustrating typical scenarios like payment QR code creation, image format selection, and quality tuning for web delivery. Developers looking for barcode generation, format conversion, and rendering options will find this pattern useful.
// Prompt: Export the generated Swiss QR Code as a JPEG image with adjustable quality settings for web usage.
// Tags: swissqr, barcode, generation, jpeg, quality, aspose.barcode, complexbarcodegenerator, resolution

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Swiss QR Code and saves it as a JPEG image
/// with adjustable quality settings (resolution and anti‑aliasing).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional argument to specify image quality (high, medium, low).
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument can be "high", "medium", or "low".</param>
    static void Main(string[] args)
    {
        // Determine output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Determine quality setting (high, medium, low). Default to medium.
        string quality = args.Length > 0 ? args[0].ToLowerInvariant() : "medium";
        float resolution;
        bool useAntiAlias;

        // Map quality string to resolution and anti‑aliasing flag
        switch (quality)
        {
            case "high":
                resolution = 300f;
                useAntiAlias = true;
                break;
            case "low":
                resolution = 72f;
                useAntiAlias = false;
                break;
            case "medium":
            default:
                resolution = 150f;
                useAntiAlias = true;
                break;
        }

        // Build Swiss QR Code data
        SwissQRCodetext swissQr = new SwissQRCodetext();
        swissQr.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;
        swissQr.Bill.Account = "CH4431999123000889012";
        swissQr.Bill.Amount = 1000.25m;
        swissQr.Bill.Currency = "CHF";
        swissQr.Bill.Reference = "210000000003139471430009017";

        // Set creditor address
        swissQr.Bill.Creditor = new Address
        {
            Name = "Muster & Söhne",
            Street = "Musterstrasse",
            HouseNo = "12b",
            PostalCode = "8200",
            Town = "Zürich",
            CountryCode = "CH"
        };

        // Set debtor address
        swissQr.Bill.Debtor = new Address
        {
            Name = "Muster AG",
            Street = "Musterstrasse",
            HouseNo = "1",
            PostalCode = "3030",
            Town = "Bern",
            CountryCode = "CH"
        };

        // Generate barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissQr))
        {
            // Adjust appearance and quality settings
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Resolution = resolution;
            generator.Parameters.UseAntiAlias = useAntiAlias;

            // Save as JPEG with appropriate quality settings
            string outputPath = Path.Combine(outputDir, $"SwissQR_{quality}.jpg");
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
            Console.WriteLine($"Swiss QR Code saved to: {outputPath}");
        }
    }
}