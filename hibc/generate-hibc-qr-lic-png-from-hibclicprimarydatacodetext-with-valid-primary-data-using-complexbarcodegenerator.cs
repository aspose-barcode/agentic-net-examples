// Title: Generate HIBC QR LIC Barcode as PNG using ComplexBarcodeGenerator
// Description: Demonstrates how to create a HIBC QR LIC barcode with primary data and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with HIBCLICPrimaryDataCodetext and EncodeTypes to produce healthcare‑related HIBC QR LIC symbols. Typical scenarios include labeling medical devices, pharmaceuticals, or laboratory samples where primary product data must be encoded. Developers often need to configure barcode dimensions, set primary data fields, and export the result to common image formats.
// Prompt: Generate a HIBC QR LIC PNG from HIBCLICPrimaryDataCodetext with valid primary data using ComplexBarcodeGenerator.
// Tags: hibc, qr, lic, barcode, generation, png, complexbarcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a HIBC QR LIC barcode with primary data and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "HIBCLICPrimary.png");

        // Create and configure the primary data codetext for a HIBC QR LIC barcode.
        var complexCodetext = new HIBCLICPrimaryDataCodetext
        {
            // Set the barcode symbology to HIBC QR LIC.
            BarcodeType = EncodeTypes.HIBCQRLIC,
            // Initialize the primary data container.
            Data = new PrimaryData()
        };

        // Populate required primary data fields.
        complexCodetext.Data.ProductOrCatalogNumber = "12345";
        complexCodetext.Data.LabelerIdentificationCode = "A999";
        complexCodetext.Data.UnitOfMeasureID = 1;

        // Generate the barcode using the configured codetext.
        using (var generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Adjust the X-dimension (module width) in pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}