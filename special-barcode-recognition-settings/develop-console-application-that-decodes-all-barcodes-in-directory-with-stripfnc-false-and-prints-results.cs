// Title: Decode Multiple Barcodes from Images with StripFNC Disabled
// Description: Demonstrates how to generate sample barcode images, decode all supported barcode types in a directory, and print the results while keeping FNC characters intact.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showing how to use BarCodeReader with DecodeType.AllSupportedTypes and configure BarcodeSettings.StripFNC. Typical use cases include batch processing of scanned documents or image folders where developers need to extract barcode data without stripping function characters. The example highlights key classes such as BarcodeGenerator, BarCodeReader, BarCodeResult, and BarcodeSettings, useful for developers implementing bulk barcode decoding in console or service applications.
// Prompt: Develop a console application that decodes all barcodes in a directory with StripFNC false and prints results.
// Tags: barcode, decoding, batch, stripfnc, console, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates batch generation and decoding of various barcode types with StripFNC disabled.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, decodes them, and outputs results to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BatchDecode_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // List to hold the full paths of generated barcode image files
        List<string> barcodeFiles = new List<string>();

        // Generate sample barcodes of different symbologies and add their paths to the list
        GenerateBarcode(EncodeTypes.Code128, "ABC123", Path.Combine(tempFolder, "code128.png"), barcodeFiles);
        GenerateBarcode(EncodeTypes.QR, "https://example.com", Path.Combine(tempFolder, "qr.png"), barcodeFiles);
        GenerateBarcode(EncodeTypes.DataMatrix, "DataMatrixSample", Path.Combine(tempFolder, "datamatrix.png"), barcodeFiles);
        GenerateBarcode(EncodeTypes.Pdf417, "Pdf417Sample", Path.Combine(tempFolder, "pdf417.png"), barcodeFiles);
        GenerateBarcode(EncodeTypes.Aztec, "AztecSample", Path.Combine(tempFolder, "aztec.png"), barcodeFiles);

        Console.WriteLine("Decoding barcodes with StripFNC = false:");

        // Iterate over each generated image and attempt to decode all supported barcode types
        foreach (string filePath in barcodeFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            try
            {
                // Initialize the reader for the current image, allowing all supported barcode types
                using (BarCodeReader reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                {
                    // Ensure that function characters (FNC) are retained during decoding
                    reader.BarcodeSettings.StripFNC = false;

                    // Perform the decoding operation
                    BarCodeResult[] results = reader.ReadBarCodes();

                    if (results.Length == 0)
                    {
                        Console.WriteLine($"No barcodes detected in {Path.GetFileName(filePath)}");
                    }
                    else
                    {
                        // Output each detected barcode's type and text
                        foreach (BarCodeResult result in results)
                        {
                            Console.WriteLine($"File: {Path.GetFileName(filePath)}");
                            Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                            Console.WriteLine($"  CodeText: {result.CodeText}");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handle cases where the image cannot be loaded or is invalid
                Console.WriteLine($"Failed to load image '{filePath}': {ex.Message}");
            }
        }

        // Cleanup: delete the temporary folder and all its contents
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // If deletion fails (e.g., files still in use), ignore – the OS will clean up temp files later.
        }
    }

    /// <summary>
    /// Generates a barcode image using the specified symbology and text, saves it to disk, and records the file path.
    /// </summary>
    /// <param name="encodeType">The barcode symbology to use.</param>
    /// <param name="codeText">The data to encode in the barcode.</param>
    /// <param name="outputPath">Full file path where the image will be saved.</param>
    /// <param name="fileList">Collection to which the generated file path will be added.</param>
    static void GenerateBarcode(BaseEncodeType encodeType, string codeText, string outputPath, List<string> fileList)
    {
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set a modest X-dimension for better readability in the generated PNG
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Record the generated file path for later decoding
        fileList.Add(outputPath);
    }
}