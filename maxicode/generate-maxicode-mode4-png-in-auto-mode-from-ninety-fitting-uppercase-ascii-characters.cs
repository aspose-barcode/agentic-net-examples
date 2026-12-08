// Title: Generate MaxiCode Mode4 PNG from 90 Uppercase ASCII Characters
// Description: Creates a MaxiCode barcode in Mode 4 using 90 uppercase ASCII characters and saves it as a PNG file.
// Category-Description: This example demonstrates how to generate a MaxiCode barcode with Aspose.BarCode. It showcases the use of BarcodeGenerator, EncodeTypes, MaxiCodeMode, and BarCodeImageFormat to produce a high‑density 2‑D barcode suitable for logistics and tracking. Developers working with barcode generation can adapt this pattern for other symbologies, encoding modes, and image formats.
// Prompt: Generate a MaxiCode Mode4 PNG in Auto mode from ninety fitting uppercase ASCII characters.
// Tags: maxicode, barcode, generation, png, aspnet, aspose.barcode, encode, mode4, ascii, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creation of a MaxiCode Mode 4 barcode from 90 uppercase ASCII characters
/// and saves the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the barcode data, configures the generator, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Build a string containing exactly 90 uppercase ASCII characters.
        // Three full alphabet cycles (26 * 3) plus an additional 12 characters.
        string basePattern = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string extra = "ABCDEFGHIJKL";
        string codeText = string.Concat(basePattern, basePattern, basePattern, extra); // 90 characters total

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "MaxiCodeMode4.png");

        // Initialise the barcode generator for MaxiCode with the prepared text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Set the MaxiCode structural mode to Mode4.
            // Auto‑encode mode is the default, so no additional setting is required.
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;

            // Optionally adjust the module (dot) size; 15 pixels yields a readable image.
            generator.Parameters.Barcode.XDimension.Pixels = 15f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"MaxiCode Mode4 barcode saved to: {outputPath}");
    }
}