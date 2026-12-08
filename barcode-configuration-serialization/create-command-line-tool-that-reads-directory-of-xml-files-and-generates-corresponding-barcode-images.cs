// Title: Command-line barcode generator from XML files
// Description: Demonstrates reading a directory of XML barcode definitions and creating PNG images using Aspose.BarCode. Useful for batch processing of pre-configured barcodes.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to import barcode settings from XML, generate images, and save them in common formats. It highlights the BarcodeGenerator.ImportFromXml method, BarCodeImageFormat, and typical batch workflow for developers needing automated barcode image creation from stored configurations.
// Prompt: Create a command‑line tool that reads a directory of XML files and generates corresponding barcode images.
// Tags: barcode generation, xml import, png output, aspose.barcode, command-line tool

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program that processes XML barcode definition files and generates PNG images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output directory arguments, creates sample XML files if none provided, and generates barcode images.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input directory, [1] output directory.</param>
    static void Main(string[] args)
    {
        // Determine input and output directories
        string inputDir;
        string outputDir;

        // If first argument is a valid directory, use it as input; otherwise create a temporary folder with sample XML files
        if (args.Length > 0 && Directory.Exists(args[0]))
        {
            inputDir = args[0];
        }
        else
        {
            // Create a temporary input directory with sample XML files
            inputDir = Path.Combine(Path.GetTempPath(), "BarcodesInput_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(inputDir);
            CreateSampleXmlFiles(inputDir);
        }

        // If second argument is provided, use it as output; otherwise create a temporary output folder
        if (args.Length > 1)
        {
            outputDir = args[1];
            Directory.CreateDirectory(outputDir);
        }
        else
        {
            outputDir = Path.Combine(Path.GetTempPath(), "BarcodesOutput_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(outputDir);
        }

        Console.WriteLine($"Input directory: {inputDir}");
        Console.WriteLine($"Output directory: {outputDir}");

        // Get all XML files in the input directory
        string[] xmlFiles = Directory.GetFiles(inputDir, "*.xml");
        if (xmlFiles.Length == 0)
        {
            Console.WriteLine("No XML files found to process.");
            return;
        }

        // Process each XML file, generate a barcode image, and save it as PNG
        for (int i = 0; i < xmlFiles.Length; i++)
        {
            string xmlPath = xmlFiles[i];
            try
            {
                // Import barcode settings from the XML file
                using (BarcodeGenerator generator = BarcodeGenerator.ImportFromXml(xmlPath))
                {
                    // Build output file path with .png extension
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(xmlPath);
                    string outputPath = Path.Combine(outputDir, fileNameWithoutExt + ".png");

                    // Save the generated barcode image
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Generated barcode image: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to process '{xmlPath}': {ex.Message}");
            }
        }
    }

    // Creates a few sample barcode generators and exports their state to XML files
    private static void CreateSampleXmlFiles(string folderPath)
    {
        // Sample data: tuple of (EncodeTypes, codeText, fileName)
        var samples = new (BaseEncodeType encodeType, string codeText, string fileName)[]
        {
            (EncodeTypes.Code128, "Sample123", "code128.xml"),
            (EncodeTypes.QR, "https://example.com", "qr.xml"),
            (EncodeTypes.Pdf417, "PDF417 Sample Text", "pdf417.xml")
        };

        // Generate each sample barcode and export its configuration to an XML file
        for (int i = 0; i < samples.Length; i++)
        {
            var (encodeType, codeText, fileName) = samples[i];
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Optional: set a modest XDimension
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                string xmlPath = Path.Combine(folderPath, fileName);
                generator.ExportToXml(xmlPath);
            }
        }
    }
}