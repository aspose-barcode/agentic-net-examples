// Title: Serialize QR BarcodeGenerator to XML MemoryStream and Reimport
// Description: Demonstrates exporting a QR Code generator's configuration to an XML MemoryStream, then importing it to create a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category. It showcases the use of BarcodeGenerator, its ExportToXml and ImportFromXml methods, and typical workflows where barcode settings need to be persisted or transferred between systems. Developers often need to save generator state for later reuse, configuration sharing, or batch processing scenarios.
// Prompt: Serialize a QR BarcodeGenerator state into an XML MemoryStream for later import.
// Tags: qr, barcode, serialization, xml, memorystream, aspose.barcode, generation, import, export, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that serializes a QR <see cref="BarcodeGenerator"/> to an XML
/// <see cref="MemoryStream"/> and then reimports it to generate a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a QR barcode, exports its state to XML,
    /// reimports the state, and saves the resulting image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "qr_from_import.png");

        // Initialize a QR barcode generator with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Adjust the X-dimension (module size) of the QR code.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Export the generator's configuration to an in‑memory XML stream.
            using (MemoryStream ms = new MemoryStream())
            {
                generator.ExportToXml(ms);
                ms.Position = 0; // Reset stream position for reading.

                // Import a new generator instance from the XML stream.
                using (BarcodeGenerator importedGen = BarcodeGenerator.ImportFromXml(ms))
                {
                    // Save the barcode image generated from the imported configuration.
                    importedGen.Save(outputPath, BarCodeImageFormat.Png);
                }
            }
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"QR barcode generated and saved to: {outputPath}");
    }
}