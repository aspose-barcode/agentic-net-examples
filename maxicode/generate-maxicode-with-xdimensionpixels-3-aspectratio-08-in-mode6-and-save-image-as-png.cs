// Title: Generate MaxiCode barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a MaxiCode barcode in Mode 6, setting XDimension to 3 pixels and AspectRatio to 0.8, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure MaxiCode parameters such as XDimension, AspectRatio, and Mode. It uses the BarcodeGenerator class and related parameter objects, which are commonly employed by developers to produce high‑density 2‑D barcodes for shipping and tracking applications.
// Prompt: Generate MaxiCode with XDimension.Pixels 3, AspectRatio 0.8 in Mode6, and save the image as PNG.
// Tags: maxicode, barcode generation, png output, xdimension, aspectratio, mode6, aspnet.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with specific dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a MaxiCode barcode in Mode 6, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode6.png");
        try
        {
            // Initialize generator for MaxiCode with sample text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode Mode6"))
            {
                // Set X dimension to 3 pixels
                generator.Parameters.Barcode.XDimension.Pixels = 3;
                // Set aspect ratio to 0.8
                generator.Parameters.Barcode.MaxiCode.AspectRatio = 0.8f;
                // Choose Mode 6 for MaxiCode
                generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode6;
                // Save barcode as PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
            // Inform user of successful save
            Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors encountered during generation
            Console.WriteLine($"Error generating MaxiCode: {ex.Message}");
        }
    }
}