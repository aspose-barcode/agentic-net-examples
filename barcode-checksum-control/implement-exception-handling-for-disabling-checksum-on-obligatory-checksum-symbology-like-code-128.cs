// Title: Demonstrate handling exception when disabling checksum on mandatory checksum symbology (Code 128)
// Description: Shows how to generate a Code 128 barcode with checksum enabled (default) and attempts to disable it, capturing the resulting exception. Useful for understanding checksum constraints in barcode generation.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on checksum management for symbologies. It uses BarcodeGenerator, EncodeTypes, and related parameter classes to illustrate typical use cases where developers need to enforce or validate checksum settings, especially for symbologies that require a checksum such as Code 128. The snippet serves as a reference for handling errors when unsupported checksum configurations are applied.
// Prompt: Implement exception handling for disabling checksum on an obligatory‑checksum symbology like Code 128.
// Tags: barcode symbology, checksum, exception handling, code128, generation, aspnet.barcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates exception handling when attempting to disable checksum on a mandatory‑checksum barcode symbology (Code 128).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code 128 barcode with checksum enabled, then attempts to disable it and catches the resulting exception.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for output files
        string outputDir = Path.Combine(Path.GetTempPath(), "ChecksumDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the two barcode images
        string enabledPath = Path.Combine(outputDir, "Code128_WithChecksum.png");
        string disabledPath = Path.Combine(outputDir, "Code128_WithoutChecksum.png");

        // ------------------------------------------------------------
        // Generate Code128 barcode with checksum (default behavior)
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            // Explicitly enable checksum (default, but shown for clarity)
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode image
            generator.Save(enabledPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Saved barcode with checksum to: {enabledPath}");
        }

        // ------------------------------------------------------------
        // Attempt to disable checksum on Code128 (checksum is mandatory)
        // ------------------------------------------------------------
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
            {
                // Disable checksum – this is not allowed for Code128 and will trigger an exception
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

                // Force barcode generation to surface the exception early
                generator.GenerateBarCodeImage();

                // If no exception occurs (unlikely), attempt to save the image
                generator.Save(disabledPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Saved barcode without checksum to: {disabledPath}");
            }
        }
        catch (Exception ex)
        {
            // Capture and display the exception details
            Console.WriteLine("Exception caught while disabling checksum on Code128:");
            Console.WriteLine(ex.Message);
        }
    }
}