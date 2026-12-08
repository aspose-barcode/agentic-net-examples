// Title: Generate Code 39 HIBC LIC Barcode and Save as PNG
// Description: Demonstrates creating a HIBC LIC barcode using Code 39 symbology with primary data and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator, HIBCLICPrimaryDataCodetext, and related classes to produce HIBC‑LIC barcodes, commonly required for medical device labeling, inventory tracking, and regulatory compliance. Developers working with advanced barcode standards can refer to this pattern for creating and customizing complex barcodes in .NET applications.
// Prompt: Generate a Code 39 HIBC LIC barcode with primary data and save it as a PNG image.
// Tags: barcode, code39, hibc, lic, png, aspose.barcode, complexbarcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a HIBC LIC barcode using Code 39 and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
        if (!Directory.Exists(outputDir))
        {
            // Create the directory if it does not already exist.
            Directory.CreateDirectory(outputDir);
        }

        // Full file path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "HIBCLICPrimary.png");

        // Initialize the complex codetext object for HIBC LIC using Code 39.
        HIBCLICPrimaryDataCodetext complexCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode39LIC
        };

        // Populate the primary data fields required by the HIBC LIC standard.
        complexCodetext.Data = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // Generate the barcode with the specified parameters and save it as a PNG file.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set the X-dimension (module width) to 10 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"HIBC LIC Code 39 barcode saved to: {outputPath}");
    }
}