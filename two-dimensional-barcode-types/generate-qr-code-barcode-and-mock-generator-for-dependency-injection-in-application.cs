// Title: Generate QR Code with Aspose.BarCode and mock generator for DI
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode and provides a mock implementation suitable for dependency injection testing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR Code images. It illustrates typical use cases such as real barcode creation and mock implementations for unit testing or DI scenarios, helping developers understand how to abstract barcode generation behind an interface.
// Prompt: Generate a QR Code barcode and mock generator for dependency injection in application.
// Tags: qr code, barcode generation, dependency injection, mock, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

namespace BarcodeDemo
{
    /// <summary>
    /// Interface defining a contract for barcode generation.
    /// </summary>
    public interface IBarcodeGenerator
    {
        /// <summary>
        /// Generates a barcode from the specified text and saves it to the given path.
        /// </summary>
        /// <param name="text">The data to encode in the barcode.</param>
        /// <param name="outputPath">The file system path where the barcode image will be saved.</param>
        void Generate(string text, string outputPath);
    }

    /// <summary>
    /// Real implementation that uses Aspose.BarCode to generate QR Code images.
    /// </summary>
    public class AsposeBarcodeGenerator : IBarcodeGenerator
    {
        /// <inheritdoc/>
        public void Generate(string text, string outputPath)
        {
            // Initialize the generator with QR encoding and the provided text.
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, text))
            {
                // Set the size of each QR module (pixel dimension).
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Configure error correction level to Medium (LevelM).
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

                // Save the generated QR code as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }
    }

    /// <summary>
    /// Mock implementation for testing or DI scenarios; does not create a file.
    /// </summary>
    public class MockBarcodeGenerator : IBarcodeGenerator
    {
        /// <inheritdoc/>
        public void Generate(string text, string outputPath)
        {
            // Output a message indicating a mock generation; no file is created.
            Console.WriteLine($"Mock generate QR code with text '{text}' to '{outputPath}' (no file created).");
        }
    }

    /// <summary>
    /// Entry point of the demo application.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Demonstrates real and mock QR code generation using dependency injection.
        /// </summary>
        static void Main()
        {
            // Create a temporary folder for output files.
            string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
            Directory.CreateDirectory(tempFolder);

            // Define output paths for real and mock generators.
            string realOutput = Path.Combine(tempFolder, "real_qr.png");
            string mockOutput = Path.Combine(tempFolder, "mock_qr.png");

            // Instantiate the real and mock barcode generators.
            IBarcodeGenerator realGenerator = new AsposeBarcodeGenerator();
            IBarcodeGenerator mockGenerator = new MockBarcodeGenerator();

            // Sample text to encode in the QR code.
            string sampleText = "https://example.com";

            // Generate and save the real QR code.
            realGenerator.Generate(sampleText, realOutput);
            Console.WriteLine($"Real QR code saved to: {realOutput}");

            // Perform mock generation (no file created).
            mockGenerator.Generate(sampleText, mockOutput);
        }
    }
}