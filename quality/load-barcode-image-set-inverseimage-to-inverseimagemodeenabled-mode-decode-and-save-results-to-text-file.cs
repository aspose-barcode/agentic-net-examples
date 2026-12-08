// Title: Decode Barcode Image with Inverse Image Mode and Save Results
// Description: Loads a barcode image, enables inverse image processing, decodes any barcodes present, and writes the decoded data to a text file.
// Category-Description: This example demonstrates the Aspose.BarCode reading API, specifically using BarCodeReader with QualitySettings.InverseImage to handle images where the barcode colors are inverted. Typical scenarios include scanning barcodes printed on dark backgrounds or captured with negative imaging. Developers working with barcode recognition often need to toggle inverse image mode, iterate over detected results, and export them for further processing.
// Prompt: Load a barcode image, set InverseImage to InverseImageMode.Enabled mode, decode, and save results to a text file.
// Tags: barcode, decoding, inverseimage, textoutput, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates loading a barcode image, enabling inverse image processing,
/// decoding the barcode(s), and writing the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the decode operation and persists results.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths.
        string inputImagePath = "barcode.png";
        string outputTextPath = "decoded_results.txt";

        // Verify that the input image exists before proceeding.
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Open the image file as a read‑only stream.
        using (FileStream imageStream = new FileStream(inputImagePath, FileMode.Open, FileAccess.Read))
        {
            // Initialize the barcode reader with the image stream.
            using (BarCodeReader reader = new BarCodeReader(imageStream))
            {
                // Enable inverse image mode to correctly read barcodes on dark backgrounds.
                reader.QualitySettings.InverseImage = InverseImageMode.Enabled;

                // Perform the decoding operation; may return multiple results.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write decoding results to the specified text file.
                using (StreamWriter writer = new StreamWriter(outputTextPath, false))
                {
                    if (results.Length == 0)
                    {
                        // No barcodes detected – inform both console and file.
                        writer.WriteLine("No barcodes were detected.");
                        Console.WriteLine("No barcodes were detected.");
                    }
                    else
                    {
                        // Iterate through each detected barcode and output its type and value.
                        foreach (BarCodeResult result in results)
                        {
                            string line = $"{result.CodeTypeName}:{result.CodeText}";
                            writer.WriteLine(line);
                            Console.WriteLine(line);
                        }
                    }
                }
            }
        }

        // Indicate completion and location of the output file.
        Console.WriteLine($"Decoding completed. Results saved to: {outputTextPath}");
    }
}