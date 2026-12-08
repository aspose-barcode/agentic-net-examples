using System;
using System.IO;
using System.Xml;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main(string[] args)
    {
        string imagePath = args.Length > 0 ? args[0] : "hanxin.bmp";
        string xmlPath = args.Length > 1 ? args[1] : "result.xml";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        using (var reader = new BarCodeReader(imagePath, DecodeType.HanXin))
        {
            var results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            string codeText = results[0].CodeText ?? string.Empty;

            using (var writer = XmlWriter.Create(xmlPath, new XmlWriterSettings { Indent = true }))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("Barcode");
                writer.WriteElementString("CodeText", codeText);
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }

            Console.WriteLine($"Decoded CodeText written to {xmlPath}");
        }
    }
}