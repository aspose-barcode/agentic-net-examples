// Title: Generate primary HIBC LIC barcode as PNG
// Description: Demonstrates creating a primary HIBC LIC barcode image using Aspose.BarCode and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the ComplexBarcodeGenerator with HIBCLICPrimaryDataCodetext to produce HIBC Code 128 LIC barcodes, a common requirement in healthcare and logistics for labeling products. Developers often need to set product identifiers, labeler codes, and unit‑of‑measure values, then render the barcode to an image format such as PNG.
// Prompt: Generate a primary HIBC LIC PNG with ProductOrCatalogNumber "PROD001", LabelerIdentificationCode "LID1" and integer UnitOfMeasureID 3.
// Tags: hibc, lic, barcode, png, aspose.barcode, complexbarcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a primary HIBC LIC barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Define the full path for the generated PNG file.
        string outPath = Path.Combine(outputDir, "HIBCLICPrimary.png");

        // Create a complex codetext object for a primary HIBC LIC barcode.
        HIBCLICPrimaryDataCodetext complexCodetext = new HIBCLICPrimaryDataCodetext
        {
            // Set the barcode symbology to HIBC Code 128 LIC.
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            // Initialize the data container for the primary barcode fields.
            Data = new PrimaryData()
        };

        // Populate the primary data fields required for the HIBC LIC barcode.
        complexCodetext.Data.ProductOrCatalogNumber = "PROD001";
        complexCodetext.Data.LabelerIdentificationCode = "LID1";
        complexCodetext.Data.UnitOfMeasureID = 3;

        // Generate the barcode using the complex barcode generator.
        using (ComplexBarcodeGenerator gen = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set the X-dimension (module width) in pixels for better visual quality.
            gen.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode image to the specified path.
            gen.Save(outPath);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}