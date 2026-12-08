// Title: Batch generation of barcodes from XML specifications with unit conversion
// Description: Demonstrates reading barcode definitions from an XML file, applying X‑dimension and image size conversions, and saving each barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use EncodeTypes, BarcodeGenerator, and related parameter classes to create barcodes programmatically. Typical scenarios include batch processing of barcode data, dynamic image sizing, and format conversion. Developers often need to read specifications from external sources, apply unit conversions, and output images for printing or digital use.
// Prompt: Develop batch job reading barcode specs from XML, applying unit conversions, and saving PNGs to directory.
// Tags: barcode, batch, xml, unit-conversion, png, aspose.barcode, generation

using System;
using System.IO;
using System.Xml.Linq;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates a batch job that reads barcode specifications from an XML file,
/// applies unit conversions, and saves each generated barcode as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary working folder, writes a sample
    /// XML specification, processes each barcode entry, and stores the resulting PNG files.
    /// </summary>
    static void Main()
    {
        // ----------------------------------------------------------------------
        // 1. Prepare a unique temporary folder for the batch process
        // ----------------------------------------------------------------------
        string batchFolder = Path.Combine(Path.GetTempPath(), "BatchBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // ----------------------------------------------------------------------
        // 2. Create a simple XML specification file with several barcode entries
        // ----------------------------------------------------------------------
        string specPath = Path.Combine(batchFolder, "specs.xml");
        XDocument specDoc = new XDocument(
            new XElement("Barcodes",
                new XElement("Barcode",
                    new XElement("Symbology", "Code128"),
                    new XElement("CodeText", "12345678"),
                    new XElement("XDimension", "2"),
                    new XElement("ImageWidth", "300"),
                    new XElement("ImageHeight", "150")
                ),
                new XElement("Barcode",
                    new XElement("Symbology", "QR"),
                    new XElement("CodeText", "https://example.com"),
                    new XElement("XDimension", "3"),
                    new XElement("ImageWidth", "250"),
                    new XElement("ImageHeight", "250")
                ),
                new XElement("Barcode",
                    new XElement("Symbology", "DataMatrix"),
                    new XElement("CodeText", "DataMatrixSample"),
                    new XElement("XDimension", "2"),
                    new XElement("ImageWidth", "200"),
                    new XElement("ImageHeight", "200")
                )
            )
        );
        specDoc.Save(specPath);

        // ----------------------------------------------------------------------
        // 3. Create an output folder for the generated PNG images
        // ----------------------------------------------------------------------
        string outputFolder = Path.Combine(batchFolder, "Output");
        Directory.CreateDirectory(outputFolder);

        // ----------------------------------------------------------------------
        // 4. Load the XML specifications and validate the presence of entries
        // ----------------------------------------------------------------------
        XDocument loadedSpec = XDocument.Load(specPath);
        var barcodeElements = loadedSpec.Root?.Elements("Barcode");
        if (barcodeElements == null)
        {
            Console.WriteLine("No barcode specifications found.");
            return;
        }

        // ----------------------------------------------------------------------
        // 5. Iterate over each <Barcode> element and generate the corresponding image
        // ----------------------------------------------------------------------
        int index = 1;
        foreach (var elem in barcodeElements)
        {
            // Extract required values from XML
            string symbologyName = elem.Element("Symbology")?.Value?.Trim();
            string codeText = elem.Element("CodeText")?.Value?.Trim();
            string xDimStr = elem.Element("XDimension")?.Value?.Trim();
            string widthStr = elem.Element("ImageWidth")?.Value?.Trim();
            string heightStr = elem.Element("ImageHeight")?.Value?.Trim();

            // Validate mandatory fields
            if (string.IsNullOrEmpty(symbologyName) || string.IsNullOrEmpty(codeText))
            {
                Console.WriteLine($"Skipping entry {index}: missing symbology or code text.");
                index++;
                continue;
            }

            // Resolve symbology name to BaseEncodeType via reflection
            FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
            if (field == null)
            {
                Console.WriteLine($"Unknown symbology '{symbologyName}' for entry {index}. Skipping.");
                index++;
                continue;
            }
            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

            // Parse numeric values, falling back to defaults if parsing fails
            float xDimension = 2f;
            float imgWidth = 300f;
            float imgHeight = 150f;
            if (float.TryParse(xDimStr, out float xd)) xDimension = xd;
            if (float.TryParse(widthStr, out float w)) imgWidth = w;
            if (float.TryParse(heightStr, out float h)) imgHeight = h;

            try
            {
                // ------------------------------------------------------------------
                // 6. Configure the BarcodeGenerator with unit conversions and colors
                // ------------------------------------------------------------------
                using (var generator = new BarcodeGenerator(encodeType, codeText))
                {
                    generator.Parameters.Barcode.XDimension.Point = xDimension;
                    generator.Parameters.ImageWidth.Pixels = imgWidth;
                    generator.Parameters.ImageHeight.Pixels = imgHeight;
                    generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                    generator.Parameters.Resolution = 300f;
                    generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                    generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                    // Save the generated barcode as a PNG file
                    string outputPath = Path.Combine(outputFolder, $"barcode_{index}.png");
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Generated barcode {index}: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate barcode {index}: {ex.Message}");
            }

            index++;
        }

        // ----------------------------------------------------------------------
        // 7. Report completion and location of generated images
        // ----------------------------------------------------------------------
        Console.WriteLine($"Batch processing completed. Images are located in: {outputFolder}");
    }
}