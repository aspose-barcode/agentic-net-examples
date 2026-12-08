// Title: Decode a Barcode Image with Incorrect Barcode Detection Disabled and Save Results
// Description: This example loads a generated barcode image, disables the AllowIncorrectBarcodes quality setting, decodes all supported symbologies, and writes the decoded values to a text file.
// Category-Description: Demonstrates core Aspose.BarCode operations such as barcode generation (BarcodeGenerator), recognition (BarCodeReader), and quality configuration (QualitySettings). Typical use cases include validating barcode integrity, extracting data from images, and persisting results for downstream processing. Developers working with barcode scanning, inventory systems, or document automation frequently need to control tolerance settings and export decoded information.
// Prompt: Load a barcode image, disable AllowIncorrectBarcodes, decode, and save results to a text file.
// Tags: barcode, decoding, allowincorrectbarcodes, text output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, disabling incorrect barcode detection,
/// decoding it, and saving the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// Generates a barcode, reads it with strict validation, and writes results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the output text file
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string resultPath = Path.Combine(tempFolder, "results.txt");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the barcode reader for all supported symbologies
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Disable tolerance for incorrectly formed barcodes
            reader.QualitySettings.AllowIncorrectBarcodes = false;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare the output lines in "Symbology:Value" format
            var lines = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                lines[i] = $"{results[i].CodeTypeName}:{results[i].CodeText}";
            }

            // Write the decoded results to the text file
            File.WriteAllLines(resultPath, lines);

            // Optional console output for verification
            Console.WriteLine($"Barcodes read: {results.Length}");
            foreach (var line in lines)
            {
                Console.WriteLine(line);
            }
        }

        // Inform the user where the results have been saved
        Console.WriteLine($"Results saved to: {resultPath}");
    }
}