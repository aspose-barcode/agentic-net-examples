// Title: Read PDF417 barcode from GIF image and save decoded text
// Description: Generates a PDF417 barcode, saves it as a GIF, reads the barcode from the GIF using BarCodeReader, and writes the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It demonstrates how to load an image (via Aspose.Drawing.Bitmap), configure BarCodeReader for a specific symbology (DecodeType.Pdf417), and extract barcode data. Developers commonly use these APIs to process scanned documents, automate data entry, or integrate barcode scanning into .NET applications.
// Prompt: Create BarCodeReader with Bitmap loaded from GIF, set DecodeType to PDF417, read barcodes, store text file.
// Tags: pdf417, barcode reading, gif, text file, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a PDF417 barcode, reading it from a GIF image, and saving the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates a barcode image, reads it, and writes the decoded text.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated GIF image and the output text file
        string imagePath = Path.Combine(tempFolder, "sample.gif");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a PDF417 barcode and save it as a GIF image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417 Text"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Gif);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the GIF image into a bitmap for processing
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            // Initialize a BarCodeReader configured to decode only PDF417 barcodes
            using (BarCodeReader reader = new BarCodeReader(bitmap, DecodeType.Pdf417))
            {
                // Perform the barcode reading operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // Prepare the lines that will be written to the output text file
                string[] lines = new string[results.Length];
                for (int i = 0; i < results.Length; i++)
                {
                    lines[i] = $"{results[i].CodeTypeName}: {results[i].CodeText}";
                }

                // Write the decoded barcode information to the text file
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Decoded {results.Length} barcode(s). Results saved to: {outputPath}");
            }
        }
    }
}