// Title: Generate QR barcode using XML configuration for reproducible output
// Description: Demonstrates creating a QR barcode, exporting its settings to XML, and re‑creating the same barcode from that XML file.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category. It shows how to use BarcodeGenerator, its Parameters, ExportToXml, and ImportFromXml methods to persist and reuse barcode settings. Typical use cases include automated testing, batch processing, and ensuring consistent barcode appearance across environments. Developers often need to save configurations for reproducibility and later regeneration without hard‑coding parameters.
// Prompt: Convert an existing barcode image generation workflow to use saved XML configurations for reproducible output.
// Tags: qr, barcode, xml, configuration, export, import, generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, configuration export to XML, and re‑generation from the saved XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a QR barcode, saves its configuration, and regenerates the barcode from that configuration.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working directory for all output files.
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the original barcode image, the XML configuration, and the barcode generated from XML.
        string configPath = Path.Combine(workDir, "barcodeConfig.xml");
        string originalPath = Path.Combine(workDir, "barcodeOriginal.png");
        string loadedPath = Path.Combine(workDir, "barcodeLoaded.png");

        // --------------------------------------------------------------------
        // Generate a QR barcode, customize its appearance, save the image,
        // and export the generator's configuration to an XML file.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;   // Set module size.
            generator.Parameters.Barcode.BarColor = Color.Black; // Set barcode color.
            generator.Parameters.BackColor = Color.White;        // Set background color.

            // Save the barcode image in PNG format.
            generator.Save(originalPath, BarCodeImageFormat.Png);

            // Export the current generator settings to XML for later reuse.
            generator.ExportToXml(configPath);
        }

        // --------------------------------------------------------------------
        // Import the previously saved XML configuration and generate the same barcode again.
        // --------------------------------------------------------------------
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(configPath))
        {
            // Save the barcode generated from the imported configuration.
            importedGenerator.Save(loadedPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files.
        Console.WriteLine("Original barcode saved to: " + originalPath);
        Console.WriteLine("Configuration XML saved to: " + configPath);
        Console.WriteLine("Barcode generated from XML saved to: " + loadedPath);
    }
}