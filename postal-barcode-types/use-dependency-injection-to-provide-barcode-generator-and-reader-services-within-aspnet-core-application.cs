// Title: Dependency Injection Demo for Aspose.BarCode Generator and Reader in ASP.NET Core
// Description: Demonstrates how to encapsulate Aspose.BarCode generation and recognition logic behind DI-friendly services and use them in a simple console‑style application.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing the use of BarcodeGenerator and BarCodeReader classes. Developers often need to create and read barcodes (e.g., Code128) in web or service layers, and DI patterns help keep the code testable and maintainable. The snippet illustrates typical service interfaces, implementation, and usage within an ASP.NET Core‑style workflow.
// Prompt: Use dependency injection to provide barcode generator and reader services within an ASP.NET Core application.
// Tags: barcode symbology, generation, recognition, dependency injection, aspnet core, aspose.barcode, code128, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

namespace BarcodeDiDemo
{
    // Service contract for barcode generation
    interface IBarcodeGeneratorService : IDisposable
    {
        void Generate(string codeText, string outputPath);
    }

    // Service contract for barcode reading
    interface IBarcodeReaderService : IDisposable
    {
        string Read(string imagePath);
    }

    // Concrete implementation of the generator service using Aspose.BarCode
    class BarcodeGeneratorService : IBarcodeGeneratorService
    {
        public void Generate(string codeText, string outputPath)
        {
            // Create a generator for Code128 symbology
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Set visual parameters
                generator.Parameters.Barcode.BarColor = Color.Black;
                generator.Parameters.BackColor = Color.White;

                // Save the barcode image as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }

        public void Dispose()
        {
            // No unmanaged resources to release
        }
    }

    // Concrete implementation of the reader service using Aspose.BarCode
    class BarcodeReaderService : IBarcodeReaderService
    {
        public string Read(string imagePath)
        {
            // Specify the expected symbology for decoding
            BaseDecodeType decodeType = DecodeType.Code128;

            // Create a reader for the supplied image
            using (var reader = new BarCodeReader(imagePath, decodeType))
            {
                var results = reader.ReadBarCodes();

                // Return the first decoded value if available
                if (results != null && results.Length > 0)
                {
                    return results[0].CodeText;
                }

                return "No barcode detected.";
            }
        }

        public void Dispose()
        {
            // No unmanaged resources to release
        }
    }

    /// <summary>
    /// Demonstrates DI‑style usage of barcode generator and reader services.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the demo application.
        /// </summary>
        static void Main()
        {
            // Create a temporary directory for the demo files
            string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDiDemo_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            // Define paths and sample data
            string barcodePath = Path.Combine(tempDir, "sample.png");
            string sampleText = "Demo12345";

            // Use the generator service (simulating DI) to create a barcode image
            using (IBarcodeGeneratorService generatorService = new BarcodeGeneratorService())
            {
                generatorService.Generate(sampleText, barcodePath);
                Console.WriteLine($"Barcode generated at: {barcodePath}");
            }

            // Use the reader service (simulating DI) to decode the generated image
            using (IBarcodeReaderService readerService = new BarcodeReaderService())
            {
                string decoded = readerService.Read(barcodePath);
                Console.WriteLine($"Decoded barcode text: {decoded}");
            }

            // Clean up temporary files and directory
            try
            {
                if (File.Exists(barcodePath))
                {
                    File.Delete(barcodePath);
                }

                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Cleanup warning: {ex.Message}");
            }
        }
    }
}