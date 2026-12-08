// Title: Import QR barcode XML, modify payload, and re-export
// Description: Demonstrates generating a QR barcode, exporting its generator state to XML, importing it, changing the payload, and saving the modified state.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category. It shows how to use BarcodeGenerator to create a barcode, export its configuration with ExportToXml, import it back with ImportFromXml, and modify properties such as CodeText and visual settings. Developers often need to persist barcode settings, edit them programmatically, or integrate with external configuration systems.
// Prompt: After import, change QR payload and re-export the modified generator state to XML.
// Tags: qr, barcode, import, export, xml, generator, aspose.barcode, modification

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates importing a QR barcode's generation state from XML, modifying its payload,
/// and re-exporting the updated state.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode, exports to XML, imports,
    /// modifies the payload and visual properties, and saves the modified XML.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        string originalXmlPath = Path.Combine(tempFolder, "original.xml");
        string modifiedXmlPath = Path.Combine(tempFolder, "modified.xml");

        // Step 1: Generate a QR barcode and export its generation state to XML
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "InitialPayload"))
        {
            // Set a visual property (pixel size) for demonstration
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Export the current generator state to an XML file
            generator.ExportToXml(originalXmlPath);
        }

        // Step 2: Import the generation state, change the QR payload, and re-export
        using (var generator = BarcodeGenerator.ImportFromXml(originalXmlPath))
        {
            // Change the QR code text (payload)
            generator.CodeText = "ModifiedPayload";

            // Optional: change a visual property to demonstrate modification
            generator.Parameters.Barcode.BarColor = Color.Green;

            // Export the modified generator state to a new XML file
            generator.ExportToXml(modifiedXmlPath);
        }

        // Output the locations of the generated XML files
        Console.WriteLine("Original XML saved to: " + originalXmlPath);
        Console.WriteLine("Modified XML saved to: " + modifiedXmlPath);
    }
}