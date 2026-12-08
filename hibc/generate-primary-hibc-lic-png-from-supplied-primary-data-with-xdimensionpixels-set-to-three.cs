// Title: Generate Primary HIBC LIC Barcode as PNG with Custom XDimension
// Description: Demonstrates creating a primary HIBC LIC barcode using Aspose.BarCode, setting the X‑dimension to three pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator with HIBCLICPrimaryDataCodetext to produce HIBC (Health Industry Bar Code) LIC (Labeler Identification Code) barcodes. Typical use cases include generating product labeling for healthcare and pharmaceutical industries where precise barcode dimensions and formats are required. Developers often work with EncodeTypes, PrimaryData, and XDimension settings to meet regulatory specifications.
// Prompt: Generate a primary HIBC LIC PNG from supplied primary data with XDimension.Pixels set to three.
// Tags: hibc, lic, primary, png, generation, complexbarcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a primary HIBC LIC barcode, configures its X‑dimension,
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define a temporary output folder and ensure it exists
        string outputDirectory = Path.Combine(Path.GetTempPath(), "HIBCLICExample");
        Directory.CreateDirectory(outputDirectory);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDirectory, "HIBCLICPrimary.png");

        // Create primary HIBC LIC codetext with required data fields
        var complexCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Generate the barcode, set XDimension to 3 pixels, and save as PNG
        using (var generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 3f;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"HIBC LIC primary barcode saved to: {outputPath}");
    }
}