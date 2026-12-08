// Title: Generate DotCode barcode with custom aspect ratio and Unicode text
// Description: This example creates a DotCode barcode, sets the aspect ratio to 2.0, encodes Unicode characters using UTF-8 ECI in Auto mode, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation focusing on DotCode symbology configuration. It shows how to use the BarcodeGenerator class together with DotCodeParameters to adjust visual properties, select encoding mode, and apply ECI encodings. Developers building applications that need high-density 2-D barcodes with Unicode data can reference this pattern for similar implementations.
// Prompt: Modify DotCodeParameters.AspectRatio to 2.0, generate barcode with Unicode text, and save as PNG. Use ECIEncodings.UTF8 in Auto mode.
// Tags: dotcode, aspectratio, unicode, png, eci, autocode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with a custom aspect ratio,
/// Unicode text, and UTF-8 ECI encoding, saved as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeAspectRatio2.png");

        try
        {
            // Initialize the barcode generator for DotCode symbology with Unicode text
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "犬Right狗"))
            {
                // Set the visual aspect ratio of the DotCode barcode to 2.0
                gen.Parameters.Barcode.DotCode.AspectRatio = 2.0f;

                // Choose Auto encode mode so the generator selects the optimal encoding
                gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

                // Apply UTF-8 ECI encoding to correctly represent Unicode characters
                gen.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

                // Save the generated barcode as a PNG image
                gen.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}