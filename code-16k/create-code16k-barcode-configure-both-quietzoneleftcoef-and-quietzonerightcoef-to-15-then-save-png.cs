// Title: Generate Code16K Barcode with Custom Quiet Zones and Save as PNG
// Description: Demonstrates how to create a Code16K barcode, set both left and right quiet zone coefficients to 15, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with EncodeTypes.Code16K. It shows how to adjust quiet zone properties via the Parameters.Barcode.Code16K object, a common requirement when fine‑tuning barcode margins for scanning devices. Developers looking for barcode rendering, margin customization, and image export techniques can reference this snippet.
// Prompt: Create a Code16K barcode, configure both QuietZoneLeftCoef and QuietZoneRightCoef to 15, then save PNG.
// Tags: code16k, quietzone, barcode generation, png, aspose.barcode, c#
using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code16K barcode with custom quiet zone coefficients and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures quiet zones, and writes the PNG to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "Code16KQuietZone15.png");

        try
        {
            // Initialize the barcode generator for Code16K symbology with sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "SampleCode"))
            {
                // Configure quiet zone coefficients: 15 units on both left and right sides
                generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 15;
                generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 15;

                // Render and save the barcode image as PNG
                generator.Save(outputFile, BarCodeImageFormat.Png);
            }

            // Inform the user of successful generation
            Console.WriteLine($"Barcode saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode creation or saving
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}