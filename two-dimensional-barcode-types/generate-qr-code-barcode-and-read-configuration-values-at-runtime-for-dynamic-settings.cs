// Title: Generate QR Code barcode with runtime configuration
// Description: Demonstrates creating a QR Code using Aspose.BarCode, allowing the code text, error correction level, and QR version to be supplied at runtime via command‑line arguments.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to configure QR Code parameters (EncodeTypes.QR, QRErrorLevel, QRVersion) with the BarcodeGenerator class, save the image, and then read it back using BarCodeReader. Typical use cases include dynamic QR creation for URLs, product IDs, or authentication tokens, where developers need to adjust encoding settings on the fly.
// Prompt: Generate a QR Code barcode and read configuration values at runtime for dynamic settings.
// Tags: qr code, barcode generation, barcode recognition, runtime configuration, aspnet, aspose.barcode, encode types, qrcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a QR Code barcode with configurable parameters and decoding it.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for the QR text, error level, and version,
    /// creates the QR image, saves it, and then reads it back to display the decoded text.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] code text, [1] error level, [2] QR version.</param>
    static void Main(string[] args)
    {
        // Default configuration values
        string codeText = "Aspose";
        QRErrorLevel errorLevel = QRErrorLevel.LevelM;
        QRVersion version = QRVersion.Auto;

        // Override defaults with command‑line arguments if provided
        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
            codeText = args[0];

        if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1]))
            errorLevel = ParseErrorLevel(args[1]);

        if (args.Length > 2 && !string.IsNullOrWhiteSpace(args[2]))
            version = ParseVersion(args[2]);

        // Determine output file path (saved in the current working directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr.png");

        // -------------------------------------------------
        // Generate QR Code using BarcodeGenerator
        // -------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set module size (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Apply QR specific settings
            generator.Parameters.Barcode.QR.ErrorLevel = errorLevel;
            generator.Parameters.Barcode.QR.Version = version;

            // Enable UTF‑8 encoding for Unicode support
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated QR Code as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"QR Code saved to: {outputPath}");

        // -------------------------------------------------
        // Read and decode the generated QR Code
        // -------------------------------------------------
        using (var reader = new BarCodeReader(outputPath, DecodeType.QR))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded Text: {result.CodeText}");
                // Additional QR‑specific information is available via result.Extended.QR
            }
        }
    }

    // Parses a string into a QRErrorLevel enum, defaulting to LevelM on unrecognised input
    static QRErrorLevel ParseErrorLevel(string value)
    {
        switch (value.Trim().ToUpperInvariant())
        {
            case "L":
            case "LEVELL":
                return QRErrorLevel.LevelL;
            case "M":
            case "LEVELM":
                return QRErrorLevel.LevelM;
            case "Q":
            case "LEVELQ":
                return QRErrorLevel.LevelQ;
            case "H":
            case "LEVELH":
                return QRErrorLevel.LevelH;
            default:
                return QRErrorLevel.LevelM;
        }
    }

    // Parses a string into a QRVersion enum, supporting "Auto", "V7", "7", etc.
    static QRVersion ParseVersion(string value)
    {
        string v = value.Trim().ToUpperInvariant();

        if (v == "AUTO")
            return QRVersion.Auto;

        if (v.StartsWith("V"))
            v = v.Substring(1);

        if (int.TryParse(v, out int num))
        {
            if (num >= 1 && num <= 9)
                return (QRVersion)Enum.Parse(typeof(QRVersion), $"Version0{num}");
            if (num >= 10 && num <= 40)
                return (QRVersion)Enum.Parse(typeof(QRVersion), $"Version{num}");
        }

        return QRVersion.Auto;
    }
}