// Title: Barcode generation demo for MaxiCode, DataMatrix, and GS1 Composite
// Description: Shows how to generate PNG images for MaxiCode, DataMatrix, and GS1 Composite barcodes using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode creation category, illustrating the use of BarcodeGenerator with EncodeTypes such as MaxiCode, DataMatrix, and GS1CompositeBar. It covers setting visual parameters, configuring component types, and saving images, which are common tasks for developers integrating barcode generation into .NET applications.
// Prompt: Develop a reusable component that abstracts barcode generation for MaxiCode, DataMatrix, and GS1 Composite types.
// Tags: barcode, maxicode, datamatrix, gs1 composite, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

namespace BarcodeDemo
{
    /// <summary>
    /// Provides static methods to generate different barcode types (MaxiCode, DataMatrix, GS1 Composite) and save them as PNG files.
    /// </summary>
    public static class BarcodeFactory
    {
        /// <summary>
        /// Generates a MaxiCode barcode image.
        /// </summary>
        /// <param name="codeText">The text to encode in the MaxiCode.</param>
        /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
        public static void GenerateMaxiCode(string codeText, string outputPath)
        {
            // Create a generator for MaxiCode with the supplied text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
            {
                // Optional visual settings
                generator.Parameters.Barcode.BarColor = Color.Black;
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Resolution = 300f;

                // Save the generated barcode as a PNG file
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }

        /// <summary>
        /// Generates a DataMatrix barcode image.
        /// </summary>
        /// <param name="codeText">The text to encode in the DataMatrix.</param>
        /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
        public static void GenerateDataMatrix(string codeText, string outputPath)
        {
            // Create a generator for DataMatrix with the supplied text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
            {
                // Set version (size) and error correction level
                generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;
                generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

                // Optional visual settings
                generator.Parameters.Barcode.BarColor = Color.Black;
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Resolution = 300f;

                // Save the generated barcode as a PNG file
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }

        /// <summary>
        /// Generates a GS1 Composite barcode image that combines a linear component and a 2‑D component.
        /// </summary>
        /// <param name="linearComponent">The linear (1‑D) component text, e.g., a GS1‑128 string.</param>
        /// <param name="twoDComponent">The 2‑D component text.</param>
        /// <param name="outputPath">Full file path where the PNG image will be saved.</param>
        public static void GenerateGS1Composite(string linearComponent, string twoDComponent, string outputPath)
        {
            // Combine linear and 2‑D parts with a pipe separator as required by the API
            string combinedCodeText = $"{linearComponent}|{twoDComponent}";

            // Create a generator for GS1 Composite Bar with the combined text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, combinedCodeText))
            {
                // Configure the linear component type (GS1 Code128)
                generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

                // Configure the 2‑D component type (CC-A)
                generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

                // Set PDF417 column count for the 2‑D component (used when TwoDComponentType is PDF417)
                generator.Parameters.Barcode.Pdf417.Columns = 30;

                // Allow non‑GS1 data in the 2‑D component
                generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

                // Optional visual settings
                generator.Parameters.Barcode.BarColor = Color.Black;
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Resolution = 300f;

                // Save the generated barcode as a PNG file
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }
    }

    class Program
    {
        /// <summary>
        /// Entry point of the demo application. Generates sample barcodes and writes their file locations to the console.
        /// </summary>
        static void Main()
        {
            try
            {
                // Ensure the output directory exists
                string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Barcodes");
                if (!Directory.Exists(outputDir))
                {
                    Directory.CreateDirectory(outputDir);
                }

                // MaxiCode example
                string maxiCodePath = Path.Combine(outputDir, "maxicode.png");
                BarcodeFactory.GenerateMaxiCode("Sample MaxiCode", maxiCodePath);
                Console.WriteLine($"MaxiCode saved to: {maxiCodePath}");

                // DataMatrix example
                string dataMatrixPath = Path.Combine(outputDir, "datamatrix.png");
                BarcodeFactory.GenerateDataMatrix("DM1234567890", dataMatrixPath);
                Console.WriteLine($"DataMatrix saved to: {dataMatrixPath}");

                // GS1 Composite example
                string gs1CompositePath = Path.Combine(outputDir, "gs1composite.png");
                // Linear component (GS1 Code128) with a valid AI (01) GTIN‑14
                string linear = "(01)01234567890128";
                // 2‑D component (any text) – using a simple string
                string twoD = "Sample2DComponent";
                BarcodeFactory.GenerateGS1Composite(linear, twoD, gs1CompositePath);
                Console.WriteLine($"GS1 Composite saved to: {gs1CompositePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}