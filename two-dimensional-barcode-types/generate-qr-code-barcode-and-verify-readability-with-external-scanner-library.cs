// Title: Generate QR Code and Verify Readability with Aspose.BarCode
// Description: Demonstrates generating a QR Code barcode using Aspose.BarCode and then reading it back to confirm the encoded text matches the original.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create a QR Code image and BarCodeReader to decode the image. Developers working with barcode creation, QR Code encoding, or validation of generated barcodes commonly use these APIs to ensure data integrity across systems.
// Prompt: Generate a QR Code barcode and verify readability with external scanner library.
// Tags: qr code, barcode generation, barcode recognition, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR Code barcode, saves it as PNG, and verifies its readability using Aspose.BarCode's recognition engine.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR Code, reads it back, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Define the text to encode and create a unique temporary directory.
        string codeText = "Hello Aspose QR";
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "qr.png");

        // Generate QR Code with specific parameters.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 8;                     // Set module size.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;          // Use ECI encoding mode.
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;        // Specify UTF-8 character set.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;      // High error correction level.
            generator.Save(barcodePath, BarCodeImageFormat.Png);                    // Save as PNG.
        }

        Console.WriteLine($"QR Code saved to: {barcodePath}");

        // Verify that the barcode file exists before attempting to read it.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Generated barcode file not found.");
            return;
        }

        // Initialize the reader for QR Code decoding.
        BaseDecodeType decodeType = DecodeType.QR;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            try
            {
                // Attempt to read barcodes from the image.
                var results = reader.ReadBarCodes();

                // Check if a result was returned and if the decoded text matches the original.
                if (results != null && results.Length > 0 && results[0].CodeText == codeText)
                {
                    Console.WriteLine("Barcode read successfully and matches original text.");
                }
                else
                {
                    Console.WriteLine("Barcode read failed or content does not match.");
                }
            }
            catch (ArgumentException ex)
            {
                // Handle potential errors from the reader (e.g., unsupported format).
                Console.WriteLine($"Error reading barcode: {ex.Message}");
            }
        }

        // Optional cleanup of the temporary directory.
        try
        {
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Suppress any exceptions during cleanup to avoid interrupting the flow.
        }
    }
}