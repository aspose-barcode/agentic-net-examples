// Title: Export GS1 QR Code generator settings to XML
// Description: Demonstrates how to export the configuration of a GS1 QR Code generator to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation settings management category. It shows how to configure a BarcodeGenerator for the GS1 QR symbology, adjust QR error correction level, and persist the generator's parameters to an XML file via ExportToXml. Developers working with barcode generation often need to save and reuse settings across applications or environments, and the key API classes involved are BarcodeGenerator, EncodeTypes, QRErrorLevel, and the Parameters property.
// Prompt: Export the GS1 QR Code generator settings to "gs1qr.xml".
// Tags: gs1qr, qr, barcode, export, xml, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting GS1 QR Code generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a GS1 QR Code generator, configures error correction,
    /// and exports its settings to an XML file.
    /// </summary>
    static void Main()
    {
        // Define the output XML file path
        string xmlPath = "gs1qr.xml";

        // Initialize a BarcodeGenerator for GS1 QR with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)00123456789012"))
        {
            // Set QR error correction level to Medium (Level M)
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Export the generator's current parameters to the specified XML file
            generator.ExportToXml(xmlPath);
        }

        // Inform the user where the XML file was saved
        Console.WriteLine($"Exported GS1 QR settings to {Path.GetFullPath(xmlPath)}");
    }
}