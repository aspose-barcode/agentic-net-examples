// Title: Generate Code 16K barcodes with varying quiet zone coefficients
// Description: Demonstrates creating Code 16K barcodes with different quiet‑zone left and right coefficients and saving them as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as X‑dimension and quiet‑zone coefficients for Code 16K symbology. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce image files in a loop. Developers working with barcode creation often need to adjust quiet‑zone settings to meet scanner requirements or layout constraints, and this snippet provides a clear pattern for batch generation.
// Prompt: Generate Code 16K barcodes with varying quiet zone coefficients in loop, store PNG files.
// Tags: code16k, quietzone, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating Code 16K barcodes with varying quiet‑zone coefficients and saving them as PNG images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary output folder, iterates over quiet‑zone coefficient values,
    /// generates corresponding barcodes, and writes them to PNG files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the generated barcode images.
        string outputDir = Path.Combine(Path.GetTempPath(), "Code16K_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Text to encode in each barcode.
        string codeText = "Aspose.Barcode";

        // Loop over a range of left quiet‑zone coefficients.
        for (int left = 10; left <= 12; left++)
        {
            // Loop over a range of right quiet‑zone coefficients.
            for (int right = 1; right <= 3; right++)
            {
                // Initialize the barcode generator for Code 16K symbology.
                using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
                {
                    // Set the X‑dimension (module width) in pixels.
                    generator.Parameters.Barcode.XDimension.Pixels = 2;

                    // Apply the current quiet‑zone coefficients.
                    generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = left;
                    generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = right;

                    // Build the output file path using the coefficient values.
                    string filePath = Path.Combine(outputDir, $"Code16K_L{left}_R{right}.png");

                    // Save the generated barcode as a PNG image.
                    generator.Save(filePath, BarCodeImageFormat.Png);

                    // Inform the user about the saved file.
                    Console.WriteLine($"Saved {filePath}");
                }
            }
        }

        // Summarize the location of all generated barcodes.
        Console.WriteLine($"All barcodes saved to {outputDir}");
    }
}