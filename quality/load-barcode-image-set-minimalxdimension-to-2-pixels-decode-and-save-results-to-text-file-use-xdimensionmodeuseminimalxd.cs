// Title: Decode Barcode with Minimal X Dimension and Save Results
// Description: Loads a generated barcode image, configures the reader to use a minimal X dimension of 2 pixels, decodes the barcode, and writes the decoding information to a text file.
// Category-Description: This example demonstrates Aspose.BarCode's barcode recognition capabilities, focusing on the XDimensionMode settings. It shows how to adjust the MinimalXDimension property to improve detection of small‑sized barcodes using the BarCodeReader class. Developers working with barcode scanning, image preprocessing, or quality tuning will find this pattern useful when handling various symbologies and image conditions.
// Prompt: Load a barcode image, set MinimalXDimension to 2 pixels, decode, and save results to a text file. Use XDimensionMode.UseMinimalXDimension.
// Tags: barcode, decoding, minimalxdimension, textoutput, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, configuring minimal X dimension for decoding,
/// and writing the decoding results to a text file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with specific X‑dimension settings,
    /// and saves the decoded information to a file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the result text file
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the barcode reader with all supported decode types
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Configure the reader to use the minimal X dimension mode
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            // Set the minimal X dimension to 2 pixels
            reader.QualitySettings.MinimalXDimension = 2f;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the decoding results to the specified text file
            using (var writer = new StreamWriter(resultPath, false))
            {
                if (results.Length == 0)
                {
                    writer.WriteLine("No barcodes detected.");
                }
                else
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"Type: {result.CodeTypeName}");
                        writer.WriteLine($"Text: {result.CodeText}");
                        writer.WriteLine($"Quality: {result.ReadingQuality}");
                        writer.WriteLine();
                    }
                }
            }
        }

        // Inform the user that the process has completed
        Console.WriteLine($"Decoding completed. Results saved to: {resultPath}");
    }
}