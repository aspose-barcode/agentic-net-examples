// Title: Generate GS1 Composite barcode in an Azure Function sample
// Description: This example shows how to create a GS1 Composite barcode from an HTTP JSON payload, save it as a PNG image, and read back its components.
// Category-Description: The sample belongs to the Aspose.BarCode generation and recognition category, illustrating use of BarcodeGenerator, BarCodeReader, and related parameter classes to produce and decode GS1 Composite barcodes. Developers often need to generate composite barcodes for logistics and retail, then verify the encoded data programmatically.
// Prompt: Develop a sample Azure Function that generates GS1 Composite barcode from HTTP request payload.
// Tags: gs1 composite, barcode generation, png output, aspose.barcode, aspose.barcode.generation, aspose.barcode.recognition

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating and decoding a GS1 Composite barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that simulates receiving an HTTP JSON payload, creates the barcode, saves it, and decodes its components.
    /// </summary>
    static void Main()
    {
        // Simulated HTTP JSON payload containing linear and 2D components
        string jsonPayload = @"{ ""linear"": ""(01)01234567890128"", ""twoD"": ""(21)ABC123"" }";

        // Parse JSON to extract the linear and 2D parts
        string linearPart;
        string twoDPart;
        using (JsonDocument doc = JsonDocument.Parse(jsonPayload))
        {
            JsonElement root = doc.RootElement;
            linearPart = root.GetProperty("linear").GetString() ?? "";
            twoDPart = root.GetProperty("twoD").GetString() ?? "";
        }

        // Combine parts with pipe separator as required by GS1 Composite format
        string codeText = $"{linearPart}|{twoDPart}";

        // Prepare a temporary output folder for the generated barcode image
        string outputFolder = Path.Combine(Path.GetTempPath(), "GS1Composite_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        string outputPath = Path.Combine(outputFolder, "GS1Composite.png");

        // Generate GS1 Composite barcode using Aspose.BarCode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set barcode visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure GS1 Composite specific settings
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");

        // Read back the barcode to demonstrate extraction of its linear and 2D components
        using (BarCodeReader reader = new BarCodeReader(outputPath, DecodeType.GS1CompositeBar))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine("Decoded GS1 Composite components:");
                Console.WriteLine($"1D Type: {result.Extended.GS1CompositeBar.OneDType}");
                Console.WriteLine($"1D CodeText: {result.Extended.GS1CompositeBar.OneDCodeText}");
                Console.WriteLine($"2D Type: {result.Extended.GS1CompositeBar.TwoDType}");
                Console.WriteLine($"2D CodeText: {result.Extended.GS1CompositeBar.TwoDCodeText}");
            }
        }
    }
}