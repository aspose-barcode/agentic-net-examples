// Title: Read PDF417 Barcode from GIF and Save Results to Text File
// Description: Demonstrates how to generate a PDF417 barcode, save it as a GIF, read it back using BarCodeReader, and write the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes, BarCodeReader with a specific DecodeType to recognize them, and common file I/O for result handling. Developers working with barcode creation, scanning, or batch processing often need to generate images, decode specific symbologies, and persist results for further analysis.
// Prompt: Create BarCodeReader with GIF file, set DecodeType to PDF417, invoke ReadBarCodes, iterate FoundBarCodes, write text file.
// Tags: pdf417, barcode, generation, recognition, gif, text file, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a PDF417 barcode, reads it from a GIF file,
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, recognition, and result output.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the barcode image and result file
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated GIF image and the text file containing results
        string barcodePath = Path.Combine(tempFolder, "sample.gif");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a PDF417 barcode with sample text and save it as a GIF image
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417 Text"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Gif);
        }

        // Verify that the barcode image was successfully created before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Initialize BarCodeReader for the GIF file, restricting decoding to PDF417 symbology
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Pdf417))
        {
            // Perform the recognition operation and retrieve all detected barcodes
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Prepare an array of strings to hold formatted detection results
            var lines = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                BarCodeResult result = results[i];
                lines[i] = $"{result.CodeTypeName}: {result.CodeText}";
                Console.WriteLine(lines[i]); // Output each result to the console
            }

            // Write all detection results to the designated text file
            File.WriteAllLines(resultPath, lines);
            Console.WriteLine("Results written to: " + resultPath);
        }
    }
}