// Title: Generate GS1 Composite Barcode and Save as PNG
// Description: Demonstrates how to deserialize a JSON request, configure Aspose.BarCode to create a GS1 Composite barcode, and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and TwoDComponentType classes to build composite barcodes that combine linear and 2‑D components. Typical scenarios include product labeling, inventory tracking, and compliance with GS1 standards, where developers need to programmatically create and export barcode images.
// Prompt: Develop a microservice that receives JSON payload and returns generated GS1 Composite barcode as PNG.
// Tags: gs1 composite barcode, generation, png, aspose.barcode, json, c#

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

namespace GS1CompositeBarcodeGenerator
{
    /// <summary>
    /// Example program that receives a JSON payload describing a GS1 Composite barcode,
    /// generates the barcode using Aspose.BarCode, and saves it as a PNG image.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Data contract representing the JSON request for barcode generation.
        /// </summary>
        public class BarcodeRequest
        {
            public string LinearComponent { get; set; }
            public string TwoDComponent { get; set; }
            public string LinearComponentType { get; set; }
            public string TwoDComponentType { get; set; }
        }

        /// <summary>
        /// Entry point that processes the sample JSON and creates the barcode.
        /// </summary>
        static void Main()
        {
            // Sample JSON payload representing a GS1 Composite barcode request
            string json = @"{
                ""LinearComponent"": ""(01)01234567890128"",
                ""TwoDComponent"": ""(01)01234567890128|HelloWorld"",
                ""LinearComponentType"": ""GS1Code128"",
                ""TwoDComponentType"": ""CC_C""
            }";

            // Deserialize JSON into a strongly‑typed request object
            BarcodeRequest request;
            try
            {
                request = JsonSerializer.Deserialize<BarcodeRequest>(json);
                if (request == null ||
                    string.IsNullOrWhiteSpace(request.LinearComponent) ||
                    string.IsNullOrWhiteSpace(request.TwoDComponent) ||
                    string.IsNullOrWhiteSpace(request.LinearComponentType) ||
                    string.IsNullOrWhiteSpace(request.TwoDComponentType))
                {
                    Console.WriteLine("Invalid JSON payload.");
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JSON deserialization error: {ex.Message}");
                return;
            }

            // Resolve the linear component EncodeTypes value via reflection
            var encodeField = typeof(EncodeTypes).GetField(request.LinearComponentType);
            if (encodeField == null)
            {
                Console.WriteLine($"Unknown linear component type: {request.LinearComponentType}");
                return;
            }
            BaseEncodeType linearEncodeType = (BaseEncodeType)encodeField.GetValue(null);

            // Parse the TwoDComponentType enum value
            if (!Enum.TryParse<TwoDComponentType>(request.TwoDComponentType, out var twoDComponentType))
            {
                Console.WriteLine($"Invalid TwoDComponentType: {request.TwoDComponentType}");
                return;
            }

            // Combine linear and 2‑D components using the pipe separator required by GS1 Composite
            string codeText = $"{request.LinearComponent}|{request.TwoDComponent}";

            // Determine a temporary file path for the generated PNG image
            string outputPath = Path.Combine(Path.GetTempPath(), "gs1composite.png");

            // Create and configure the barcode generator
            using (var generator = new BarcodeGenerator(linearEncodeType, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 2f;                     // Set module width
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None; // Hide human‑readable text
                generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = twoDComponentType;
                generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = linearEncodeType;
                generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

                // Save the barcode as a PNG file
                try
                {
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Barcode generation error: {ex.Message}");
                }
            }
        }
    }
}