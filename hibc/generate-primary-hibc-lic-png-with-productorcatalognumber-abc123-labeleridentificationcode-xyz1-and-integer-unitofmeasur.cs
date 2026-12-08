// Title: Generate Primary HIBC LIC Barcode as PNG
// Description: Demonstrates how to create a primary HIBC LIC barcode image using Aspose.BarCode and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of HIBCLICPrimaryDataCodetext, ComplexBarcodeGenerator, and related classes to produce HIBC (Health Industry Bar Code) LIC symbology, commonly required for medical device labeling, inventory tracking, and regulatory compliance. Developers working with HIBC barcodes can refer to this pattern for generating PNG, JPEG, or other image formats.
// Prompt: Generate a primary HIBC LIC PNG with ProductOrCatalogNumber "ABC123", LabelerIdentificationCode "XYZ1" and integer UnitOfMeasureID 1.
// Tags: hibc, lic, barcode, png, aspose.barcode, complexbarcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a primary HIBC LIC barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the codetext, configures the generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare primary HIBC LIC codetext with required data fields
        HIBCLICPrimaryDataCodetext codetext = new HIBCLICPrimaryDataCodetext();
        codetext.BarcodeType = EncodeTypes.HIBCCode128LIC;
        codetext.Data = new PrimaryData();
        codetext.Data.ProductOrCatalogNumber = "ABC123";
        codetext.Data.LabelerIdentificationCode = "XYZ1";
        codetext.Data.UnitOfMeasureID = 1;

        // Define the output file path (current directory)
        string outputPath = Path.Combine(Environment.CurrentDirectory, "HIBCLICPrimary.png");

        // Generate the barcode image using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Set the X-dimension (module width) in pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"HIBC LIC barcode saved to: {outputPath}");
    }
}