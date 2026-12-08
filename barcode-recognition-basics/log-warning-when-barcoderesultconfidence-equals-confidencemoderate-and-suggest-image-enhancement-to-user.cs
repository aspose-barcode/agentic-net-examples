// Title: Generate and Recognize a Code128 Barcode with Confidence Warning
// Description: This example generates a Code128 barcode, saves it as a PNG image, then reads it back while logging a warning if the recognition confidence is moderate, advising image enhancement.
// Category-Description: Demonstrates basic Aspose.BarCode generation and recognition workflows. It showcases the use of BarcodeGenerator, BarCodeReader, and related classes to create, save, and decode barcodes, a common requirement for inventory, shipping, and point‑of‑sale systems. Developers often need to handle confidence levels and suggest image improvements for reliable scanning.
// Prompt: Log a warning when BarCodeResult.Confidence equals Confidence.Moderate and suggest image enhancement to the user.
// Tags: code128, generation, recognition, png, barcodegenerator, barcodeimageformat, barcodereader, barcoderecognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, saving, reading, and confidence handling using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code128 barcode, reads it, and logs confidence information.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample_barcode.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Read the barcode from the generated image
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Log a warning if confidence is moderate; otherwise display confidence and decoded text
                if (result.Confidence == BarCodeConfidence.Moderate)
                {
                    Console.WriteLine("Warning: Moderate confidence detected. Consider enhancing the image for better recognition.");
                }
                else
                {
                    Console.WriteLine($"Confidence: {result.Confidence}, CodeText: {result.CodeText}");
                }
            }
        }

        // Clean up temporary files
        try
        {
            if (File.Exists(imagePath))
            {
                File.Delete(imagePath);
            }
            if (Directory.Exists(tempFolder))
            {
                Directory.Delete(tempFolder, true);
            }
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}