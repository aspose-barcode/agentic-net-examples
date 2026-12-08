// Title: Batch barcode generation and recognition using Aspose.BarCode
// Description: Demonstrates how to generate several barcode images, store them in a temporary folder, and then read each image with BarCodeReader to extract barcode data.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes (Code128, QR, DataMatrix) and BarCodeReader for decoding them. Typical scenarios include batch processing of scanned documents, automated inventory checks, and validation of encoded information. Developers often need to loop over files, handle various symbologies, and manage temporary resources, which this sample illustrates.
/// Prompt: Process a batch of image files in a directory by looping BarCodeReader construction for each file path.
/// Tags: barcode generation, barcode recognition, batch processing, code128, qr, datamatrix, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates batch creation of barcode images and subsequent reading of each image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Generates sample barcode images, reads them back, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BatchBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // List to hold the full paths of generated barcode image files
        List<string> barcodeFiles = new List<string>();

        try
        {
            // -------------------------------------------------
            // 1. Generate sample barcode images of different types
            // -------------------------------------------------
            GenerateBarcode(Path.Combine(tempFolder, "code128.png"), EncodeTypes.Code128, "ABC123");
            barcodeFiles.Add(Path.Combine(tempFolder, "code128.png"));

            GenerateBarcode(Path.Combine(tempFolder, "qr.png"), EncodeTypes.QR, "https://example.com");
            barcodeFiles.Add(Path.Combine(tempFolder, "qr.png"));

            GenerateBarcode(Path.Combine(tempFolder, "datamatrix.png"), EncodeTypes.DataMatrix, "DATA12345");
            barcodeFiles.Add(Path.Combine(tempFolder, "datamatrix.png"));

            // -------------------------------------------------
            // 2. Process each barcode image file with BarCodeReader
            // -------------------------------------------------
            foreach (string filePath in barcodeFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"File not found: {filePath}");
                    continue;
                }

                try
                {
                    // Construct a reader for the current file, supporting all barcode types
                    using (BarCodeReader reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                    {
                        BarCodeResult[] results = reader.ReadBarCodes();

                        if (results.Length == 0)
                        {
                            Console.WriteLine($"No barcodes detected in file: {Path.GetFileName(filePath)}");
                        }
                        else
                        {
                            Console.WriteLine($"Barcodes in file: {Path.GetFileName(filePath)}");
                            foreach (BarCodeResult result in results)
                            {
                                Console.WriteLine($"  Type: {result.CodeTypeName}, Text: {result.CodeText}");
                            }
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    // Handles image loading failures (e.g., unsupported format)
                    Console.WriteLine($"Failed to load image '{Path.GetFileName(filePath)}': {ex.Message}");
                }
                catch (Exception ex)
                {
                    // General exception handling for unexpected errors
                    Console.WriteLine($"Error processing '{Path.GetFileName(filePath)}': {ex.Message}");
                }
            }
        }
        finally
        {
            // -------------------------------------------------
            // 3. Clean up generated files and temporary folder
            // -------------------------------------------------
            try
            {
                foreach (string file in barcodeFiles)
                {
                    if (File.Exists(file))
                    {
                        File.Delete(file);
                    }
                }

                if (Directory.Exists(tempFolder))
                {
                    Directory.Delete(tempFolder, true);
                }
            }
            catch
            {
                // Suppress any cleanup exceptions to avoid breaking the sample flow
            }
        }
    }

    /// <summary>
    /// Generates a barcode image using the specified encoding type and text, then saves it as PNG.
    /// </summary>
    /// <param name="filePath">Full path where the image will be saved.</param>
    /// <param name="encodeType">The barcode symbology to use.</param>
    /// <param name="codeText">The text or data to encode in the barcode.</param>
    static void GenerateBarcode(string filePath, BaseEncodeType encodeType, string codeText)
    {
        // Initialize the generator with the desired symbology and content
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Save the generated barcode as a PNG image
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
    }
}