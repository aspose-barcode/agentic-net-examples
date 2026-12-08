// Title: Serialize barcode settings to XML in memory
// Description: Demonstrates exporting barcode generation settings to a MemoryStream as XML and re-importing them to create a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode XML serialization category, showing how to use BarcodeGenerator.ExportToXml and BarcodeGenerator.ImportFromXml. Developers often need to persist barcode configuration, transfer settings between services, or store them for later reuse. The key API classes are BarcodeGenerator, BarcodeGeneratorParameters, and BarCodeImageFormat, useful for scenarios like configuration backup, dynamic barcode generation pipelines, or cross‑application barcode settings sharing.
// Prompt: Serialize barcode generation settings to a MemoryStream by calling ExportToXml(Stream) method directly.
// Tags: barcode, xml serialization, exporttoxml, importfromxml, memorystream, qrcode, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

namespace BarcodeXmlSerializationDemo
{
    /// <summary>
    /// Demonstrates exporting barcode generation settings to XML in a memory stream,
    /// then importing those settings to generate a barcode image.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Creates a QR code generator, customizes its parameters,
        /// serializes the configuration to a <see cref="MemoryStream"/>, imports it back,
        /// and saves the resulting barcode image to a temporary file.
        /// </summary>
        static void Main()
        {
            // Initialize a barcode generator for QR code with sample text
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample Text"))
            {
                // Adjust the X-dimension (module size) of the QR code
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Create a memory stream to hold the XML representation of the generator settings
                using (var ms = new MemoryStream())
                {
                    // Export the current generator configuration to the memory stream as XML
                    generator.ExportToXml(ms);

                    // Reset stream position to the beginning for reading
                    ms.Position = 0;

                    // Import a new generator instance from the XML stored in the memory stream
                    using (var importedGenerator = BarcodeGenerator.ImportFromXml(ms))
                    {
                        // Define a temporary file path for the output PNG image
                        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_from_xml.png");

                        // Save the barcode image using the imported settings
                        importedGenerator.Save(outputPath, BarCodeImageFormat.Png);

                        // Inform the user where the image was saved
                        Console.WriteLine($"Barcode image saved to: {outputPath}");
                    }
                }
            }
        }
    }
}