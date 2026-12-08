// Title: Generate Combined HIBC LIC QR Code and Save as PNG
// Description: Creates a combined HIBC LIC barcode containing primary product data and secondary information such as expiry date and quantity, then saves the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It demonstrates how to use the HIBCLICCombinedCodetext class together with ComplexBarcodeGenerator to produce HIBC QR LIC barcodes. Typical use cases include labeling medical or pharmaceutical products where both primary and secondary data must be encoded. Developers often need to set barcode type, configure dimensions, and output the image in common formats like PNG.
// Prompt: Generate a combined HIBC LIC PNG with a valid expiry date in MMDDYY format and secondary quantity 250.
// Tags: hibc, lic, barcode, generation, png, complexbarcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to create a combined HIBC LIC QR barcode with primary and secondary data
/// and save it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBCLIC_Output_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "HIBCLIC_Combined.png");

        // Create a combined HIBC LIC codetext object and set the barcode type to HIBC QR LIC
        HIBCLICCombinedCodetext combinedCodetext = new HIBCLICCombinedCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC
        };

        // Populate primary data (product information)
        combinedCodetext.PrimaryData = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // Populate secondary and additional data (expiry date, quantity, lot number)
        combinedCodetext.SecondaryAndAdditionalData = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now.AddMonths(6),          // Valid expiry date 6 months from now
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,    // Use MMDDYY format as required
            Quantity = 250,                                 // Secondary quantity
            LotNumber = "LOT123"
        };

        // Generate the barcode image using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Set the X-dimension (module size) to 10 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("HIBC LIC combined barcode saved to:");
        Console.WriteLine(outputPath);
    }
}