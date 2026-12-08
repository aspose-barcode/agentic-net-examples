// Title: Generate Barcodes from XML Files in a Folder
// Description: This example creates temporary input and output directories, reads XML files that define barcode symbology and values, and generates corresponding barcode images using Aspose.BarCode.
// Category-Description: Demonstrates batch barcode generation with Aspose.BarCode by parsing XML input. It showcases the use of BarcodeGenerator, EncodeTypes, and image export settings—common tasks for developers automating barcode creation from data sources such as XML, databases, or APIs. Ideal for building services that monitor folders and produce barcode assets on demand.
// Prompt: Build a Windows service that watches a folder for new XML files and automatically generates barcodes.
// Tags: barcode symbology, batch generation, xml processing, aspose.barcode, image output, png, code128, qr

using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates reading XML definitions of barcodes from a folder and generating PNG images using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary folders, processes XML files, and saves generated barcode images.
    /// </summary>
    static void Main()
    {
        // ----------------------------------------------------------------------
        // Setup: create unique temporary input and output directories.
        // ----------------------------------------------------------------------
        string inputFolder = Path.Combine(Path.GetTempPath(), "BarcodesInput_" + Guid.NewGuid().ToString("N"));
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodesOutput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(inputFolder);
        Directory.CreateDirectory(outputFolder);

        // ----------------------------------------------------------------------
        // Create a sample XML file if the input folder is empty (for demo purposes).
        // ----------------------------------------------------------------------
        string sampleXmlPath = Path.Combine(inputFolder, "sample1.xml");
        if (!File.Exists(sampleXmlPath))
        {
            string sampleContent =
@"<Barcodes>
    <Barcode>
        <Symbology>Code128</Symbology>
        <Value>ABC12345</Value>
    </Barcode>
    <Barcode>
        <Symbology>QR</Symbology>
        <Value>https://example.com</Value>
    </Barcode>
</Barcodes>";
            File.WriteAllText(sampleXmlPath, sampleContent, Encoding.UTF8);
        }

        // ----------------------------------------------------------------------
        // Retrieve all XML files from the input folder.
        // ----------------------------------------------------------------------
        string[] xmlFiles = Directory.GetFiles(inputFolder, "*.xml");
        for (int i = 0; i < xmlFiles.Length; i++)
        {
            string xmlFile = xmlFiles[i];
            try
            {
                // Load the XML document.
                XDocument doc = XDocument.Load(xmlFile);

                // Iterate over each <Barcode> element.
                foreach (var barcodeElem in doc.Descendants("Barcode"))
                {
                    // Extract symbology name and value, trimming whitespace.
                    string symbologyName = barcodeElem.Element("Symbology")?.Value?.Trim();
                    string value = barcodeElem.Element("Value")?.Value?.Trim();

                    // Validate required data.
                    if (string.IsNullOrEmpty(symbologyName) || string.IsNullOrEmpty(value))
                    {
                        Console.WriteLine($"Skipping entry with missing data in file '{Path.GetFileName(xmlFile)}'.");
                        continue;
                    }

                    // Resolve the symbology name to a BaseEncodeType using reflection.
                    var field = typeof(EncodeTypes).GetField(symbologyName);
                    if (field == null)
                    {
                        Console.WriteLine($"Unknown symbology '{symbologyName}' in file '{Path.GetFileName(xmlFile)}'.");
                        continue;
                    }
                    BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

                    // ------------------------------------------------------------------
                    // Generate the barcode image with optional appearance settings.
                    // ------------------------------------------------------------------
                    using (var generator = new BarcodeGenerator(encodeType, value))
                    {
                        generator.Parameters.Resolution = 300f;                                 // High resolution for quality output.
                        generator.Parameters.Barcode.XDimension.Point = 2f;                    // Set module width.
                        generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;   // Bar color.
                        generator.Parameters.BackColor = Aspose.Drawing.Color.White;          // Background color.
                        generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below; // Show text below barcode.

                        // Build a unique output file name and save as PNG.
                        string outputFileName = $"{Path.GetFileNameWithoutExtension(xmlFile)}_{symbologyName}_{Guid.NewGuid().ToString("N")}.png";
                        string outputPath = Path.Combine(outputFolder, outputFileName);
                        generator.Save(outputPath, BarCodeImageFormat.Png);
                        Console.WriteLine($"Generated barcode saved to: {outputPath}");
                    }
                }
            }
            catch (Exception ex)
            {
                // Log any errors encountered while processing the current XML file.
                Console.WriteLine($"Error processing file '{Path.GetFileName(xmlFile)}': {ex.Message}");
            }
        }

        // ----------------------------------------------------------------------
        // Completion message.
        // ----------------------------------------------------------------------
        Console.WriteLine("Processing completed.");
    }
}