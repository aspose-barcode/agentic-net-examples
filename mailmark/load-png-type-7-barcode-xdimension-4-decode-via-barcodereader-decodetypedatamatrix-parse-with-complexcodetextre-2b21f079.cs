using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

class Program
{
    static void Main()
    {
        // Paths for the generated barcode image and the output text file
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2D_Type7.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CustomerContent.txt");

        // Create Mailmark 2D Type 7 codetext
        var mailmark2D = new Mailmark2DCodetext();
        mailmark2D.DataMatrixType = Mailmark2DType.Type_7;
        mailmark2D.CustomerContent = "CUSTOM";

        // Generate the barcode image with XDimension = 4 pixels
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Read and decode the barcode, then extract CustomerContent
        string extractedContent = string.Empty;
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null && !string.IsNullOrEmpty(decoded.CustomerContent))
                {
                    extractedContent = decoded.CustomerContent;
                    break;
                }
            }
        }

        // Write the extracted CustomerContent to a text file
        File.WriteAllText(outputPath, extractedContent);
    }
}