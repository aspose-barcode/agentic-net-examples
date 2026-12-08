// Title: Generate OneCode barcode with custom height and PNG output
// Description: Creates a OneCode barcode containing 25 digits, sets the bar height to 85 pixels, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.OneCode. Developers commonly generate barcodes for product labeling, inventory tracking, and document automation, needing to customize dimensions and export formats such as PNG. The snippet shows typical steps: instantiate the generator, adjust barcode parameters, and save the result.
// Prompt: Generate a OneCode barcode of twenty‑five digits, set BarHeight.Pixels 85, and write PNG output.
// Tags: onecode, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a OneCode barcode with a specific bar height and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its height, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "OneCode25Digits.png");

        // The 25‑digit data to encode in the OneCode barcode.
        string codeText = "1234567890123456789012345";

        try
        {
            // Initialize the barcode generator with OneCode symbology and the data.
            using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
            {
                // Set the bar height to 85 pixels.
                generator.Parameters.Barcode.BarHeight.Pixels = 85f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved.
            Console.WriteLine($"OneCode barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}