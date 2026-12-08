// Title: Decode DataMatrix barcode from BMP and save results to text file
// Description: This example loads a BMP image, scans it for DataMatrix barcodes using Aspose.BarCode, and writes the decoded strings to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition for DataMatrix symbology. Shows how to use BarCodeReader with DecodeType.DataMatrix, generate a sample barcode, and export decoded data. Useful for developers needing to read DataMatrix codes from images and persist results, covering common API classes like BarcodeGenerator, BarCodeReader, and BarCodeResult.
// Prompt: Load a BMP file, use DecodeType.DataMatrix scan set, read DataMatrix symbols, and save decoded strings to datamatrix.txt.
// Tags: datamatrix, barcode, decoding, bmp, file-io, aspose.barcode, c#

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates loading a BMP image, decoding DataMatrix barcodes, and saving the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample BMP if needed, reads DataMatrix symbols, and writes decoded texts to a file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the sample image and output file
        string tempFolder = Path.Combine(Path.GetTempPath(), "DataMatrixDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the input BMP image and the output text file
        string imagePath = Path.Combine(tempFolder, "sample.bmp");
        string outputPath = Path.Combine(tempFolder, "datamatrix.txt");

        // Generate a sample DataMatrix barcode and save it as BMP if the file does not already exist
        if (!File.Exists(imagePath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 8; // Set module size for better readability
                generator.Save(imagePath, BarCodeImageFormat.Bmp);
            }
        }

        // List to hold decoded barcode texts
        List<string> decodedTexts = new List<string>();

        // Read DataMatrix symbols from the BMP file using the DataMatrix decode set
        if (File.Exists(imagePath))
        {
            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    decodedTexts.Add(result.CodeText);
                }
            }
        }
        else
        {
            Console.WriteLine($"Image file not found: {imagePath}");
        }

        // Save the decoded strings to the output text file
        try
        {
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded texts saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}