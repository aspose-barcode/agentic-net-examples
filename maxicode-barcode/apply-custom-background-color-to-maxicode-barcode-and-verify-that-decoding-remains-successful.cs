// Title: Custom Background Color for MaxiCode Barcode with Decoding Verification
// Description: Demonstrates how to set a custom background color on a MaxiCode barcode, save it as PNG, and confirm that the barcode can still be decoded correctly.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to customize the visual appearance of a MaxiCode symbology using the BarcodeGenerator class, adjust colors via Parameters, and then use BarCodeReader to decode the image. Developers working with barcode styling, color customization, and validation of generated barcodes can refer to this pattern for other symbologies and output formats.
// Prompt: Apply a custom background color to a MaxiCode barcode and verify that decoding remains successful.
// Tags: maxicode, barcode generation, barcode recognition, background color, color customization, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates applying a custom background color to a MaxiCode barcode and verifying successful decoding.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a MaxiCode barcode with a custom background, saves it, and validates decoding.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "MaxiCodeSample.png");

        // Create a MaxiCode barcode generator with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
        {
            // Set the foreground (bars) color to blue.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;

            // Apply a custom light green background color.
            generator.Parameters.BackColor = Aspose.Drawing.Color.LightGreen;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Initialize a barcode reader for the saved image, specifying MaxiCode as the decode type.
        using (var reader = new BarCodeReader(outputPath, DecodeType.MaxiCode))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Determine if decoding succeeded (at least one result with non‑empty text).
            bool success = results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);

            // Output the decoding result to the console.
            Console.WriteLine($"Decoding {(success ? "succeeded" : "failed")}.");
            if (success)
            {
                Console.WriteLine($"Decoded text: {results[0].CodeText}");
            }
        }
    }
}