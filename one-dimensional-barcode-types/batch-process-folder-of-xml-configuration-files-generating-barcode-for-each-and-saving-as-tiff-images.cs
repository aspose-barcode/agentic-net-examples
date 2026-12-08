// Title: Batch generate barcodes from XML configurations
// Description: Demonstrates reading XML files that define barcode text and symbology, generating corresponding barcodes, and saving them as TIFF images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes to create barcodes from external configuration files. Typical use cases include bulk barcode creation for inventory, shipping labels, or document management systems where barcode parameters are stored in XML. Developers often need to parse configuration data, map symbology names to EncodeTypes, and output images in various formats.
// Prompt: Batch process a folder of XML configuration files, generating a barcode for each and saving as TIFF images.
// Tags: barcode generation, batch processing, xml configuration, tiff output, encode types, aspose.barcode

using System;
using System.IO;
using System.Xml.Linq;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch processing of XML configuration files to generate barcodes and save them as TIFF images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates sample XML configs, processes each file, generates a barcode, and saves the image.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a temporary input folder and generate sample XML configuration files
        // --------------------------------------------------------------------
        string inputFolder = Path.Combine(Path.GetTempPath(), "BarcodesInput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(inputFolder);

        // Define sample configurations (file name, barcode text, and symbology)
        var samples = new[]
        {
            new { FileName = "code1.xml", CodeText = "12345678", Symbology = "Code128" },
            new { FileName = "code2.xml", CodeText = "ABCDEF", Symbology = "QR" },
            new { FileName = "code3.xml", CodeText = "9876543210", Symbology = "Pdf417" }
        };

        // Write each sample configuration to an XML file in the input folder
        foreach (var s in samples)
        {
            string filePath = Path.Combine(inputFolder, s.FileName);
            var doc = new XDocument(
                new XElement("BarcodeConfig",
                    new XElement("CodeText", s.CodeText),
                    new XElement("Symbology", s.Symbology)
                )
            );
            doc.Save(filePath);
        }

        // --------------------------------------------------------------------
        // Create a temporary output folder for the generated TIFF images
        // --------------------------------------------------------------------
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodesOutput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // --------------------------------------------------------------------
        // Process each XML configuration file: read, validate, generate barcode, save
        // --------------------------------------------------------------------
        string[] xmlFiles = Directory.GetFiles(inputFolder, "*.xml");
        foreach (string xmlFile in xmlFiles)
        {
            if (!File.Exists(xmlFile))
            {
                Console.WriteLine($"File not found: {xmlFile}");
                continue;
            }

            try
            {
                // Load the XML configuration
                XDocument config = XDocument.Load(xmlFile);
                XElement root = config.Element("BarcodeConfig");
                if (root == null)
                {
                    Console.WriteLine($"Invalid XML structure in {xmlFile}");
                    continue;
                }

                // Extract required elements
                string codeText = (string)root.Element("CodeText") ?? "";
                string symbologyName = (string)root.Element("Symbology") ?? "";

                // Validate extracted values
                if (string.IsNullOrWhiteSpace(codeText) || string.IsNullOrWhiteSpace(symbologyName))
                {
                    Console.WriteLine($"Missing CodeText or Symbology in {xmlFile}");
                    continue;
                }

                // Resolve symbology name to EncodeTypes enum using reflection
                FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
                if (field == null)
                {
                    Console.WriteLine($"Unknown symbology '{symbologyName}' in {xmlFile}");
                    continue;
                }

                BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

                // Generate the barcode and save it as a TIFF image
                using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
                {
                    string outputFileName = Path.GetFileNameWithoutExtension(xmlFile) + ".tiff";
                    string outputPath = Path.Combine(outputFolder, outputFileName);
                    generator.Save(outputPath, BarCodeImageFormat.Tiff);
                    Console.WriteLine($"Generated barcode saved to {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {xmlFile}: {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // Cleanup: optional removal of temporary folders (uncomment for automatic cleanup)
        // --------------------------------------------------------------------
        // Directory.Delete(inputFolder, true);
        // Directory.Delete(outputFolder, true);
    }
}