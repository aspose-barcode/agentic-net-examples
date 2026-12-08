// Title: Barcode ECI Encoding Test Suite Across Cultures
// Description: Demonstrates generating and validating QR, DataMatrix, PDF417, and DotCode barcodes using ECI encoding for different language cultures.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to configure ECI encoding for multiple symbologies, generate barcodes, and verify them with the BarCodeReader. Developers working with international text, multilingual applications, or compliance with regional standards can use these patterns to ensure correct encoding across cultures.
// Prompt: Create a test suite that verifies barcode generation across different cultures and regional settings for ECI encoding.
// Tags: barcode, eci, culture, localization, qr, datamatrix, pdf417, dotcode, generation, recognition, aspose.barcode

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a test suite that generates barcodes with ECI encoding for various cultures and verifies them.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes for each test case, saves them, reads back, and reports pass/fail.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeECITest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define test cases: each entry contains symbology, text, ECI encoding, and encode mode configuration
        var testCases = new List<TestCase>
        {
            // QR Code tests
            new TestCase
            {
                Symbology = EncodeTypes.QR,
                Text = "Hello World",
                EciEncoding = ECIEncodings.UTF8,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8,
                Culture = "ASCII"
            },
            new TestCase
            {
                Symbology = EncodeTypes.QR,
                Text = "ΑΒΓΔΕ", // Greek
                EciEncoding = ECIEncodings.ISO_8859_7,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.ISO_8859_7,
                Culture = "Greek"
            },
            new TestCase
            {
                Symbology = EncodeTypes.QR,
                Text = "Привет", // Cyrillic
                EciEncoding = ECIEncodings.Win1251,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.Win1251,
                Culture = "Cyrillic"
            },

            // DataMatrix tests
            new TestCase
            {
                Symbology = EncodeTypes.DataMatrix,
                Text = "Hello World",
                EciEncoding = ECIEncodings.UTF8,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8,
                Culture = "ASCII"
            },
            new TestCase
            {
                Symbology = EncodeTypes.DataMatrix,
                Text = "ΑΒΓΔΕ",
                EciEncoding = ECIEncodings.ISO_8859_7,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.ISO_8859_7,
                Culture = "Greek"
            },
            new TestCase
            {
                Symbology = EncodeTypes.DataMatrix,
                Text = "Привет",
                EciEncoding = ECIEncodings.Win1251,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.Win1251,
                Culture = "Cyrillic"
            },

            // PDF417 tests
            new TestCase
            {
                Symbology = EncodeTypes.Pdf417,
                Text = "Hello World",
                EciEncoding = ECIEncodings.UTF8,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.Pdf417.ECIEncoding = ECIEncodings.UTF8,
                Culture = "ASCII"
            },
            new TestCase
            {
                Symbology = EncodeTypes.Pdf417,
                Text = "ΑΒΓΔΕ",
                EciEncoding = ECIEncodings.ISO_8859_7,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.Pdf417.ECIEncoding = ECIEncodings.ISO_8859_7,
                Culture = "Greek"
            },
            new TestCase
            {
                Symbology = EncodeTypes.Pdf417,
                Text = "Привет",
                EciEncoding = ECIEncodings.Win1251,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.Pdf417.ECIEncoding = ECIEncodings.Win1251,
                Culture = "Cyrillic"
            },

            // DotCode tests
            new TestCase
            {
                Symbology = EncodeTypes.DotCode,
                Text = "Hello World",
                EciEncoding = ECIEncodings.UTF8,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8,
                Culture = "ASCII"
            },
            new TestCase
            {
                Symbology = EncodeTypes.DotCode,
                Text = "ΑΒΓΔΕ",
                EciEncoding = ECIEncodings.ISO_8859_7,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7,
                Culture = "Greek"
            },
            new TestCase
            {
                Symbology = EncodeTypes.DotCode,
                Text = "Привет",
                EciEncoding = ECIEncodings.Win1251,
                SetEncodeMode = (gen) => gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI,
                SetEci = (gen) => gen.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.Win1251,
                Culture = "Cyrillic"
            }
        };

        // Iterate over each test case, generate the barcode, and verify the encoded text
        foreach (var test in testCases)
        {
            string fileName = $"{test.Symbology}_{test.Culture}.png";
            string filePath = Path.Combine(tempFolder, fileName);

            // Generate barcode with the specified ECI settings
            using (var generator = new BarcodeGenerator(test.Symbology, test.Text))
            {
                test.SetEncodeMode(generator);
                test.SetEci(generator);
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Read the generated barcode and confirm the expected text is present
            bool passed = false;
            using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
            {
                foreach (var result in reader.ReadBarCodes())
                {
                    if (!string.IsNullOrEmpty(result.CodeText) && result.CodeText.Contains(test.Text))
                    {
                        passed = true;
                        break;
                    }
                }
            }

            Console.WriteLine($"{test.Symbology} - {test.Culture}: {(passed ? "PASS" : "FAIL")}");
        }

        // Cleanup: optional, comment out if you want to inspect the generated files
        // Directory.Delete(tempFolder, true);
    }

    /// <summary>
    /// Represents a single barcode test case, including symbology, text, ECI settings, and culture label.
    /// </summary>
    class TestCase
    {
        public BaseEncodeType Symbology { get; set; }
        public string Text { get; set; }
        public ECIEncodings EciEncoding { get; set; }
        public Action<BarcodeGenerator> SetEncodeMode { get; set; }
        public Action<BarcodeGenerator> SetEci { get; set; }
        public string Culture { get; set; }
    }
}