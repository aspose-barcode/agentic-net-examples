// Title: Generate HIBC QRLIC Primary Barcode and Save as PNG
// Description: Creates a primary HIBC QRLIC barcode using minimal required fields and saves it as a PNG image.
// Category-Description: This example demonstrates how to use Aspose.BarCode's complex barcode API to generate HIBC QRLIC primary barcodes. It showcases the key classes such as ComplexBarcodeGenerator, HIBCLICPrimaryDataCodetext, and EncodeTypes. Typical use cases include healthcare product labeling and inventory tracking where HIBC standards are required. Developers often need to configure minimal data fields and export the barcode to common image formats.
// Prompt: Generate primary barcode using HIBCLICPrimaryDataCodetext with minimal required fields and save PNG image.
// Tags: hibc,qrlic,primary barcode,generation,png,aspose.barcode,complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation of a HIBC QRLIC primary barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures barcode data, generates the barcode, and saves it.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "HIBCLICPrimary.png");

        // Initialize the primary data codetext for HIBC QRLIC barcode.
        HIBCLICPrimaryDataCodetext codetext = new HIBCLICPrimaryDataCodetext
        {
            // Set the barcode symbology type.
            BarcodeType = EncodeTypes.HIBCQRLIC,
            // Populate the required primary data fields.
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Generate the complex barcode using the configured codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Adjust the X-dimension (module width) of the barcode in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}