// Title: Generate QR HIBC LIC barcode with custom 5-pixel margins
// Description: Demonstrates how to create a QR HIBC LIC barcode and set a uniform 5‑pixel margin around the symbol, suitable for label printing.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as HIBC QR LIC. It shows how to configure barcode parameters like padding and X‑dimension using the ComplexBarcodeGenerator and related parameter classes. Developers creating product labels, medical device identifiers, or other HIBC‑compliant barcodes often need to adjust margins for printer alignment and visual consistency.
// Prompt: Use a custom barcode margin of five pixels when generating a QR HIBC LIC barcode for label printing.
// Tags: hibc, qr, barcode, margin, padding, label, generation, aspnet, aspnetcore, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a QR HIBC LIC barcode with a custom 5‑pixel margin on all sides.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, applies padding, saves it as PNG, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBC_QR_Example");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "HIBC_QR.png");

        // Prepare the primary data for the HIBC QR LIC barcode.
        HIBCLICPrimaryDataCodetext codetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            Data = new PrimaryData()
        };
        codetext.Data.ProductOrCatalogNumber = "12345";
        codetext.Data.LabelerIdentificationCode = "A999";
        codetext.Data.UnitOfMeasureID = 1;

        // Initialize the complex barcode generator with the prepared codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Apply a uniform 5‑pixel margin (padding) on all sides of the barcode.
            generator.Parameters.Barcode.Padding.Left.Pixels = 5f;
            generator.Parameters.Barcode.Padding.Top.Pixels = 5f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 5f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 5f;

            // Set the X‑dimension (module size) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}