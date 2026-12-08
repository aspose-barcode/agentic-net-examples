// Title: Generate Code16K Barcodes with Varying Quiet Zone Right Coefficient
// Description: Demonstrates reusing a single BarcodeGenerator instance to create Code16K barcodes with different QuietZoneRightCoef values and saving each as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode parameters such as quiet zones using the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include batch barcode creation with varying visual settings for inventory, shipping, or labeling applications. Developers often need to efficiently produce multiple barcodes while reusing resources to improve performance.
// Prompt: Reuse the same BarcodeGenerator instance to produce Code16K barcodes with different QuietZoneRightCoef values, saving PNG outputs.
// Tags: barcode symbology, code16k, quietzone, png, aspose.barcode, generation, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates Code16K barcodes with different QuietZoneRightCoef settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an output folder, configures a BarcodeGenerator,
    /// and saves PNG images for each specified QuietZoneRightCoef value.
    /// </summary>
    static void Main()
    {
        // Define and create the output directory for generated barcode images.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Initialize a BarcodeGenerator for Code16K symbology with a sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set common barcode parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 2;               // Width of a single barcode module.
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 10;      // Left quiet zone coefficient.

            // Define the set of right quiet zone coefficients to apply.
            int[] quietZoneRightCoefs = { 10, 20, 30 };

            // Iterate over each coefficient, update the generator, and save the barcode image.
            foreach (int rightCoef in quietZoneRightCoefs)
            {
                generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = rightCoef; // Update right quiet zone.

                // Build the file path for the current barcode image.
                string filePath = Path.Combine(outputDir, $"Code16KQuietZoneR{rightCoef}.png");

                // Save the barcode as a PNG file.
                generator.Save(filePath, BarCodeImageFormat.Png);

                // Log the successful creation of the barcode image.
                Console.WriteLine($"Saved barcode with QuietZoneRightCoef={rightCoef} to {filePath}");
            }
        }
    }
}