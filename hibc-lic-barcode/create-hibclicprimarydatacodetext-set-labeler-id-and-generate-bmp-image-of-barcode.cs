// Title: Generate HIBC QR LIC barcode with primary data and save as BMP
// Description: Demonstrates how to create a HIBCLICPrimaryDataCodetext, set the labeler identification code, and generate a BMP image of the barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing the use of HIBCLICPrimaryDataCodetext, EncodeTypes, and ComplexBarcodeGenerator to produce HIBC QR LIC barcodes. Typical use cases include encoding product information for healthcare and logistics, where developers need to set primary data fields such as product number, labeler ID, and unit of measure, then export the barcode to common image formats.
// Prompt: Create a HIBCLICPrimaryDataCodetext, set labeler ID, and generate a BMP image of the barcode.
// Tags: hibc, qr, lic, primary-data, barcode, generation, bmp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation of a HIBC QR LIC barcode with primary data and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the codetext, configures the generator, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the BMP image
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBCLICPrimary.bmp");

        // Create primary data codetext for HIBC QR LIC barcode
        HIBCLICPrimaryDataCodetext codetext = new HIBCLICPrimaryDataCodetext();
        codetext.BarcodeType = EncodeTypes.HIBCQRLIC;
        codetext.Data = new PrimaryData();

        // Populate primary data fields
        codetext.Data.ProductOrCatalogNumber = "12345";
        codetext.Data.LabelerIdentificationCode = "A999"; // labeler ID
        codetext.Data.UnitOfMeasureID = 1;

        // Initialize the complex barcode generator with the codetext
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Set barcode visual parameters (e.g., module size)
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}