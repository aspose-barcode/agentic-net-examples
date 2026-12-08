// Title: Generate Han Xin Barcode and Export to EMF
// Description: This example creates a Han Xin barcode using Aspose.BarCode with EncodeMode set to Auto and saves the result as an EMF file on Windows.
// Category-Description: The sample belongs to the barcode generation and image export category of Aspose.BarCode. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce high‑quality vector graphics for printing or further processing. Developers often need to generate various symbologies and export them to formats like EMF, PNG, or PDF for integration into documents, reports, or label designs.
// Prompt: On Windows, generate a Han Xin barcode with EncodeMode set to Auto and export the generated image to EMF format.
// Tags: hanxin, barcode, encode-mode, auto, emf, image, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Han Xin barcode and saving it as an EMF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures encoding, and writes the EMF file.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the output EMF image.
        string outputPath = Path.Combine(Path.GetTempPath(), "HanXin.emf");

        // Initialize the barcode generator with Han Xin symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Explicitly set the Han Xin encoding mode to Auto (default behavior).
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;

            try
            {
                // Save the generated barcode as an EMF vector image.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the evaluation version blocks EMF export.
                if (ex.Message != null && ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}