// Title: Performance Comparison of File vs Stream XML Export for Barcode Generator
// Description: Demonstrates measuring the time taken to export a large barcode configuration to XML using both a file path and a memory stream.
// Category-Description: Shows Aspose.BarCode XML export capabilities, focusing on the BarcodeGenerator class. Typical use cases include persisting barcode settings for later reuse or sharing configurations across systems. Developers often need to evaluate performance of file‑based versus stream‑based serialization when handling large configurations.
// Prompt: Measure performance differences between file‑based and stream‑based XML export for large barcode configurations.
// Tags: barcode, xml export, performance, file, stream, aspose.barcode, qrcode, datamatrix, pdf417, codabar, itf, coupon, australianpost

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that measures and compares the execution time of file‑based and stream‑based XML export
/// for a heavily configured <see cref="BarcodeGenerator"/> instance.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a barcode generator with many settings,
    /// exports its configuration to XML using both a file and a memory stream, and reports the timings.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder for files
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodePerf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string xmlFilePath = Path.Combine(tempFolder, "generator_config.xml");

        // --------------------------------------------------------------------
        // Create and configure a barcode generator with many settings
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleTextForPerformanceTest"))
        {
            // General appearance
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Parameters.Barcode.Padding.Left.Point = 5f;
            generator.Parameters.Barcode.Padding.Top.Point = 5f;
            generator.Parameters.Barcode.Padding.Right.Point = 5f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 5f;

            // QR specific settings
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;
            generator.Parameters.Barcode.QR.Version = QRVersion.Version05;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // DataMatrix settings
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // PDF417 settings
            generator.Parameters.Barcode.Pdf417.Columns = 5;
            generator.Parameters.Barcode.Pdf417.IsCode128Emulation = true;

            // Codabar settings
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.B;
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;

            // ITF settings
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.Frame;
            generator.Parameters.Barcode.ITF.BorderThickness.Point = 2f;
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 10;

            // Coupon settings
            generator.Parameters.Barcode.Coupon.SupplementSpace.Point = 5f;

            // AustralianPost settings
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // ----------------------------------------------------------------
            // Measure file‑based XML export
            // ----------------------------------------------------------------
            var swFile = Stopwatch.StartNew();
            generator.ExportToXml(xmlFilePath);
            swFile.Stop();

            // ----------------------------------------------------------------
            // Measure stream‑based XML export
            // ----------------------------------------------------------------
            long streamLength;
            var swStream = Stopwatch.StartNew();
            using (var ms = new MemoryStream())
            {
                generator.ExportToXml(ms);
                ms.Position = 0;
                streamLength = ms.Length;
            }
            swStream.Stop();

            // ----------------------------------------------------------------
            // Output results
            // ----------------------------------------------------------------
            Console.WriteLine($"File export time: {swFile.ElapsedMilliseconds} ms");
            Console.WriteLine($"Stream export time: {swStream.ElapsedMilliseconds} ms");
            Console.WriteLine($"Stream XML size: {streamLength} bytes");
            Console.WriteLine($"File XML size: {new FileInfo(xmlFilePath).Length} bytes");
        }

        // --------------------------------------------------------------------
        // Clean up temporary files
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(xmlFilePath))
                File.Delete(xmlFilePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}