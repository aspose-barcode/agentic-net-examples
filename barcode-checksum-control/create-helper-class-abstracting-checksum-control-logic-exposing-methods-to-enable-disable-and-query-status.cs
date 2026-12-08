// Title: Checksum Control Helper for Aspose.BarCode Generation
// Description: Demonstrates how to enable, disable, and query the checksum setting of a barcode using a helper class.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to manipulate barcode parameters such as checksum control. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce Code39 barcodes with checksum toggled on and off. Developers working with barcode creation often need to adjust checksum settings for validation or compatibility, making this pattern a common requirement.
// Prompt: Create a helper class abstracting checksum control logic, exposing methods to enable, disable, and query status.
// Tags: barcode, checksum, code39, aspose.barcode, generation, png, helper

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides static methods to control the checksum setting of a <see cref="BarcodeGenerator"/> instance.
/// </summary>
class ChecksumHelper
{
    /// <summary>
    /// Enables checksum calculation for the specified barcode generator.
    /// </summary>
    /// <param name="generator">The barcode generator whose checksum will be enabled.</param>
    public static void SetChecksumOn(BarcodeGenerator generator)
    {
        generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
    }

    /// <summary>
    /// Disables checksum calculation for the specified barcode generator.
    /// </summary>
    /// <param name="generator">The barcode generator whose checksum will be disabled.</param>
    public static void SetChecksumOff(BarcodeGenerator generator)
    {
        generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
    }

    /// <summary>
    /// Retrieves the current checksum status of the specified barcode generator.
    /// </summary>
    /// <param name="generator">The barcode generator to query.</param>
    /// <returns>True if checksum is enabled; otherwise, false.</returns>
    public static bool GetChecksumStatus(BarcodeGenerator generator)
    {
        return generator.Parameters.Barcode.IsChecksumEnabled == EnableChecksum.Yes;
    }
}

/// <summary>
/// Entry point of the example that generates Code39 barcodes with checksum enabled and disabled.
/// </summary>
class Program
{
    /// <summary>
    /// Generates two barcode images demonstrating checksum control and writes their paths to the console.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Define file paths for enabled and disabled checksum images
        string enabledPath = Path.Combine(outputDir, "code39_enabled.png");
        string disabledPath = Path.Combine(outputDir, "code39_disabled.png");

        // Create a barcode generator for Code39 symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "CODE39"))
        {
            // Enable checksum and save the image
            ChecksumHelper.SetChecksumOn(generator);
            Console.WriteLine($"Checksum enabled? {ChecksumHelper.GetChecksumStatus(generator)}");
            generator.Save(enabledPath, BarCodeImageFormat.Png);

            // Disable checksum and save the image
            ChecksumHelper.SetChecksumOff(generator);
            Console.WriteLine($"Checksum enabled? {ChecksumHelper.GetChecksumStatus(generator)}");
            generator.Save(disabledPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated barcode images
        Console.WriteLine("Barcode images generated:");
        Console.WriteLine(enabledPath);
        Console.WriteLine(disabledPath);
    }
}