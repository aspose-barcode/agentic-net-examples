// Title: DataMatrix Barcode Generation and Recognition Example
// Description: Demonstrates generating a DataMatrix barcode image, saving it to a temporary file, and then reading it back using BarCodeReader with DecodeType set to DataMatrix.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to encode data into a DataMatrix symbology and BarCodeReader to decode it. Developers working with barcode automation often need to create barcodes for labeling, inventory, or tracking and subsequently verify or extract the encoded information. The key API classes illustrated are BarcodeGenerator, BarCodeReader, EncodeTypes, DecodeType, and BarCodeResult, which are common in scenarios such as batch processing, document scanning, and quality control.
/// Prompt: Set BarCodeReader.DecodeType to DecodeType.DataMatrix before invoking the Read method on the image.
// Tags: datamatrix, barcode generation, barcode recognition, decode type, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates creating a DataMatrix barcode, saving it, and reading it using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a DataMatrix barcode, reads it, and outputs the result.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder and file path for the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "datamatrix.png");

        // Generate a DataMatrix barcode image with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Set DecodeType to DataMatrix and read the barcode from the image file
        BaseDecodeType decodeType = DecodeType.DataMatrix;
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Output the decoding results
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"Detected Type: {result.CodeTypeName}");
                    Console.WriteLine($"Decoded Text: {result.CodeText}");
                }
            }
        }

        // Clean up temporary files and folder
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}