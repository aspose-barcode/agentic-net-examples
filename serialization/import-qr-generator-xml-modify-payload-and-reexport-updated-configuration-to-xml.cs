// Title: Import QR Generator XML, Modify Payload, and Export Updated Configuration
// Description: Demonstrates how to generate a QR code, export its configuration to XML, import the XML, change the payload, and re‑export the updated configuration.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category. It shows how to use BarcodeGenerator, ExportToXml, and ImportFromXml to persist and modify barcode settings. Typical use cases include batch updating barcode data, migrating configurations, or automating QR code generation pipelines. Developers often need to read/write XML configurations to adjust symbology parameters without recreating generators from scratch.
// Prompt: Import QR generator XML, modify payload, and re-export the updated configuration to XML.
// Tags: qr,xml,configuration,import,export,barcode,aspose.barcode,generation

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code, exports its configuration to XML,
/// imports the configuration, modifies the payload, and re‑exports the updated configuration.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the QR code generation, XML export/import,
    /// payload modification, and final export steps.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Set up a temporary working directory for all generated files.
        // --------------------------------------------------------------------
        string workDir = Path.Combine(Path.GetTempPath(), "QrXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for original and updated XML configurations and images.
        string originalXmlPath = Path.Combine(workDir, "qr_original.xml");
        string updatedXmlPath = Path.Combine(workDir, "qr_updated.xml");
        string originalImagePath = Path.Combine(workDir, "qr_original.png");
        string updatedImagePath = Path.Combine(workDir, "qr_updated.png");

        // --------------------------------------------------------------------
        // Create the initial QR barcode, save its image, and export its configuration to XML.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "InitialPayload"))
        {
            // Set the module size (X dimension) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the QR code as a PNG image.
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // Export the generator's configuration to an XML file.
            generator.ExportToXml(originalXmlPath);
        }

        // --------------------------------------------------------------------
        // Import the previously saved XML configuration, modify the payload,
        // then save the updated image and export the new configuration.
        // --------------------------------------------------------------------
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(originalXmlPath))
        {
            // Change the encoded text to a new payload using UTF‑8 encoding.
            importedGenerator.SetCodeText("ModifiedPayload", Encoding.UTF8);

            // Save the updated QR code as a PNG image.
            importedGenerator.Save(updatedImagePath, BarCodeImageFormat.Png);

            // Export the updated configuration to a new XML file.
            importedGenerator.ExportToXml(updatedXmlPath);
        }

        // Output the locations of the generated files for verification.
        Console.WriteLine("Original XML: " + originalXmlPath);
        Console.WriteLine("Updated XML: " + updatedXmlPath);
        Console.WriteLine("Original Image: " + originalImagePath);
        Console.WriteLine("Updated Image: " + updatedImagePath);
    }
}