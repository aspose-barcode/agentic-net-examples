// Title: Read Postnet barcode from PNG and export results to CSV
// Description: Generates a Postnet barcode image, reads it using BarCodeReader, and writes the detected symbology name and decoded text to a CSV file.
// Category-Description: This example demonstrates Aspose.BarCode's generation and recognition capabilities. It uses BarcodeGenerator to create a barcode image and BarCodeReader to decode it, collecting results via BarCodeResult. Typical scenarios include creating barcodes for shipping labels, scanning them, and exporting the data for downstream processing. Developers often need to combine these APIs to automate barcode workflows and persist results in common formats such as CSV.
// Prompt: Read a generated Postnet PNG with BarCodeReader and save both CodeTypeName and CodeText into a CSV file.
// Tags: postnet, barcode, generation, recognition, csv, png, aspose.barcode

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to generate a Postnet barcode, read it back, and export the results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Postnet PNG, reads it, and writes CodeTypeName and CodeText to a CSV.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Define temporary output directory and file paths
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "PostnetExample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string imagePath = Path.Combine(outputDir, "postnet.png");
        string csvPath = Path.Combine(outputDir, "result.csv");

        // --------------------------------------------------------------------
        // Resolve the Postnet encode type via reflection (EncodeTypes.Postnet)
        // --------------------------------------------------------------------
        FieldInfo encodeField = typeof(EncodeTypes).GetField("Postnet");
        if (encodeField == null)
        {
            Console.WriteLine("EncodeTypes does not contain Postnet symbology.");
            return;
        }
        BaseEncodeType encodeType = (BaseEncodeType)encodeField.GetValue(null);

        // --------------------------------------------------------------------
        // Generate the Postnet barcode image and save it as PNG
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, "12345678"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the image file was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Generated image not found at {imagePath}");
            return;
        }

        // --------------------------------------------------------------------
        // Resolve the Postnet decode type via reflection (DecodeType.Postnet)
        // --------------------------------------------------------------------
        FieldInfo decodeField = typeof(DecodeType).GetField("Postnet");
        if (decodeField == null)
        {
            Console.WriteLine("DecodeType does not contain Postnet symbology.");
            return;
        }
        BaseDecodeType decodeType = (BaseDecodeType)decodeField.GetValue(null);

        // --------------------------------------------------------------------
        // Read the barcode from the generated image and collect results
        // --------------------------------------------------------------------
        var results = new System.Collections.Generic.List<BarCodeResult>();
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                results.Add(result);
            }
        }

        // --------------------------------------------------------------------
        // Write the collected results to a CSV file (CodeTypeName, CodeText)
        // --------------------------------------------------------------------
        using (StreamWriter writer = new StreamWriter(csvPath))
        {
            writer.WriteLine("CodeTypeName,CodeText");
            foreach (BarCodeResult res in results)
            {
                // Escape commas to preserve CSV structure
                string typeName = res.CodeTypeName?.Replace(",", "&#44;");
                string codeText = res.CodeText?.Replace(",", "&#44;");
                writer.WriteLine($"{typeName},{codeText}");
            }
        }

        Console.WriteLine($"CSV file created at: {csvPath}");
    }
}