// Title: Generate HIBCLIC Combined Code 39 barcode with lot number and unit of measure
// Description: Demonstrates creating a HIBCLICCombinedCodetext, assigning a lot number and unit‑of‑measure identifier, and rendering a Code 39 barcode image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of HIBCLICCombinedCodetext, ComplexBarcodeGenerator, and related data classes (PrimaryData, SecondaryAndAdditionalData) to produce healthcare‑industry barcodes such as HIBC Code 39 LIC. Typical scenarios include labeling medical devices, pharmaceuticals, or laboratory samples where lot tracking and unit information are required. Developers often need to combine multiple data fields into a single barcode and export it to common image formats.
/// Prompt: Create a HIBCLICCombinedCodetext, set lot number and unit of measure, then generate a Code 39 barcode.
/// Tags: barcode, code39, hibclic, lot number, unit of measure, complex barcode, aspose.barcode, csharp, image generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that builds a HIBCLICCombinedCodetext, configures its data fields,
/// and generates a Code 39 barcode image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, builds the combined codetext,
    /// generates the barcode, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated barcode image.
        string outputPath = Path.Combine(outputDir, "HIBCLICCombined_Code39.png");

        // Initialize the combined codetext for HIBC Code 39 LIC symbology.
        var combinedCodetext = new HIBCLICCombinedCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode39LIC,

            // Set primary data fields: product number, labeler ID, and unit of measure.
            PrimaryData = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            },

            // Set secondary data: lot number.
            SecondaryAndAdditionalData = new SecondaryAndAdditionalData
            {
                LotNumber = "LOT123"
            }
        };

        // Generate the barcode using the complex barcode generator.
        using (var generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Adjust the X-dimension (module width) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 5;

            // Save the barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}