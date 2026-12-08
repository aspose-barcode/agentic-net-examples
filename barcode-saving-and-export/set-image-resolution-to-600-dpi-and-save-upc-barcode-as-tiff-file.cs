// Title: Generate a UPC‑A barcode with 600 DPI resolution and save as TIFF
// Description: This example creates a UPC‑A barcode, sets the image resolution to 600 DPI, and saves it as a TIFF file.
// Category-Description: Demonstrates barcode generation using Aspose.BarCode, focusing on image resolution and file format selection. The example utilizes BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce high‑resolution barcodes for printing or archival purposes. Developers often need to adjust DPI and export to formats like TIFF for quality‑critical applications.
// Prompt: Set image resolution to 600 DPI and save a UPC‑A barcode as a TIFF file.
// Tags: barcode, upc-a, resolution, tiff, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a UPC‑A barcode with a specific image resolution
/// and saves it to a TIFF file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, configures resolution, saves the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output directory relative to the current working directory.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDirectory);
        // Build the full file path for the resulting TIFF image.
        string outputPath = Path.Combine(outputDirectory, "UPC_A_600dpi.tiff");

        // Initialize the barcode generator with UPC‑A symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.UPCA, "12345678901"))
        {
            // Set the image resolution to 600 DPI.
            generator.Parameters.Resolution = 600f;
            // Save the generated barcode as a TIFF file.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}