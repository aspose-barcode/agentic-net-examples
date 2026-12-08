// Title: Generate multiple MaxiCode barcodes and save as GIF images
// Description: Demonstrates how to create a series of MaxiCode barcodes using Aspose.BarCode and save each image in GIF format.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.MaxiCode. It shows how to configure barcode parameters such as XDimension and export images in GIF format. Developers working with high‑density 2‑D barcodes can use similar patterns to produce batch images for inventory, shipping, or tracking systems.
// Prompt: Set the generator's ImageFormat property to GIF and produce a series of MaxiCode images.
// Tags: maxicode, barcode generation, gif, aspose.barcode, barcodelibrary, imageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates several MaxiCode barcodes and saves them as GIF files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an output folder, generates five MaxiCode images,
    /// and writes the file paths to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the generated images
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeSamples_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Generate five MaxiCode barcodes
        for (int i = 1; i <= 5; i++)
        {
            // Text to encode in the current barcode
            string codeText = $"Sample MaxiCode {i}";

            // Full path for the output GIF file
            string filePath = Path.Combine(outputDir, $"MaxiCode_{i}.gif");

            // Initialize the barcode generator for MaxiCode with the specified text
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
            {
                // Optional: adjust the module size (pixel dimension of each barcode element)
                generator.Parameters.Barcode.XDimension.Pixels = 10f;

                // Save the barcode image as a GIF file
                generator.Save(filePath, BarCodeImageFormat.Gif);
            }

            // Output the location of the generated file
            Console.WriteLine($"Generated: {filePath}");
        }

        // Inform the user that all images have been created
        Console.WriteLine("All MaxiCode images have been generated.");
    }
}