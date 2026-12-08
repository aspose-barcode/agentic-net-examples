// Title: Australia Post Barcode to XML Conversion Example
// Description: Demonstrates generating an Australia Post barcode, reading it, and converting the decoded data into an XML file based on the selected interpreting type.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, showcasing the use of BarcodeGenerator, BarCodeReader, and CustomerInformationInterpretingType for Australia Post symbology. Typical use cases include creating printable barcodes, extracting customer information, and exporting results to XML for downstream processing. Developers working with postal services often need to generate, decode, and serialize barcode data, and this snippet illustrates the essential API workflow.
// Prompt: Develop a utility that converts decoded Australia Post barcode data to XML using the selected interpreting type.
// Tags: australia post, barcode generation, barcode recognition, xml output, customerinformationinterpretingtype, aspose.barcode

using System;
using System.IO;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating, reading, and converting Australia Post barcodes to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates sample barcodes, processes them, and outputs XML files.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for output files
        string outputFolder = Path.Combine(Path.GetTempPath(), "AustraliaPostDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Process a CTable example
        ProcessExample(
            codeText: "6201234567ASPOSE",
            interpretingType: CustomerInformationInterpretingType.CTable,
            outputFolder: outputFolder,
            prefix: "CTable");

        // Process an NTable example
        ProcessExample(
            codeText: "620123456701234",
            interpretingType: CustomerInformationInterpretingType.NTable,
            outputFolder: outputFolder,
            prefix: "NTable");

        // Process an example using the 'Other' interpreting type
        ProcessExample(
            codeText: "6201234567321032103210",
            interpretingType: CustomerInformationInterpretingType.Other,
            outputFolder: outputFolder,
            prefix: "Other");

        // Inform the user where the files were saved
        Console.WriteLine("Processing completed. Files are located at:");
        Console.WriteLine(outputFolder);
    }

    /// <summary>
    /// Generates a barcode image, reads it, and writes the decoded information to an XML file.
    /// </summary>
    /// <param name="codeText">The raw data to encode in the barcode.</param>
    /// <param name="interpretingType">The interpreting type that defines how customer information is parsed.</param>
    /// <param name="outputFolder">Folder where image and XML files will be saved.</param>
    /// <param name="prefix">File name prefix used for both image and XML files.</param>
    static void ProcessExample(string codeText, CustomerInformationInterpretingType interpretingType, string outputFolder, string prefix)
    {
        // Build file paths for the generated image and resulting XML
        string imagePath = Path.Combine(outputFolder, prefix + ".png");
        string xmlPath = Path.Combine(outputFolder, prefix + ".xml");

        // Generate the barcode image with specified dimensions and encoding table
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = interpretingType;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read the barcode from the generated image using the appropriate decode type
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AustraliaPost))
        {
            // Ensure the reader interprets the customer information using the same type as generation
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = interpretingType;

            // Iterate through all detected barcodes (typically one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Construct an XML document containing the interpreting type, code type, and decoded text
                XDocument doc = new XDocument(
                    new XElement("AustraliaPostBarcode",
                        new XElement("InterpretingType", interpretingType.ToString()),
                        new XElement("CodeType", result.CodeTypeName),
                        new XElement("CodeText", result.CodeText)
                    )
                );

                // Save the XML document to the specified path
                doc.Save(xmlPath);
                Console.WriteLine($"Generated XML for {prefix}: {xmlPath}");
            }
        }
    }
}