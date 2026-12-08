// Title: Generate Han Xin barcode in ECI mode and save as GIF
// Description: Demonstrates creating a Han Xin barcode using ECI encoding (UTF-8) and exporting it to a GIF image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode parameters such as EncodeMode and ECIEncoding for Han Xin symbology. It uses the BarcodeGenerator class and related parameter objects, a common task for developers needing high‑density 2‑D barcodes with international character support. Suitable for tutorials, reference guides, and search queries about Han Xin barcode creation with Aspose.BarCode.
// Prompt: Generate a Han Xin barcode in ECI mode with default ECI encoding and save as GIF image.
// Tags: hanxin, barcode, eci, gif, aspose.barcode, generation, encode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode in ECI mode and saves it as a GIF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, sets ECI mode and encoding, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the text to encode and the output file name.
        string codeText = "Sample123";
        string outputPath = "hanxin.gif";

        // Initialize the generator with Han Xin symbology and the code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Set the Han Xin specific parameters: use ECI mode and UTF-8 encoding.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.ECI;
            generator.Parameters.Barcode.HanXin.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a GIF image.
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Han Xin barcode saved to {outputPath}");
    }
}