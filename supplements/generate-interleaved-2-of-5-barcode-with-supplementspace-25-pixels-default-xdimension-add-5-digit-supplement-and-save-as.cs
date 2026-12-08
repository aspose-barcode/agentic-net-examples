// Title: Generate Interleaved 2‑of‑5 barcode with 5‑digit supplement and custom supplement spacing
// Description: Creates an Interleaved 2‑of‑5 barcode, adds a 5‑digit supplemental code, sets a 25‑pixel supplement space, and saves the image as PNG.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Interleaved2of5. It shows how to configure supplemental data, adjust supplement spacing, and export the result to a PNG file—common tasks when integrating barcode creation into inventory, shipping, or point‑of‑sale systems. Developers working with barcode symbologies often need to customize supplements and image formats, and this snippet provides a concise reference for those operations.
// Prompt: Generate an Interleaved 2‑of‑5 barcode with SupplementSpace 25 pixels, default XDimension, add 5‑digit supplement, and save as PNG.
// Tags: interleaved2of5, supplement, png, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate an Interleaved 2‑of‑5 barcode with a 5‑digit supplement,
/// configure a 25‑pixel supplement spacing, and save the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output file path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Interleaved2of5_Supplement.png");

        try
        {
            // Initialize the barcode generator with Interleaved 2‑of‑5 symbology and the main data string.
            using (var generator = new BarcodeGenerator(EncodeTypes.Interleaved2of5, "1234567890"))
            {
                // Configure the 5‑digit supplemental data.
                generator.Parameters.Barcode.Supplement.SupplementData = "12345";

                // Set the spacing between the main barcode and the supplement to 25 pixels.
                generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 25f;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}