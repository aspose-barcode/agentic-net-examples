// Title: Batch barcode generation with 90-degree rotation and PNG output
// Description: Generates a set of barcodes, rotates each by 90 degrees, and saves them as PNG files in a temporary folder.
// Category-Description: Demonstrates batch processing using Aspose.BarCode. Shows how to use BarcodeGenerator, set rotation via Parameters.RotationAngle, and save images in PNG format. Useful for developers needing to create multiple barcodes with consistent orientation for printing or display.
// Prompt: Create a batch process that rotates each generated barcode by 90 degrees before saving as PNG files.
// Tags: barcode symbology, rotation, png, aspose.barcode, batch processing, barcodegenerator

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a batch of barcodes, rotates each by 90 degrees,
/// and saves them as PNG files in a temporary directory.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs batch barcode creation, rotation, and saving.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch output
        string outputFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define sample barcode data: a tuple of EncodeTypes member and the code text
        var samples = new List<(BaseEncodeType encodeType, string codeText)>
        {
            (EncodeTypes.Code128, "Sample128"),
            (EncodeTypes.QR, "QR Sample"),
            (EncodeTypes.DataMatrix, "DM12345"),
            (EncodeTypes.Pdf417, "PDF417 Sample"),
            (EncodeTypes.EAN13, "123456789012")
        };

        // List to keep track of successfully saved file paths
        var savedFiles = new List<string>();

        // Iterate over each sample, generate, rotate, and save the barcode
        foreach (var (encodeType, codeText) in samples)
        {
            try
            {
                // Initialize the barcode generator with the specified type and text
                using (var generator = new BarcodeGenerator(encodeType, codeText))
                {
                    // Rotate the barcode image by 90 degrees
                    generator.Parameters.RotationAngle = 90f;

                    // Build a unique file name for the PNG output
                    string fileName = $"{encodeType.GetType().Name}_{Guid.NewGuid().ToString("N")}.png";
                    string filePath = Path.Combine(outputFolder, fileName);

                    // Save the rotated barcode as a PNG file
                    generator.Save(filePath, BarCodeImageFormat.Png);
                    savedFiles.Add(filePath);
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during barcode generation
                Console.WriteLine($"Error generating barcode for '{codeText}': {ex.Message}");
            }
        }

        // Output the list of generated barcode file paths
        Console.WriteLine("Generated barcode files:");
        foreach (var file in savedFiles)
        {
            Console.WriteLine(file);
        }
    }
}