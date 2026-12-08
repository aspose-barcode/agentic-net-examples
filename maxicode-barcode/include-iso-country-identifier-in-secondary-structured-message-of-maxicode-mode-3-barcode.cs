// Title: Generate MaxiCode Mode 3 barcode with ISO country identifier in secondary structured message
// Description: Demonstrates how to create a MaxiCode Mode 3 barcode using Aspose.BarCode, setting the ISO country identifier both in the primary fields and within the secondary structured message. The barcode is saved as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as MaxiCode. It showcases the use of MaxiCodeCodetextMode3, MaxiCodeStructuredSecondMessage, and ComplexBarcodeGenerator to configure postal code, country code, service category, and a multi‑line secondary message. Developers working with shipping, logistics, or retail labeling often need to embed ISO country codes and structured address data in MaxiCode barcodes; this snippet provides a concise reference for those scenarios.
// Prompt: Include an ISO country identifier in the secondary structured message of a MaxiCode Mode 3 barcode.
// Tags: maxicode, mode3, iso country identifier, secondary message, barcode generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation of a MaxiCode Mode 3 barcode with an ISO country identifier in the secondary structured message.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Prepare output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeDemo");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "MaxiCodeMode3.png");

        // Create MaxiCode codetext for Mode 3 and set primary fields
        MaxiCodeCodetextMode3 codetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",
            CountryCode = 56, // ISO country identifier (e.g., 56 for Belgium)
            ServiceCategory = 999
        };

        // Build structured secondary message with address lines and ISO country identifier
        MaxiCodeStructuredSecondMessage secondMessage = new MaxiCodeStructuredSecondMessage();
        secondMessage.Add("634 ALPHA DRIVE");
        secondMessage.Add("PITTSBURGH");
        secondMessage.Add("PA");
        secondMessage.Add("US"); // ISO country identifier as part of the structured message
        secondMessage.Year = 99;

        // Assign the secondary message to the codetext
        codetext.SecondMessage = secondMessage;

        // Generate the barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Set the X-dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode Mode 3 barcode saved to: {outputPath}");
    }
}