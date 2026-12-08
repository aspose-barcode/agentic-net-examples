// Title: QR Code Generation and Detailed Decoding Log
// Description: Demonstrates generating a QR barcode image, saving it to a temporary folder, and reading it back while logging comprehensive decoding information for troubleshooting.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, covering typical scenarios such as temporary file handling, image format selection, and extracting extended QR code metadata. Developers working with barcode automation, validation, or diagnostics often need to log detailed decoding fields to troubleshoot scanning issues.
// Prompt: Log detailed decoding information, including field names and values, to assist troubleshooting.
// Tags: qr, barcode generation, barcode recognition, decoding details, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates a QR barcode, saves it to a temporary location, and reads it back while outputting detailed decoding information.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode creation, verification, decoding, and cleanup.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated QR barcode image
        string barcodePath = Path.Combine(tempFolder, "qr.png");

        // Generate a QR barcode with specific visual parameters and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Test123"))
        {
            generator.Parameters.Barcode.XDimension.Point = 2f;      // Set module size
            generator.Parameters.Barcode.BarColor = Color.Black;   // Set barcode color
            generator.Parameters.BackColor = Color.White;          // Set background color
            generator.Save(barcodePath, BarCodeImageFormat.Png);   // Save image to file
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Initialize a reader that can decode all supported barcode types
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Iterate through each detected barcode and log detailed information
            foreach (var result in results)
            {
                Console.WriteLine("=== Decoding Details ===");
                Console.WriteLine($"Code Type   : {result.CodeTypeName}");
                Console.WriteLine($"Code Text   : {result.CodeText}");
                Console.WriteLine($"Quality     : {result.ReadingQuality}");

                // Log the geometric region of the barcode within the image
                var bounds = result.Region.Rectangle;
                Console.WriteLine($"Region X    : {bounds.X}");
                Console.WriteLine($"Region Y    : {bounds.Y}");
                Console.WriteLine($"Region W    : {bounds.Width}");
                Console.WriteLine($"Region H    : {bounds.Height}");
                Console.WriteLine($"Angle       : {result.Region.Angle}");

                // If extended QR metadata is available, log additional QR-specific fields
                if (result.Extended != null && result.Extended.QR != null)
                {
                    var qrExt = result.Extended.QR;
                    Console.WriteLine($"QR Version  : {qrExt.Version}");
                    Console.WriteLine($"QR SA Total : {qrExt.StructuredAppendModeBarCodesQuantity}");
                    Console.WriteLine($"QR SA Index : {qrExt.StructuredAppendModeBarCodeIndex}");
                    Console.WriteLine($"QR SA Parity: {qrExt.StructuredAppendModeParityData}");
                }

                Console.WriteLine(); // Blank line for readability between results
            }
        }

        // Clean up temporary files and folder (optional)
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress any errors during cleanup to avoid interrupting the demo flow
        }
    }
}