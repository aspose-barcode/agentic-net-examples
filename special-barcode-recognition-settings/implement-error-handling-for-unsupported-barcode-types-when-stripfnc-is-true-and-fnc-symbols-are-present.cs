// Title: QR Code Generation and Reading with FNC Symbol Handling
// Description: Demonstrates generating a QR code containing FNC symbols, handling unsupported symbology errors, and reading the barcode with StripFNC enabled.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, illustrating how to work with FNC symbols across barcode types. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and BarcodeSettings.StripFNC for stripping FNC symbols. Developers often need to detect unsupported FNC usage, handle exceptions gracefully, and verify that FNC symbols are removed during recognition.
// Prompt: Implement error handling for unsupported barcode types when StripFNC is true and FNC symbols are present.
// Tags: qr code, fnc symbols, error handling, barcode generation, barcode recognition, aspose.barcode, stripfnc

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generation of a QR code with FNC symbols and reading it with StripFNC,
/// including error handling for unsupported barcode types.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary folder, generates a QR barcode,
    /// and attempts to read it while stripping FNC symbols, handling any errors.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "FncDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "qr.png");

        // Attempt to generate a QR code that contains FNC symbols (unsupported for QR)
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Test<FNC1><FNC2>"))
        {
            try
            {
                generator.Save(barcodePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode generated at: {barcodePath}");
            }
            catch (Exception ex)
            {
                // Capture generation errors, e.g., unsupported FNC symbols for the selected symbology
                Console.WriteLine("Generation error (unsupported FNC for this symbology): " + ex.Message);
            }
        }

        // If the barcode file was successfully created, try to read it with StripFNC = true
        if (File.Exists(barcodePath))
        {
            try
            {
                using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
                {
                    // Enable stripping of FNC symbols during decoding
                    reader.BarcodeSettings.StripFNC = true;

                    // Iterate through all detected barcodes (normally one for this example)
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"Read CodeType: {result.CodeTypeName}");
                        Console.WriteLine($"Read CodeText: {result.CodeText}");

                        // Verify that no FNC symbols remain after stripping
                        if (result.CodeText != null && result.CodeText.Contains("<FNC"))
                        {
                            Console.WriteLine("Warning: FNC symbols remain after stripping. This barcode type may not support FNC symbols.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Capture reading errors, such as unsupported FNC handling during decoding
                Console.WriteLine("Reading error: " + ex.Message);
            }
        }
        else
        {
            Console.WriteLine("Barcode file was not created; cannot perform reading.");
        }
    }
}