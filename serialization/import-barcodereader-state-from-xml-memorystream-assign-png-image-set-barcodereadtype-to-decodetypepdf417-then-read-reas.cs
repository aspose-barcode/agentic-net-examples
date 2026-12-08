// Title: Import BarCodeReader state from XML and decode PDF417 barcode
// Description: Demonstrates exporting BarCodeReader settings to XML, importing them, assigning a PNG image, and decoding PDF417 barcodes. The decoded text is saved to a file.
// Category-Description: This example belongs to the Aspose.BarCode reading and configuration category, showcasing how to persist and reuse BarCodeReader settings via XML. It uses BarCodeReader, BarcodeGenerator, and related settings classes to generate a barcode, export reader configuration, import it, and perform decoding—common tasks for developers needing consistent barcode recognition across sessions.
// Prompt: Import BarCodeReader state from XML MemoryStream, assign PNG image, set BarCodeReadType to DecodeType.Pdf417, then read Reassign the source image and BarCodeReadType after import; save decoded text to a local file.
// Tags: pdf417, import, xml, decode, barcode, aspose.barcode, generation, recognition, png, file-output

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates importing BarCodeReader state from XML, assigning an image, setting read type, and decoding PDF417 barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a PDF417 barcode, exports and imports reader settings, decodes the barcode, and writes the result to a file.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for generated files
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define paths for the barcode image and the decoded text output
        string imagePath = Path.Combine(workDir, "pdf417.png");
        string outputPath = Path.Combine(workDir, "decoded.txt");

        // Generate a PDF417 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "HelloWorld"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Export a default BarCodeReader configuration to an XML MemoryStream
        using (MemoryStream xmlStream = new MemoryStream())
        {
            using (BarCodeReader initReader = new BarCodeReader())
            {
                initReader.BarcodeSettings.StripFNC = true;
                initReader.QualitySettings.XDimension = XDimensionMode.Small;
                initReader.ExportToXml(xmlStream);
            }

            // Reset the stream position to the beginning for import
            xmlStream.Position = 0;

            // Import the BarCodeReader configuration from XML
            using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlStream))
            {
                // First assignment: set source image and read type, then decode
                reader.SetBarCodeImage(imagePath);
                reader.SetBarCodeReadType(DecodeType.Pdf417);
                BarCodeResult[] results = reader.ReadBarCodes();

                // Collect decoded text
                StringBuilder sb = new StringBuilder();
                foreach (BarCodeResult result in results)
                {
                    sb.AppendLine(result.CodeText);
                }

                // Reassign source image and read type after import, then decode again
                reader.SetBarCodeImage(imagePath);
                reader.SetBarCodeReadType(DecodeType.Pdf417);
                BarCodeResult[] results2 = reader.ReadBarCodes();
                foreach (BarCodeResult result in results2)
                {
                    sb.AppendLine(result.CodeText);
                }

                // Save all decoded text to a local file
                File.WriteAllText(outputPath, sb.ToString());
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
        }
    }
}