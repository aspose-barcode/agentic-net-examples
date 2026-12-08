// Title: Export and Import Barcode Configuration via XML
// Description: Demonstrates how to export a barcode generator's settings to an XML file and then import those settings in a separate instance to recreate the barcode image.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category, illustrating the use of BarcodeGenerator's ExportToXml and ImportFromXml methods. Developers often need to persist barcode settings for reuse across applications or sessions, enabling consistent barcode generation without reconfiguring parameters programmatically each time.
// Prompt: Export current barcode configuration to an XML file, then import it in another application.
// Tags: barcode, configuration, xml, export, import, aspose.barcode, qrcode, image, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Shows how to export a barcode generator's configuration to XML and import it later to recreate the barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a QR code, saves its image, exports its configuration to XML,
    /// then imports the configuration to generate an identical barcode image.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare temporary folder and file paths for the demo assets
        // ------------------------------------------------------------
        string basePath = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(basePath);
        string xmlPath = Path.Combine(basePath, "config.xml");
        string originalImagePath = Path.Combine(basePath, "original.png");
        string loadedImagePath = Path.Combine(basePath, "loaded.png");

        // ------------------------------------------------------------
        // Create a barcode generator, configure it, save the original image,
        // and export the generator's configuration to an XML file
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            // Set visual properties
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarColor = Color.Blue;

            // Save the barcode as a PNG image
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // Export the current configuration to XML for later reuse
            generator.ExportToXml(xmlPath);
        }

        // ------------------------------------------------------------
        // Import the previously saved XML configuration and generate a new barcode image
        // ------------------------------------------------------------
        BarcodeGenerator importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath);
        importedGenerator.Save(loadedImagePath, BarCodeImageFormat.Png);
        importedGenerator.Dispose();

        // ------------------------------------------------------------
        // Output the locations of the generated files
        // ------------------------------------------------------------
        Console.WriteLine("Original barcode image: " + originalImagePath);
        Console.WriteLine("Exported XML configuration: " + xmlPath);
        Console.WriteLine("Loaded barcode image: " + loadedImagePath);
    }
}