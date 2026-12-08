// Title: Han Xin Barcode Generation with Capacity Exception Handling
// Description: Demonstrates generating a Han Xin QR code and handling errors when the input data exceeds the selected symbol version's capacity.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Han Xin (Chinese 2D) symbology. It shows how to configure version and error correction level using BarcodeGenerator, generate an image, and catch exceptions when data size surpasses the symbol's limits—common tasks for developers creating high‑density barcodes.
// Prompt: Implement exception handling for data exceeding maximum capacity of selected Han Xin symbol size.
// Tags: hanxin, barcode, exception handling, capacity, aspnet, aspose.barcode, generation, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates Han Xin barcode generation with exception handling for data exceeding symbol capacity.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a Han Xin barcode, attempts to generate it, and handles capacity errors.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "hanxin.png";

        // Create a sample text string that is intentionally large to exceed a small Han Xin version's capacity.
        string codeText = new string('A', 5000);

        // Initialize the barcode generator for the Han Xin symbology with the sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Force the generator to use a small version, which will trigger capacity limits for the large input.
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Version24;

            // Optionally set the error correction level to L2.
            generator.Parameters.Barcode.HanXin.ErrorLevel = HanXinErrorLevel.L2;

            try
            {
                // Generate the barcode image based on the configured parameters.
                using (Bitmap image = generator.GenerateBarCodeImage())
                {
                    // Save the generated image to the specified file in PNG format.
                    image.Save(outputPath, ImageFormat.Png);
                    Console.WriteLine($"Barcode generated and saved to '{Path.GetFullPath(outputPath)}'.");
                }
            }
            catch (Exception ex)
            {
                // Capture and display any errors, such as when the data exceeds the selected symbol size capacity.
                Console.WriteLine($"Error generating barcode: {ex.Message}");
            }
        }
    }
}