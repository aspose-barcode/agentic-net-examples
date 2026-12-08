// Title: Batch generate GS1 Code 128 barcodes and zip PNG files
// Description: Demonstrates generating multiple GS1 Code 128 barcodes as PNG images and compressing them into a single ZIP archive for distribution.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.GS1Code128, configure barcode parameters, save images in PNG format, and package them using System.IO.Compression. Typical use cases include bulk creation of product barcodes for inventory systems and preparing downloadable archives for partners. Developers often need to automate barcode creation, customize appearance, and bundle outputs for easy distribution.
/// Prompt: Batch generate GS1 Code 128 barcodes, compress PNG outputs into a single ZIP archive for distribution.
/// Tags: gs1, code128, barcode, generation, png, zip, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using System.IO.Compression;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a batch of GS1 Code 128 barcodes, saves them as PNG files,
/// and compresses all images into a single ZIP archive.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary PNG barcodes and a ZIP archive.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "GS1Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample GS1 Code 128 code texts (each must contain a valid (01) AI with 14 digits)
        string[] codeTexts = new string[]
        {
            "(01)00123456789012(21)ABC123",
            "(01)12345678901231(10)LOT001",
            "(01)00012345678905(17)230101",
            "(01)98765432109876(21)XYZ789",
            "(01)55555555555555(30)9999"
        };

        // Generate PNG files for each code text
        foreach (string codeText in codeTexts)
        {
            try
            {
                using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
                {
                    // Optional: set module width (X-dimension) to improve readability
                    generator.Parameters.Barcode.XDimension.Pixels = 2f;

                    // Build a unique file name and save the barcode as PNG
                    string fileName = $"GS1Code128_{Guid.NewGuid().ToString("N")}.png";
                    string filePath = Path.Combine(tempFolder, fileName);
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate barcode for '{codeText}': {ex.Message}");
            }
        }

        // Create ZIP archive containing all generated PNGs
        string zipPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128_Batch.zip");
        try
        {
            using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                foreach (string file in Directory.GetFiles(tempFolder, "*.png"))
                {
                    zip.CreateEntryFromFile(file, Path.GetFileName(file));
                }
            }

            Console.WriteLine($"ZIP archive created at: {zipPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to create ZIP archive: {ex.Message}");
        }

        // Clean up temporary folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}