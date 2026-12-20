// Title: Decode QR barcode with inverse image and high quality settings
// Description: Demonstrates loading a generated QR barcode image, enabling inverse image detection, setting high barcode quality, decoding it, and writing the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure QualitySettings such as InverseImageMode and BarcodeQualityMode for optimal decoding. It uses BarCodeReader, BarcodeGenerator, and related classes, which developers commonly employ when processing scanned images, improving read accuracy for low‑contrast or inverted barcodes, and exporting decoded data.
// Prompt: Load a barcode image, set InverseImage to InverseImageMode.Enabled, set BarcodeQuality to High, decode, and save results to a text file.
// Tags: qr, barcode, decoding, inverseimage, highquality, aspose.barcode, csharp, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, decoding with inverse image detection and high quality, and saving results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// Generates a QR barcode, decodes it with specific quality settings, and writes the decoded data to a text file.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary directory for generated files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "barcode.png");
        string resultPath = Path.Combine(tempDir, "decode_result.txt");

        // Generate a simple QR barcode image and save it to the temporary folder
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Read and decode the barcode with required quality settings
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Enable detection of inverse (negative) images
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;
            // Set the decoding quality to high for better accuracy
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result to the output text file
            using (var writer = new StreamWriter(resultPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Output the location of the result file for the user
        Console.WriteLine("Decoding completed. Results saved to:");
        Console.WriteLine(resultPath);
    }
}