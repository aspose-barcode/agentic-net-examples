// Title: Generate a combined HIBC LIC barcode and save as PNG
// Description: Demonstrates creating a combined HIBC LIC barcode with full primary fields and a secondary quantity of 200, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating the use of HIBCLICCombinedCodetext, PrimaryData, and SecondaryAndAdditionalData with ComplexBarcodeGenerator. Developers commonly generate HIBC LIC barcodes for healthcare labeling, needing both primary product information and secondary lot/quantity data.
/// Prompt: Generate a combined HIBC LIC PNG with complete valid primary fields and secondary Quantity set to the integer 200.
/// Tags: hibc, lic, combined, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a combined HIBC LIC barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures dimensions, and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define and create a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBCLICCombinedExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "HIBCLICCombined.png");

        // Initialize combined HIBC LIC codetext object and set the barcode type
        HIBCLICCombinedCodetext combinedCodetext = new HIBCLICCombinedCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC
        };

        // Populate required primary data fields
        combinedCodetext.PrimaryData = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // Populate secondary data with quantity and lot number
        combinedCodetext.SecondaryAndAdditionalData = new SecondaryAndAdditionalData
        {
            Quantity = 200,
            LotNumber = "LOT200"
        };

        // Generate the barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Set X-dimension (module size) in pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"HIBC LIC combined barcode saved to: {outputPath}");
    }
}