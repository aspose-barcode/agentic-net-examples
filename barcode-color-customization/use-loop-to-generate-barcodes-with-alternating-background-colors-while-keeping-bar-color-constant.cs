// Title: Generate multiple Code128 barcodes with alternating background colors
// Description: Demonstrates creating a series of Code128 barcodes where the background color alternates between white and light gray while the bar color stays black.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce batch barcode images. Typical use cases include creating product labels, inventory tags, or any scenario where multiple barcodes need consistent styling with visual variations. Developers often need to adjust colors, formats, and output locations programmatically.
// Prompt: Use a loop to generate barcodes with alternating background colors while keeping bar color constant.
// Tags: code128, barcode generation, background color, alternating colors, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a set of Code128 barcodes with alternating background colors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates six barcodes, alternating background colors, and saves them as PNG files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output images.
        string outputDir = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        int barcodeCount = 6; // Number of barcodes to generate.

        // Loop to create each barcode with alternating background colors.
        for (int i = 0; i < barcodeCount; i++)
        {
            // Define the barcode type and the text to encode.
            var encodeType = EncodeTypes.Code128;
            string codeText = $"Item{i + 1}";

            // Initialize the generator with the specified type and text.
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Set the bar (foreground) color to black for all barcodes.
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;

                // Alternate background color: white for even indices, light gray for odd.
                if (i % 2 == 0)
                    generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                else
                    generator.Parameters.BackColor = Aspose.Drawing.Color.FromArgb(255, 200, 200, 200);

                // Build the full file path for the PNG image.
                string filePath = Path.Combine(outputDir, $"barcode_{i + 1}.png");

                // Save the generated barcode image to disk.
                generator.Save(filePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Saved barcode to: {filePath}");
            }
        }
    }
}