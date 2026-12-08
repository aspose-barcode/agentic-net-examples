using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        // Prepare output file path
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarCodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }
        string outputPath = Path.Combine(outputDir, "ExtendedQR.png");

        // Build extended QR code text with two ECI chunks
        QrExtCodetextBuilder builder = new QrExtCodetextBuilder();
        builder.AddECICodetext(ECIEncodings.UTF8, "Sample1");
        builder.AddECICodetext(ECIEncodings.ISO_8859_3, "Sample2");
        string extendedCodetext = builder.GetExtendedCodetext();

        // Generate QR code in Extended mode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, extendedCodetext))
        {
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Extended;
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended QR with ECI";
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Extended QR code saved to: {outputPath}");
    }
}