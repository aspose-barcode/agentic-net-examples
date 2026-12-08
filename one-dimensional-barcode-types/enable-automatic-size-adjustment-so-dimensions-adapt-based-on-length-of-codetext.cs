// Title: Automatic barcode size adjustment based on CodeText length
// Description: Demonstrates how Aspose.BarCode automatically sizes a barcode image according to the length of the supplied CodeText.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.Code128. It shows developers how the library determines optimal image dimensions without manually setting size properties, a common requirement when creating dynamic barcodes for varying data lengths. Typical use cases include generating labels, receipts, or inventory tags where the content length varies.
// Prompt: Enable automatic size adjustment so dimensions adapt based on the length of CodeText.
// Tags: barcode, autosize, codetext length, code128, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a set of Code128 barcodes with varying CodeText lengths,
/// allowing Aspose.BarCode to automatically determine the optimal image size.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Creates an output folder, generates barcodes,
    /// saves them as PNG files, and writes diagnostic information to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated images
        string outputDir = Path.Combine(Path.GetTempPath(), "AutoSizeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define sample CodeText values of different lengths
        string[] codeTexts = new string[]
        {
            "A",
            "ABC123",
            "LongerCodeTextExample",
            "ThisIsAnEvenLongerCodeTextToDemonstrateAutomaticSizing"
        };

        // Iterate over each sample text and generate a barcode image
        foreach (string text in codeTexts)
        {
            // Build the output file name using the length of the CodeText
            string filePath = Path.Combine(outputDir, $"barcode_{text.Length}.png");
            try
            {
                // Initialize the generator with Code128 symbology and the current text
                using (var generator = new BarcodeGenerator(EncodeTypes.Code128, text))
                {
                    // No explicit size settings – the library auto-sizes based on CodeText length
                    using (Bitmap bmp = generator.GenerateBarCodeImage())
                    {
                        // Save the generated bitmap as a PNG file
                        bmp.Save(filePath, ImageFormat.Png);
                        Console.WriteLine($"Generated '{text}' -> {filePath}");
                        Console.WriteLine($"  Image size: {bmp.Width}x{bmp.Height} pixels");
                    }
                }
            }
            catch (BarCodeException ex)
            {
                // Handle any generation errors (e.g., unsupported characters)
                Console.WriteLine($"Failed to generate barcode for text '{text}': {ex.Message}");
            }
        }

        // Inform the user where all barcode images have been saved
        Console.WriteLine($"All barcodes saved to: {outputDir}");
    }
}