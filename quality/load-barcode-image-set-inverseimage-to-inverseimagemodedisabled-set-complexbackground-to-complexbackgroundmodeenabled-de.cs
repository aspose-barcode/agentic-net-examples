// Title: Decode QR Barcode with Inverse Image Disabled and Complex Background Enabled
// Description: This example loads a generated QR barcode image, configures the reader to ignore inverse images and handle complex backgrounds, decodes the barcode, and writes the results to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition with custom QualitySettings. The example uses BarcodeGenerator to create a QR code, BarCodeReader with InverseImageMode and ComplexBackgroundMode adjustments, and StreamWriter to persist results. Ideal for developers needing robust decoding in challenging image conditions such as inverted colors or noisy backgrounds.
// Prompt: Load a barcode image, set InverseImage to InverseImageMode.Disabled, set ComplexBackground to ComplexBackgroundMode.Enabled, decode, and save results to a text file.
// Tags: qr, barcode, decode, text file, aspose.barcode, qualitysettings, inverseimage, complexbackground

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, configuring quality settings, decoding, and saving results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, reads it with specific quality settings, and writes decoding results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the result text file
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a sample QR barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found: " + imagePath);
            return;
        }

        // Initialize the barcode reader with the image and specify QR decoding
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Configure quality settings: disable inverse image handling and enable complex background processing
            reader.QualitySettings.InverseImage = InverseImageMode.Disabled;
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write decoding results to a text file
            using (var writer = new StreamWriter(resultPath, false))
            {
                writer.WriteLine($"Barcodes read: {results.Length}");
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that decoding is complete and where the results are stored
        Console.WriteLine("Decoding completed. Results saved to: " + resultPath);
    }
}