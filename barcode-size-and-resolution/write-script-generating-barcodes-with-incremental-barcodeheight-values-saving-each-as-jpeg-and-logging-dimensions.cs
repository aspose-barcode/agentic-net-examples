// Title: Generate multiple Code128 barcodes with varying heights
// Description: Demonstrates creating a series of Code128 barcodes where the BarCodeHeight is increased incrementally, saving each image as JPEG and logging its dimensions.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It shows typical use cases such as batch barcode creation with varying visual properties, useful for developers needing dynamic barcode sizing for printing or UI display. The example covers setting BarHeight, generating bitmap images, and saving them in common image formats.
// Prompt: Write script generating barcodes with incremental BarCodeHeight values, saving each as JPEG and logging dimensions.
// Tags: barcode, code128, barheight, jpeg, generation, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates multiple Code128 barcodes with increasing height,
/// saves them as JPEG files, and writes image dimensions to the console.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a set of barcodes with incremental BarCodeHeight values,
    /// saves each as a JPEG image, and logs the resulting image dimensions.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for output files
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        int count = 5;               // Number of barcodes to generate
        float heightIncrement = 10f; // Height increment in points for each barcode

        // Loop to generate each barcode with an increased BarCodeHeight
        for (int i = 1; i <= count; i++)
        {
            float barHeight = i * heightIncrement;               // Calculate current barcode height
            string codeText = $"Sample{i}";                      // Text to encode in the barcode
            string filePath = Path.Combine(outputFolder, $"Barcode_{i}.jpg"); // Output file path

            try
            {
                // Initialize the barcode generator for Code128 symbology
                using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
                {
                    // Apply the incremental BarCodeHeight (in points)
                    generator.Parameters.Barcode.BarHeight.Point = barHeight;

                    // Generate the barcode image as a bitmap
                    using (Bitmap bitmap = generator.GenerateBarCodeImage())
                    {
                        // Log the dimensions of the generated image
                        Console.WriteLine($"Barcode {i}: Set BarHeight = {barHeight}pt, Image size = {bitmap.Width}x{bitmap.Height}");

                        // Save the bitmap as a JPEG file
                        bitmap.Save(filePath, ImageFormat.Jpeg);
                    }
                }
            }
            catch (Exception ex)
            {
                // Report any errors that occur during generation
                Console.WriteLine($"Error generating barcode {i}: {ex.Message}");
            }
        }

        // Inform the user where the barcode images have been saved
        Console.WriteLine($"Barcodes saved to: {outputFolder}");
    }
}