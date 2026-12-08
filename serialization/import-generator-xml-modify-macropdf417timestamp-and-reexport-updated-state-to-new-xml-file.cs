// Title: Import MacroPdf417 barcode generator XML, modify timestamp, and re-export
// Description: Demonstrates how to export a MacroPdf417 barcode generator's state to XML, change the MacroPdf417 timestamp, and save the updated configuration back to a new XML file.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration management category. It shows how to use BarcodeGenerator, its Parameters, and the ImportFromXml/ExportToXml methods to persist and modify barcode settings. Typical use cases include saving barcode configurations, editing them programmatically, and reusing them across applications. Developers often need to serialize generator state, adjust properties like MacroPdf417TimeStamp, and regenerate barcodes without recreating all settings.
// Prompt: Import generator XML, modify MacroPdf417TimeStamp, and re-export the updated state to a new XML file.
// Tags: macroPdf417, timestamp, xml, import, export, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates importing a MacroPdf417 barcode generator configuration from XML,
/// updating its timestamp, and exporting the modified state back to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "MacroPdf417Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for original and modified XML, and barcode images
        string originalXml = Path.Combine(tempFolder, "generatorOriginal.xml");
        string modifiedXml = Path.Combine(tempFolder, "generatorModified.xml");
        string barcodeImage = Path.Combine(tempFolder, "barcode.png");

        // Step 1: Generate a MacroPdf417 barcode, set an initial timestamp, and export its state to XML
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "Aspose.Barcode"))
        {
            // Optional visual settings
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Set the initial MacroPdf417 timestamp
            generator.Parameters.Barcode.Pdf417.MacroPdf417TimeStamp = new DateTime(2020, 1, 1, 0, 0, 0);

            // Save a sample barcode image (demonstration purpose)
            generator.Save(barcodeImage, BarCodeImageFormat.Png);

            // Export the generator's configuration to an XML file
            generator.ExportToXml(originalXml);
        }

        // Step 2: Import the previously saved XML, modify the timestamp, and re-export
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(originalXml))
        {
            // Update the MacroPdf417 timestamp to the current time
            importedGenerator.Parameters.Barcode.Pdf417.MacroPdf417TimeStamp = DateTime.Now;

            // Save a barcode image reflecting the modified timestamp
            string modifiedImage = Path.Combine(tempFolder, "barcode_modified.png");
            importedGenerator.Save(modifiedImage, BarCodeImageFormat.Png);

            // Export the modified configuration to a new XML file
            importedGenerator.ExportToXml(modifiedXml);
        }

        // Output the locations of the generated files for reference
        Console.WriteLine("Original XML: " + originalXml);
        Console.WriteLine("Modified XML: " + modifiedXml);
        Console.WriteLine("Original barcode image: " + barcodeImage);
        Console.WriteLine("Modified barcode image: " + Path.Combine(tempFolder, "barcode_modified.png"));
    }
}