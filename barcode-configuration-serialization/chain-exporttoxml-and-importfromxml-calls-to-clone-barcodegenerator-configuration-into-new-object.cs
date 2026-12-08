// Title: Clone BarcodeGenerator configuration using ExportToXml and ImportFromXml
// Description: Demonstrates how to export a BarcodeGenerator's settings to XML, then import them into a new generator to clone the configuration, and save both original and cloned barcodes as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, illustrating how to use the ExportToXml and ImportFromXml API methods to persist and duplicate barcode generator settings. Developers working with barcode generation often need to reuse or transfer configurations across sessions or applications; the BarcodeGenerator class together with its Parameters property and the XML serialization methods provide a convenient way to achieve this.
// Prompt: Chain ExportToXml and ImportFromXml calls to clone a BarcodeGenerator configuration into a new object.
// Tags: barcode, cloning, exporttoxml, importfromxml, qrcode, png, aspose.barcode, configuration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates cloning a BarcodeGenerator configuration via XML serialization.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a QR code, clones its configuration, and saves both images.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeCloneDemo");
        Directory.CreateDirectory(outputDir);

        // Paths for the original and cloned barcode images.
        string originalPath = Path.Combine(outputDir, "original.png");
        string clonedPath = Path.Combine(outputDir, "cloned.png");

        // Create the original barcode generator with QR symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Configure visual appearance.
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Export the generator's configuration to an in‑memory XML stream.
            using (var ms = new MemoryStream())
            {
                generator.ExportToXml(ms);
                ms.Position = 0; // Reset stream position for reading.

                // Import the XML into a new generator, effectively cloning the configuration.
                using (var clonedGenerator = BarcodeGenerator.ImportFromXml(ms))
                {
                    // Save both the original and cloned barcodes as PNG files.
                    generator.Save(originalPath, BarCodeImageFormat.Png);
                    clonedGenerator.Save(clonedPath, BarCodeImageFormat.Png);
                }
            }
        }

        // Output the locations of the saved images.
        Console.WriteLine($"Original barcode saved to: {originalPath}");
        Console.WriteLine($"Cloned barcode saved to: {clonedPath}");
    }
}