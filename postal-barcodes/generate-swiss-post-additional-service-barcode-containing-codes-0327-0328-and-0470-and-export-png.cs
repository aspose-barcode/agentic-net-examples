// Title: Generate Swiss Post Additional Service Barcode and Save as PNG
// Description: Demonstrates how to create a Swiss Post Additional Service barcode containing multiple service codes and export it as a PNG image.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode for .NET. It shows how to configure barcode parameters such as X‑dimension, bar height, and hide the human‑readable text using the BarcodeGenerator class. Developers often use these APIs to produce machine‑readable barcodes for shipping, logistics, and document automation.
// Prompt: Generate a Swiss Post Additional Service barcode containing codes 0327, 0328, and 0470, and export PNG.
// Tags: swisspost, additionalservice, barcode, generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides an entry point that generates a Swiss Post Additional Service barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, configures its appearance, and writes the image to the Output folder.
    /// </summary>
    static void Main()
    {
        try
        {
            // Prepare the output directory where the PNG file will be saved
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Combined Swiss Post Additional Service codes: 0327, 0328, 0470
            string serviceCodes = "032703280470";

            // Full path for the resulting PNG image
            string outputPath = Path.Combine(outputDir, "SwissPostAdditionalService.png");

            // Create a barcode generator for Swiss Post Parcel with the combined service codes
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, serviceCodes))
            {
                // Set the X dimension (module width) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                // Set the bar height in pixels
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;
                // Hide the human‑readable text (code text) from the image
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
                // Save the generated barcode as a PNG file
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}