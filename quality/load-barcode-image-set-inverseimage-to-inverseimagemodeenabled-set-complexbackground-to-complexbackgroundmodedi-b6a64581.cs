// Title: Decode QR barcode with inverse image and complex background settings
// Description: Demonstrates loading a generated QR barcode image, configuring quality settings to enable inverse image detection and disable complex background handling, decoding the barcode, and saving the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and QualitySettings for fine‑tuning image analysis (InverseImageMode and ComplexBackgroundMode). Typical scenarios include processing scanned images with varying lighting or background complexity, where developers need to adjust recognition parameters to improve accuracy.
// Prompt: Load a barcode image, set InverseImage to InverseImageMode.Enabled, set ComplexBackground to ComplexBackgroundMode.Disabled, decode, and save results to a text file.
// Tags: qr, barcode, decode, inverseimage, complexbackground, aspose.barcode, c#, text-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR barcode, configures recognition quality settings,
/// decodes the barcode, and writes the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated image and result file
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the decoding result text file
        string imagePath = Path.Combine(tempFolder, "barcode.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a sample QR barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the barcode reader for QR codes and configure quality settings
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Enable detection of inverse (white‑on‑black) images
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;
            // Disable handling of complex backgrounds to speed up recognition
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Disabled;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the decoding results to a text file
            using (var writer = new StreamWriter(resultPath, false))
            {
                writer.WriteLine($"Barcodes read: {results.Length}");
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user where the results have been saved
        Console.WriteLine($"Decoding completed. Results saved to: {resultPath}");
    }
}