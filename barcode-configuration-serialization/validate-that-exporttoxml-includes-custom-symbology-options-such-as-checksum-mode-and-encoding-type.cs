// Title: Export barcode generation settings to XML with custom symbology options
// Description: Demonstrates generating a Code128 barcode, enabling checksum options, exporting the generator configuration to XML, and verifying that the custom symbology settings are present in the XML.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class to configure symbology options (e.g., checksum mode, encoding type) and persist those settings via ExportToXml. Typical use cases include persisting barcode configurations for later reuse, auditing, or sharing across services. Developers working with barcode creation often need to serialize generator state, and this snippet illustrates that workflow.
// Prompt: Validate that ExportToXml includes custom symbology options such as checksum mode and encoding type.
// Tags: barcode symbology, export, xml, checksum, encoding, aspose.barcode, generation

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting barcode generation configuration to XML, including custom symbology options.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, saves an image, exports configuration to XML, and validates custom options.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the exported XML and optional barcode image
        string xmlPath = Path.Combine(tempFolder, "generatorConfig.xml");
        string imagePath = Path.Combine(tempFolder, "barcode.png");

        // Generate a Code128 barcode with checksum enabled and visible
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set custom symbology options
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            generator.Parameters.Barcode.ChecksumAlwaysShow = true;

            // Save the barcode image (optional, just to have a file)
            generator.Save(imagePath, BarCodeImageFormat.Png);

            // Export the generator's configuration state to an XML file
            generator.ExportToXml(xmlPath);
        }

        // Verify that the XML file was created
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("Exported XML file not found.");
            return;
        }

        // Load and read the exported XML content
        XDocument doc = XDocument.Load(xmlPath);
        string xmlContent = doc.ToString();

        // Validate that custom checksum options are present in the XML
        bool checksumEnabledPresent = xmlContent.Contains("IsChecksumEnabled") && xmlContent.Contains("Yes");
        bool checksumAlwaysShowPresent = xmlContent.Contains("ChecksumAlwaysShow") && (xmlContent.Contains("true") || xmlContent.Contains("True"));

        // Output the XML content and validation results
        Console.WriteLine("Exported XML content:");
        Console.WriteLine(xmlContent);
        Console.WriteLine();

        Console.WriteLine("Validation Results:");
        Console.WriteLine($"- IsChecksumEnabled=Yes present: {checksumEnabledPresent}");
        Console.WriteLine($"- ChecksumAlwaysShow=true present: {checksumAlwaysShowPresent}");

        // Clean up temporary files (optional)
        try
        {
            File.Delete(imagePath);
            File.Delete(xmlPath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}