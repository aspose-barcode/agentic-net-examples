// Title: Read PDF417 Barcode from GIF and Save Result to Text File
// Description: Demonstrates how to generate a PDF417 barcode, save it as a GIF, read it using BarCodeReader, and write the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create a PDF417 barcode, BarCodeReader with a specific DecodeType to recognize barcodes in an image, and standard .NET I/O to store results. Developers working with barcode scanning, image formats, or data extraction can use these APIs to automate barcode processing pipelines.
// Prompt: Use BarCodeReader with GIF file, set DecodeType to PDF417, read barcodes, store text file.
// Tags: pdf417, barcode, generation, recognition, gif, text file, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a PDF417 barcode, saves it as a GIF,
/// reads the barcode from the GIF file, and writes the decoded result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempFolder, "sample.gif");
        string outputPath = Path.Combine(tempFolder, "result.txt");

        // -------------------- Barcode Generation --------------------
        // Prepare the data to encode in the PDF417 barcode
        string codeText = "Sample PDF417 Text";

        // Generate a PDF417 barcode and save it as a GIF image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
        {
            generator.Save(imagePath, BarCodeImageFormat.Gif);
        }

        // Verify that the image file was created successfully before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image file not found: " + imagePath);
            return;
        }

        // -------------------- Barcode Reading --------------------
        // Initialize the reader for the GIF file, restricting decoding to PDF417 symbology
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Pdf417))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the decoding results to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                if (results.Length == 0)
                {
                    writer.WriteLine("No barcodes found.");
                }
                else
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }
            }
        }

        // -------------------- Completion Output --------------------
        Console.WriteLine("Processing completed.");
        Console.WriteLine("Barcode image: " + imagePath);
        Console.WriteLine("Result text file: " + outputPath);
    }
}