// Title: Generate QR Code and Verify QR Specification Version
// Description: Demonstrates how to create a QR Code barcode with a specific QR version, save it to a stream, and validate that the generated code matches the requested version.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows usage of BarcodeGenerator for QR encoding, setting QR version via Parameters.Barcode.QR.Version, and BarCodeReader for decoding QR codes. Developers often need to control QR version for data capacity and error correction, and verify the output using the recognition API.
/// Prompt: Generate QR Code barcode and validate that generated code complies with QR specification version.
/// Tags: qr code, generation, validation, version, aspose.barcode, barcodegenerator, barcodereader, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates QR Code generation with a specific version and validation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code, saves it as PNG, reads it back, and checks the QR version.
    /// </summary>
    static void Main()
    {
        // Text to encode in the QR Code.
        string codeText = "Hello QR";

        // Desired QR version (controls data capacity and module size).
        QRVersion desiredVersion = QRVersion.Version05;

        // Create a QR Code generator with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set the size of a single module (pixel) in the QR matrix.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Apply the desired QR version to the generator.
            generator.Parameters.Barcode.QR.Version = desiredVersion;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for reading.

                // Initialize a QR Code reader to decode the barcode from the stream.
                using (var reader = new BarCodeReader(ms, DecodeType.QR))
                {
                    bool validationPassed = false;

                    // Iterate through detected barcodes (expecting a single QR Code).
                    foreach (var result in reader.ReadBarCodes())
                    {
                        if (result.CodeTypeName == "QR")
                        {
                            // Retrieve the QR version detected by the reader.
                            QRVersion detectedVersion = result.Extended.QR.Version;
                            Console.WriteLine($"Detected QR version: {detectedVersion}");

                            // Compare detected version with the desired version.
                            validationPassed = detectedVersion == desiredVersion;
                            break;
                        }
                    }

                    // Output validation result.
                    Console.WriteLine(validationPassed
                        ? "Validation succeeded: generated QR version matches detected version."
                        : "Validation failed: version mismatch or QR not detected.");
                }
            }
        }
    }
}