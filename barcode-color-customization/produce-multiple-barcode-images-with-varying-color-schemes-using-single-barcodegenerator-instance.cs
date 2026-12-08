// Title: Generate Multiple Barcode Images with Different Color Schemes Using a Single Generator
// Description: Demonstrates how to create several barcode PNG files, each with a distinct bar and background color, by reusing one BarcodeGenerator instance.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator and its Parameters to customize visual appearance. Developers often need to produce multiple barcode images with varying styles (e.g., different foreground/background colors) without recreating the generator each time. The snippet shows how to adjust BarColor and BackColor properties and save images in PNG format, a common requirement for batch barcode creation.
// Prompt: Produce multiple barcode images with varying color schemes using a single BarcodeGenerator instance.
// Tags: barcode, generation, color scheme, png, code128, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates several barcode images with different color schemes
/// using a single <see cref="BarcodeGenerator"/> instance.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an output folder, defines barcode data,
    /// iterates over predefined color schemes, and saves each barcode as a PNG file.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary output folder for the generated barcode images
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define the barcode text and the symbology (Code 128)
        string codeText = "12345678";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Define a set of color schemes: bar color, background color, and a filename suffix
        var colorSchemes = new (Color barColor, Color backColor, string suffix)[]
        {
            (Color.Black, Color.White, "BlackOnWhite"),
            (Color.Blue, Color.White, "BlueOnWhite"),
            (Color.White, Color.Black, "WhiteOnBlack"),
            (Color.Red, Color.Yellow, "RedOnYellow")
        };

        // Reuse a single BarcodeGenerator instance for all color variations
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Iterate over each color scheme, apply the colors, and save the barcode image
            foreach (var scheme in colorSchemes)
            {
                // Set the foreground (bar) color
                generator.Parameters.Barcode.BarColor = scheme.barColor;
                // Set the background color
                generator.Parameters.BackColor = scheme.backColor;

                // Build the full file path for the current barcode image
                string filePath = Path.Combine(outputFolder, $"Barcode_{scheme.suffix}.png");
                // Save the barcode as a PNG file
                generator.Save(filePath, BarCodeImageFormat.Png);
                // Output the location of the saved file
                Console.WriteLine($"Saved: {filePath}");
            }
        }

        // Indicate that the barcode generation process has finished
        Console.WriteLine("Barcode generation completed.");
    }
}