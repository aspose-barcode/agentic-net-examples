// Title: Restore BarcodeGenerator from XML using ImportFromXml
// Description: Demonstrates how to export a BarcodeGenerator's configuration to XML stored in a MemoryStream and then recreate the generator from that XML.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration management category. It showcases the use of BarcodeGenerator, its Parameters, and the ExportToXml / ImportFromXml APIs to persist and restore barcode settings. Typical scenarios include saving barcode configurations for later reuse, transferring settings between services, or version‑controlling barcode definitions. Developers working with barcode creation, customization, and state persistence will find these patterns useful.
// Prompt: Restore a BarcodeGenerator instance from XML data stored in a MemoryStream via ImportFromXml(Stream).
// Tags: barcode, symbology, import, export, xml, memorystream, aspose.barcode, generation, qr, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR barcode, exports its configuration to XML,
/// and restores a new BarcodeGenerator instance from that XML data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode, saves it, exports its state,
    /// restores a new generator from the exported XML, and saves the restored image.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for output files
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeGenDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the original and restored barcode images
        string originalPath = Path.Combine(outputDir, "original.png");
        string restoredPath = Path.Combine(outputDir, "restored.png");

        // Generate a QR barcode, configure it, and save the original image
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample Text"))
        {
            // Example configuration: set the X-dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the original barcode image to PNG format
            generator.Save(originalPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Original barcode saved to: {originalPath}");

            // Export the generator's state to a MemoryStream as XML
            using (var ms = new MemoryStream())
            {
                generator.ExportToXml(ms);
                ms.Position = 0; // Reset stream position for reading

                // Import a new BarcodeGenerator instance from the XML stream
                var restoredGenerator = BarcodeGenerator.ImportFromXml(ms);

                // Save the restored barcode image to verify successful import
                restoredGenerator.Save(restoredPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Restored barcode saved to: {restoredPath}");
            }
        }

        Console.WriteLine("Process completed.");
    }
}