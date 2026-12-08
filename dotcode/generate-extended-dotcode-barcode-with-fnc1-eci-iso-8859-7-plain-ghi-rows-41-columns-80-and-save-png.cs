using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        // Build extended codetext with FNC1 and plain "GHI"
        DotCodeExtCodetextBuilder textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();
        textBuilder.AddPlainCodetext("GHI");
        string codetext = textBuilder.GetExtendedCodetext();

        // Output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        // Generate DotCode barcode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Set layout
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Set extended mode and ECI encoding
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}