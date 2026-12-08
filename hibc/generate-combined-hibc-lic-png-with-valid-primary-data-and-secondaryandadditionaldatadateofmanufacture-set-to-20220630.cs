// Title: Generate Combined HIBC LIC QR Code and Save as PNG
// Description: Creates a combined HIBC LIC barcode with primary product data and secondary manufacturing information, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It demonstrates how to use the ComplexBarcodeGenerator together with HIBCLICCombinedCodetext to produce HIBC QR LIC barcodes. Typical use cases include encoding product identifiers, lot numbers, and manufacturing dates for healthcare and logistics applications. Developers often need to combine primary and secondary data into a single barcode image for printing or digital distribution.
/// Prompt: Generate a combined HIBC LIC PNG with valid primary data and SecondaryAndAdditionalData.DateOfManufacture set to 2022-06-30.
/// Tags: hibc, lic, combined, png, generation, complexbarcodegenerator, hibcliccombinedcodetext

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creation of a combined HIBC LIC QR barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the barcode data, generates the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "HIBCLICCombined.png");

        // Initialize the combined HIBC LIC codetext container.
        var combinedCodetext = new HIBCLICCombinedCodetext
        {
            // Set the barcode symbology to HIBC QR LIC.
            BarcodeType = EncodeTypes.HIBCQRLIC,

            // Populate primary data fields.
            PrimaryData = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            },

            // Populate secondary and additional data fields.
            SecondaryAndAdditionalData = new SecondaryAndAdditionalData
            {
                // Set the manufacturing date as required.
                DateOfManufacture = new DateTime(2022, 6, 30),

                // Lot number is mandatory for secondary data.
                LotNumber = "LOT123"
            }
        };

        // Generate the barcode image using the complex barcode generator.
        using (var generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Adjust the X-dimension (module size) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine("Combined HIBC LIC barcode saved to: " + outputPath);
    }
}