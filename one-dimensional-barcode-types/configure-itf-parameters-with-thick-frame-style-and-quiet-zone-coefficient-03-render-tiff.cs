// Title: Configure ITF14 barcode with thick frame and quiet zone coefficient, render as TIFF
// Description: Demonstrates how to generate an ITF14 barcode, apply a thick frame border, set the quiet‑zone coefficient, and save the result as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and ITF14 specific parameters such as BorderType, BorderThickness, and QuietZoneCoef. Typical use cases include creating high‑quality ITF14 barcodes for packaging, where a visible frame and precise quiet zone are required. Developers often need to customize visual appearance and output format when integrating barcode creation into .NET applications.
// Prompt: Configure ITF parameters with thick frame style and quiet zone coefficient 0.3, render TIFF.
// Tags: itf14, barcode, generation, border, quietzone, tiff, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates an ITF14 barcode with a thick frame border, adjusts the quiet‑zone coefficient,
/// and saves the image as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Prepares the output folder, configures barcode parameters,
    /// and writes the resulting TIFF image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // ITF14 barcode requires 14 digits (last digit is check digit)
        string codeText = "12345678901231";

        // Create generator for ITF14 barcode
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, codeText))
        {
            // Set X dimension (optional, for visual size)
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure thick frame style
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Frame;
            generator.Parameters.Barcode.ITF.BorderThickness.Point = 15f; // thick border

            // Quiet zone coefficient: requested 0.3 is invalid (int, minimum 10)
            int requestedQuietZoneCoef = (int)(0.3 * 10); // example conversion, results in 0
            if (requestedQuietZoneCoef < 10)
            {
                Console.WriteLine("Requested quiet zone coefficient 0.3 is invalid. Using minimum allowed value 10.");
                generator.Parameters.Barcode.ITF.QuietZoneCoef = 10;
            }
            else
            {
                generator.Parameters.Barcode.ITF.QuietZoneCoef = requestedQuietZoneCoef;
            }

            // Save as TIFF
            string outputPath = Path.Combine(outputDir, "ITF14_ThickFrame.tiff");
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
    }
}