// Title: Decode QR Code from PNG with Complex Background Settings and Save Text
// Description: Demonstrates reading a PNG image containing a QR code using Aspose.BarCode with complex background handling and minimal X-dimension settings, then writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the BarCodeReader class together with QualitySettings to handle challenging image conditions such as complex backgrounds and fine X-dimension control. Typical use cases include scanning QR codes from low‑quality or noisy images and extracting their data for further processing. Developers often need to adjust these settings to improve detection reliability in real‑world applications.
// Prompt: Read a supplied PNG with ComplexBackgroundMode.Enabled, XDimensionMode.UseMinimalXDimension and MinimalXDimension=2, and save decoded text to a local file.
// Tags: qr, barcode, decoding, png, aspose.barcode, qualitysettings, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code from a PNG image using Aspose.BarCode,
/// applies specific quality settings, and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputPath = "input.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify the barcode type to look for (QR code in this case).
        BaseDecodeType decodeType = DecodeType.QR;

        // Initialize the barcode reader with the image file and decode type.
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Enable handling of complex backgrounds.
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

            // Use the minimal X-dimension mode for finer detection.
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;

            // Set the minimal X-dimension value to 2.
            reader.QualitySettings.MinimalXDimension = 2;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded text line to the output file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }
        }

        // Inform the user that the operation completed successfully.
        Console.WriteLine($"Decoded text saved to {outputPath}");
    }
}