// Title: Generate HIBC Aztec LIC barcode using Aspose.BarCode
// Description: Demonstrates how to create a HIBC Aztec LIC barcode by setting the BarcodeType and providing primary data fields, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating the use of ComplexBarcodeGenerator with HIBCLICPrimaryDataCodetext. It shows how to configure barcode parameters, set colors, and output the image. Developers working with healthcare or logistics barcodes often need to generate HIBC Aztec LIC symbols for product labeling and tracking.
// Prompt: Set the BarcodeType property to Aztec before assigning a HIBCLICPrimaryDataCodetext for generation.
// Tags: barcode, aztec, hibc, lic, complexbarcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a HIBC Aztec LIC barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures barcode data, generates the barcode, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine output folder and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "hibc_aztec.png");

        // Prepare primary data for HIBC Aztec LIC barcode
        var primaryCodetext = new HIBCLICPrimaryDataCodetext();
        // Set barcode symbology to HIBC Aztec LIC
        primaryCodetext.BarcodeType = EncodeTypes.HIBCAztecLIC;
        // Populate required fields
        primaryCodetext.Data = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // Generate the complex barcode using the configured primary data
        using (var generator = new ComplexBarcodeGenerator(primaryCodetext))
        {
            // Set visual appearance: black bars on white background
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}