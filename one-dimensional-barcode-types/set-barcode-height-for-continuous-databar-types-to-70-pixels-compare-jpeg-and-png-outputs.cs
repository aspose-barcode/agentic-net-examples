// Title: Set DataBar barcode height to 70 pixels and compare JPEG vs PNG outputs
// Description: Demonstrates how to configure the bar height for continuous DataBar symbologies and generate both JPEG and PNG images.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include customizing barcode dimensions and evaluating file size differences across image formats, which developers often need when optimizing barcode rendering for web or print.
// Prompt: Set barcode height for continuous DataBar types to 70 pixels, compare JPEG and PNG outputs.
// Tags: databar, barcode height, image format comparison, jpeg, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates setting bar height for continuous DataBar types and comparing JPEG and PNG outputs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates barcodes with a 70‑pixel height for each continuous DataBar type,
    /// saves them as JPEG and PNG, and prints the file sizes.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the generated images
        string outputDir = Path.Combine(Path.GetTempPath(), "DataBarHeightDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the continuous DataBar symbologies to process
        BaseEncodeType[] continuousTypes = new BaseEncodeType[]
        {
            EncodeTypes.DatabarOmniDirectional,
            EncodeTypes.DatabarTruncated,
            EncodeTypes.DatabarLimited,
            EncodeTypes.DatabarExpanded
        };

        // Sample code text to encode (GS1 format)
        string codeText = "(01)12345678901231";

        // Iterate over each DataBar type, generate JPEG and PNG images, and compare sizes
        foreach (BaseEncodeType type in continuousTypes)
        {
            // Derive a readable name for the current barcode type
            string typeName = type.GetType().Name.Replace("EncodeType", "").Replace("EncodeTypes.", "");
            string baseFileName = $"{typeName}_BarHeight70";

            // ---------- Generate JPEG ----------
            string jpegPath = Path.Combine(outputDir, baseFileName + ".jpg");
            using (var generator = new BarcodeGenerator(type, codeText))
            {
                // Set the bar height to 70 pixels
                generator.Parameters.Barcode.BarHeight.Pixels = 70f;
                // Save as JPEG
                generator.Save(jpegPath, BarCodeImageFormat.Jpeg);
            }

            // ---------- Generate PNG ----------
            string pngPath = Path.Combine(outputDir, baseFileName + ".png");
            using (var generator = new BarcodeGenerator(type, codeText))
            {
                // Set the same bar height for PNG output
                generator.Parameters.Barcode.BarHeight.Pixels = 70f;
                // Save as PNG
                generator.Save(pngPath, BarCodeImageFormat.Png);
            }

            // ---------- Compare file sizes ----------
            long jpegSize = new FileInfo(jpegPath).Length;
            long pngSize = new FileInfo(pngPath).Length;

            Console.WriteLine($"{typeName}: JPEG size = {jpegSize} bytes, PNG size = {pngSize} bytes");
        }

        // Inform the user where the files were saved
        Console.WriteLine($"Generated files are located in: {outputDir}");
    }
}