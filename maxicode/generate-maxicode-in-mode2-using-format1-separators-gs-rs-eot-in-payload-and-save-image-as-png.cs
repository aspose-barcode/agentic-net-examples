// Title: Generate MaxiCode Mode 2 barcode with Format1 separators and save as PNG
// Description: This example creates a MaxiCode barcode in Mode 2 using Format 1 separator characters (GS, RS, EOT) in the payload and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation of two‑dimensional barcodes, focusing on MaxiCode configuration. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCodeMode classes to produce shipping and logistics labels. Developers working with barcode creation for parcel tracking, inventory, or automated sorting can reference this pattern for custom payload construction and image export.
// Prompt: Generate MaxiCode in Mode2 using Format1 separators (GS, RS, EOT) in payload, and save the image as PNG.
// Tags: maxicode, mode2, png, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a MaxiCode barcode in Mode 2 with custom payload separators
/// and saves the barcode image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Builds the payload, configures the barcode generator,
    /// and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define separator characters according to Format 1 specification
        string gs = "\u001d"; // Group Separator
        string rs = "\u001e"; // Record Separator
        string eot = "\u0004"; // End of Transmission

        // Construct the payload (codetext) using the required fields
        string postalCode = "524032140"; // 9‑digit numeric postal code
        string countryCode = "056";      // ISO numeric country code
        string serviceCategory = "001"; // Service category identifier
        string secondaryMessage = "ADDITIONAL DATA";

        // Assemble the full codetext with separators and control characters
        string codetext = $"[)>{rs}01{gs}{postalCode}{gs}{countryCode}{gs}{serviceCategory}{gs}{secondaryMessage}{eot}";

        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode2.png");

        // Create and configure the barcode generator for MaxiCode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codetext))
        {
            // Set the specific MaxiCode mode (Mode 2)
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;

            // Define the size of each module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 15f;

            // Optional: display human‑readable text beneath the barcode
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "MaxiCode Mode 2";

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}