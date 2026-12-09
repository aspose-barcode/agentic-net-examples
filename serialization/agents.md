---
name: serialization
description: C# examples for Serialization using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Serialization

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Serialization** category.
This folder contains standalone C# examples for Serialization operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`
- `using Aspose.BarCode.BarCodeRecognition;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [after-import-change-qr-payload-and-reexport-modified-generator-state-to-xml.cs](./after-import-change-qr-payload-and-reexport-modified-generator-state-to-xml.cs) | `QrParameters`, `BarcodeGenerator` | After import, change QR payload and re-export the modified generator state to XML. |
| [after-import-modify-macropdf417filename-and-reexport-updated-generator-state-to-xml.cs](./after-import-modify-macropdf417filename-and-reexport-updated-generator-state-to-xml.cs) | `Pdf417Parameters`, `BarcodeGenerator` | After import, modify MacroPdf417FileName and re-export the updated generator state to XML. |
| [change-qr-payload-after-import-and-export-updated-generator-state-to-new-xml-file.cs](./change-qr-payload-after-import-and-export-updated-generator-state-to-new-xml-file.cs) | `QrParameters`, `BarcodeGenerator` | Change QR payload after import and export the updated generator state to a new XML file. |
| [export-australia-post-generator-settings-to-auspost-settingsxml.cs](./export-australia-post-generator-settings-to-auspost-settingsxml.cs) | `AustralianPostShortBarSectionsType`, `BarcodeGenerator` | Export the Australia Post generator settings to "auspost_settings.xml". |
| [export-australia-post-generator-settings-to-auspostxml.cs](./export-australia-post-generator-settings-to-auspostxml.cs) | `AustralianPostShortBarSectionsType`, `BarcodeGenerator` | Export the Australia Post generator settings to "auspost.xml". |
| [export-aztec-generator-settings-to-aztec-settingsxml.cs](./export-aztec-generator-settings-to-aztec-settingsxml.cs) | `AztecParameters`, `BarcodeGenerator` | Export the Aztec generator settings to "aztec_settings.xml". |
| [export-barcodereader-configuration-using-qualitysettingshighperformance-to-local-xml-file-using-exporttoxml-source-image.cs](./export-barcodereader-configuration-using-qualitysettingshighperformance-to-local-xml-file-using-exporttoxml-source-image.cs) | `QualitySettings`, `DecodeType`, `BarCodeReader`, `BarCodeResult` | Export BarCodeReader configuration using QualitySettings.HighPerformance to a local XML fi... |
| [export-barcodereader-configuration-using-qualitysettingshighquality-to-local-xml-file-using-exporttoxml-source-images-ta.cs](./export-barcodereader-configuration-using-qualitysettingshighquality-to-local-xml-file-using-exporttoxml-source-images-ta.cs) | `QualitySettings`, `DecodeType`, `BarCodeReader`, `BarCodeResult` | Export BarCodeReader configuration using QualitySettings.HighQuality to a local XML file u... |
| [export-barcodereader-configuration-with-default-settings-to-local-xml-file-using-exporttoxml-source-images-target-symbol.cs](./export-barcodereader-configuration-with-default-settings-to-local-xml-file-using-exporttoxml-source-images-target-symbol.cs) | `DecodeType`, `BarCodeReader`, `BarCodeResult` | Export BarCodeReader configuration with default settings to a local XML file using ExportT... |
| [export-barcodereader-settings-stripfnc-xdimension-to-xml-file-for-persistence.cs](./export-barcodereader-settings-stripfnc-xdimension-to-xml-file-for-persistence.cs) | `BarCodeReader` | Export BarCodeReader settings (StripFNC, XDimension) to an XML file for persistence. |
| [export-barcodereader-settings-with-stripfnc-true-and-xdimensionmodesmall-to-local-xml-file.cs](./export-barcodereader-settings-with-stripfnc-true-and-xdimensionmodesmall-to-local-xml-file.cs) | `XDimensionMode`, `BarCodeReader` | Export BarCodeReader settings with StripFNC=true and XDimensionMode.Small to a local XML f... |
| [export-codabar-generator-settings-to-codabarxml.cs](./export-codabar-generator-settings-to-codabarxml.cs) | `BarcodeGenerator` | Export the Codabar generator settings to "codabar.xml". |
| [export-code128-generator-generator-settings-to-code128-settingsxml.cs](./export-code128-generator-generator-settings-to-code128-settingsxml.cs) | `BarcodeGenerator` | Export the the Code128 generator generator settings to "code128_settings.xml". |
| [export-code39-generator-settings-to-code39-settingsxml.cs](./export-code39-generator-settings-to-code39-settingsxml.cs) | `BarcodeGenerator` | Export the Code39 generator settings to "code39_settings.xml". |
| [export-code39-generator-settings-to-code39xml.cs](./export-code39-generator-settings-to-code39xml.cs) | `BarcodeGenerator` | Export the Code39 generator settings to "code39.xml". |
| [export-code39extended-generator-settings-to-code39extxml.cs](./export-code39extended-generator-settings-to-code39extxml.cs) | `BarcodeGenerator` | Export the Code39Extended generator settings to "code39ext.xml". |
| [export-datamatrix-generator-settings-to-datamatrix-settingsxml.cs](./export-datamatrix-generator-settings-to-datamatrix-settingsxml.cs) | `DataMatrixParameters`, `BarcodeGenerator` | Export the DataMatrix generator settings to "datamatrix_settings.xml". |
| [export-datamatrix-generator-settings-to-datamatrixxml.cs](./export-datamatrix-generator-settings-to-datamatrixxml.cs) | `DataMatrixParameters`, `BarcodeGenerator` | Export the DataMatrix generator settings to "datamatrix.xml". |
| [export-default-barcodegenerator-settings-to-xml-reimport-and-generate-png-barcode.cs](./export-default-barcodegenerator-settings-to-xml-reimport-and-generate-png-barcode.cs) | `BarcodeGenerator` | Export default BarcodeGenerator settings to XML, re-import, and generate a PNG barcode. |
| [export-default-barcodereader-configuration-to-xml-reimport-assign-image-and-decode-barcodes-reassign-source-image-and-ba.cs](./export-default-barcodereader-configuration-to-xml-reimport-assign-image-and-decode-barcodes-reassign-source-image-and-ba.cs) | `BarCodeReader` | Export default BarCodeReader configuration to XML, re-import, assign image, and decode bar... |
| [export-deutsche-post-identcode-generator-settings-to-depost-settingsxml.cs](./export-deutsche-post-identcode-generator-settings-to-depost-settingsxml.cs) | `BarcodeGenerator` | Export the Deutsche Post Identcode generator settings to "depost_settings.xml". |
| [export-deutsche-post-identcode-generator-settings-to-depostxml.cs](./export-deutsche-post-identcode-generator-settings-to-depostxml.cs) | `BarcodeGenerator` | Export the Deutsche Post Identcode generator settings to "depost.xml". |
| [export-ean13-generator-settings-to-ean13xml.cs](./export-ean13-generator-settings-to-ean13xml.cs) | `BarcodeGenerator` | Export the EAN13 generator settings to "ean13.xml". |
| [export-generator-state-to-xml-import-generate-png-barcode-and-save-to-specified-path.cs](./export-generator-state-to-xml-import-generate-png-barcode-and-save-to-specified-path.cs) | `BarcodeGenerator` | Export generator state to XML, import, generate PNG barcode, and save to specified path. |
| [export-generator-state-to-xml-import-into-second-generator-instance-and-generate-png.cs](./export-generator-state-to-xml-import-into-second-generator-instance-and-generate-png.cs) | `BarcodeGenerator` | Export generator state to XML, import into a second generator instance, and generate PNG. |
| [export-generator-state-to-xml-reset-stream-import-back-and-generate-png-barcode.cs](./export-generator-state-to-xml-reset-stream-import-back-and-generate-png-barcode.cs) | `BarcodeGenerator` | Export generator state to XML, reset stream, import back, and generate PNG barcode. |
| [export-gs1-code128-generator-settings-to-gs1c128-settingsxml.cs](./export-gs1-code128-generator-settings-to-gs1c128-settingsxml.cs) | `BarcodeGenerator` | Export the GS1 Code128 generator settings to "gs1c128_settings.xml". |
| [export-gs1-code128-generator-settings-to-gs1code128xml.cs](./export-gs1-code128-generator-settings-to-gs1code128xml.cs) | `BarcodeGenerator` | Export the GS1 Code128 generator settings to "gs1code128.xml". |
| [export-gs1-data-matrix-generator-settings-to-gs1datamatrixxml.cs](./export-gs1-data-matrix-generator-settings-to-gs1datamatrixxml.cs) | `DataMatrixParameters`, `BarcodeGenerator` | Export the GS1 Data Matrix generator settings to "gs1datamatrix.xml". |
| [export-gs1-data-matrix-generator-settings-to-gs1dm-settingsxml.cs](./export-gs1-data-matrix-generator-settings-to-gs1dm-settingsxml.cs) | `DataMatrixParameters`, `BarcodeGenerator` | Export the GS1 Data Matrix generator settings to "gs1dm_settings.xml". |
| [export-gs1-qr-code-generator-settings-to-gs1qr-settingsxml.cs](./export-gs1-qr-code-generator-settings-to-gs1qr-settingsxml.cs) | `QrParameters`, `BarcodeGenerator` | Export the GS1 QR Code generator settings to "gs1qr_settings.xml". |
| [export-gs1-qr-code-generator-settings-to-gs1qrxml.cs](./export-gs1-qr-code-generator-settings-to-gs1qrxml.cs) | `QrParameters`, `BarcodeGenerator` | Export the GS1 QR Code generator settings to "gs1qr.xml". |
| [export-han-xin-generator-settings-to-hanxin-settingsxml.cs](./export-han-xin-generator-settings-to-hanxin-settingsxml.cs) | `BarcodeGenerator` | Export the Han Xin generator settings to "hanxin_settings.xml". |
| [export-han-xin-generator-settings-to-hanxinxml.cs](./export-han-xin-generator-settings-to-hanxinxml.cs) | `BarcodeGenerator` | Export the Han Xin generator settings to "hanxin.xml". |
| [export-interleaved2of5-generator-settings-to-int2of5xml.cs](./export-interleaved2of5-generator-settings-to-int2of5xml.cs) | `BarcodeGenerator` | Export the Interleaved2of5 generator settings to "int2of5.xml". |
| [export-macropdf417-barcodegenerator-state-to-xml-file-for-later-reuse.cs](./export-macropdf417-barcodegenerator-state-to-xml-file-for-later-reuse.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Export a MacroPdf417 BarcodeGenerator state to an XML file for later reuse. |
| [export-maxicode-generator-settings-to-maxicode-settingsxml.cs](./export-maxicode-generator-settings-to-maxicode-settingsxml.cs) | `BarcodeGenerator` | Export the MaxiCode generator settings to "maxicode_settings.xml". |
| [export-maxicode-generator-settings-to-maxicodexml.cs](./export-maxicode-generator-settings-to-maxicodexml.cs) | `BarcodeGenerator` | Export the MaxiCode generator settings to "maxicode.xml". |
| [export-msi-generator-settings-to-msixml.cs](./export-msi-generator-settings-to-msixml.cs) | `BarcodeGenerator` | Export the MSI generator settings to "msi.xml". |
| [export-pdf417-generator-settings-to-pdf417-settingsxml.cs](./export-pdf417-generator-settings-to-pdf417-settingsxml.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Export the PDF417 generator settings to "pdf417_settings.xml". |
| [export-pdf417-generator-settings-to-pdf417xml.cs](./export-pdf417-generator-settings-to-pdf417xml.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Export the PDF417 generator settings to "pdf417.xml". |
| [export-postnet-generator-settings-to-postnet-settingsxml.cs](./export-postnet-generator-settings-to-postnet-settingsxml.cs) | `BarcodeGenerator` | Export the Postnet generator settings to "postnet_settings.xml". |
| [export-postnet-generator-settings-to-postnetxml.cs](./export-postnet-generator-settings-to-postnetxml.cs) | `BarcodeGenerator` | Export the Postnet generator settings to "postnet.xml". |
| [export-qr-barcodegenerator-configuration-to-xml-file-for-future-reuse.cs](./export-qr-barcodegenerator-configuration-to-xml-file-for-future-reuse.cs) | `QrParameters`, `BarcodeGenerator` | Export a QR BarcodeGenerator configuration to an XML file for future reuse. |
| [export-qr-code-generator-settings-to-qr-settingsxml.cs](./export-qr-code-generator-settings-to-qr-settingsxml.cs) | `QrParameters`, `BarcodeGenerator` | Export the QR Code generator settings to "qr_settings.xml". |
| [export-qr-generator-settings-through-xml-stream-to-local-xml-file.cs](./export-qr-generator-settings-through-xml-stream-to-local-xml-file.cs) | `QrParameters`, `BarcodeGenerator` | Export QR generator settings through an XML stream to a local XML file. |
| [export-reader-state-to-xml-import-into-second-barcodereader-assign-image-and-decode-reassign-source-image-and-barcoderea.cs](./export-reader-state-to-xml-import-into-second-barcodereader-assign-image-and-decode-reassign-source-image-and-barcoderea.cs) | `BarCodeReader` | Export reader state to XML, import into a second BarCodeReader, assign image, and decode R... |
| [export-reader-state-to-xml-reset-stream-import-back-assign-image-and-decode-reassign-source-image-and-barcodereadtype-af.cs](./export-reader-state-to-xml-reset-stream-import-back-assign-image-and-decode-reassign-source-image-and-barcodereadtype-af.cs) | `BarCodeReader` | Export reader state to XML, reset stream, import back, assign image, and decode Reassign t... |
| [export-rm4scc-generator-settings-to-rm4scc-settingsxml.cs](./export-rm4scc-generator-settings-to-rm4scc-settingsxml.cs) | `BarcodeGenerator` | Export the RM4SCC generator settings to "rm4scc_settings.xml". |
| [export-rm4scc-generator-settings-to-rm4sccxml.cs](./export-rm4scc-generator-settings-to-rm4sccxml.cs) | `BarcodeGenerator` | Export the RM4SCC generator settings to "rm4scc.xml". |
| [export-upca-generator-settings-to-upcaxml.cs](./export-upca-generator-settings-to-upcaxml.cs) | `BarcodeGenerator` | Export the UPC-A generator settings to "upca.xml". |
| [export-valid-macropdf417-generator-configuration-including-supplied-macro-metadata-to-local-xml-file.cs](./export-valid-macropdf417-generator-configuration-including-supplied-macro-metadata-to-local-xml-file.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Export a valid MacroPdf417 generator configuration, including supplied macro metadata, to ... |
| [import-barcodereader-state-from-xml-memorystream-assign-png-image-set-barcodereadtype-to-decodetypepdf417-then-read-reas.cs](./import-barcodereader-state-from-xml-memorystream-assign-png-image-set-barcodereadtype-to-decodetypepdf417-then-read-reas.cs) | `Pdf417Parameters`, `DecodeType`, `BarCodeReader` | Import BarCodeReader state from XML MemoryStream, assign PNG image, set BarCodeReadType to... |
| [import-barcodereader-xml-assign-bmp-image-set-barcodereadtype-to-decodetypepdf417-and-read-barcodes-reassign-source-imag.cs](./import-barcodereader-xml-assign-bmp-image-set-barcodereadtype-to-decodetypepdf417-and-read-barcodes-reassign-source-imag.cs) | `Pdf417Parameters`, `DecodeType`, `BarCodeReader` | Import BarCodeReader XML, assign a BMP image, set BarCodeReadType to DecodeType.Pdf417, an... |
| [import-barcodereader-xml-assign-gif-image-set-barcodereadtype-to-decodetypepdf417-and-read-barcodes-reassign-source-imag.cs](./import-barcodereader-xml-assign-gif-image-set-barcodereadtype-to-decodetypepdf417-and-read-barcodes-reassign-source-imag.cs) | `Pdf417Parameters`, `DecodeType`, `BarCodeReader` | Import BarCodeReader XML, assign GIF image, set BarCodeReadType to DecodeType.Pdf417, and ... |
| [import-barcodereader-xml-assign-tiff-image-set-barcodereadtype-to-decodetypepdf417-and-read-barcodes-reassign-source-ima.cs](./import-barcodereader-xml-assign-tiff-image-set-barcodereadtype-to-decodetypepdf417-and-read-barcodes-reassign-source-ima.cs) | `Pdf417Parameters`, `DecodeType`, `BarCodeReader` | Import BarCodeReader XML, assign TIFF image, set BarCodeReadType to DecodeType.Pdf417, and... |
| [import-generator-xml-modify-macropdf417timestamp-and-reexport-updated-state-to-new-xml-file.cs](./import-generator-xml-modify-macropdf417timestamp-and-reexport-updated-state-to-new-xml-file.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Import generator XML, modify MacroPdf417TimeStamp, and re-export the updated state to a ne... |
| [import-generator-xml-set-macropdf417segmentscount-and-generate-png-barcode-with-updated-settings.cs](./import-generator-xml-set-macropdf417segmentscount-and-generate-png-barcode-with-updated-settings.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Import generator XML, set MacroPdf417SegmentsCount, and generate PNG barcode with updated ... |
| [import-macropdf417-generator-state-from-xml-memorystream-and-save-png-barcode.cs](./import-macropdf417-generator-state-from-xml-memorystream-and-save-png-barcode.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Import MacroPdf417 generator state from an XML MemoryStream and save the PNG barcode. |
| [import-macropdf417-generator-xml-file-and-generate-png-barcode-image.cs](./import-macropdf417-generator-xml-file-and-generate-png-barcode-image.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Import a MacroPdf417 generator XML file and generate a PNG barcode image. |
| [import-qr-generator-state-from-xml-memorystream-and-save-resulting-png.cs](./import-qr-generator-state-from-xml-memorystream-and-save-resulting-png.cs) | `QrParameters`, `BarcodeGenerator` | Import QR generator state from an XML MemoryStream and save the resulting PNG. |
| [import-qr-generator-xml-file-and-produce-png-barcode-image.cs](./import-qr-generator-xml-file-and-produce-png-barcode-image.cs) | `QrParameters`, `BarcodeGenerator` | Import a QR generator XML file and produce a PNG barcode image. |
| [import-qr-generator-xml-modify-payload-and-reexport-updated-configuration-to-xml.cs](./import-qr-generator-xml-modify-payload-and-reexport-updated-configuration-to-xml.cs) | `QrParameters`, `BarcodeGenerator` | Import QR generator XML, modify payload, and re-export the updated configuration to XML. |
| [modify-macropdf417checksum-after-import-and-reexport-generator-state-to-new-xml-file.cs](./modify-macropdf417checksum-after-import-and-reexport-generator-state-to-new-xml-file.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Modify MacroPdf417Checksum after import and re-export the generator state to a new XML fil... |
| [on-windows-import-code128-settings-from-code128-settingsxml-and-save-barcode-as-emf.cs](./on-windows-import-code128-settings-from-code128-settingsxml-and-save-barcode-as-emf.cs) |  | On Windows, import Code128 settings from "code128_settings.xml" and save the barcode as EM... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeaztec-an.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeaztec-an.cs) | `AztecParameters`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeaztec-us.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeaztec-us.cs) | `AztecParameters`, `QualitySettings`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeaztec-wi.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeaztec-wi.cs) | `AztecParameters`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypedatamatr.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypedatamatr.cs) | `DataMatrixParameters`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypepdf417-a.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypepdf417-a.cs) | `Pdf417Parameters`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypepdf417-u.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypepdf417-u.cs) | `Pdf417Parameters`, `QualitySettings`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypepdf417-w.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypepdf417-w.cs) | `Pdf417Parameters`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeqr-and-s.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeqr-and-s.cs) | `QrParameters`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeqr-using.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeqr-using.cs) | `QrParameters`, `QualitySettings`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeqr-with.cs](./restore-barcodereader-settings-from-supplied-xml-then-assign-supplied-png-file-set-barcodereadtype-to-decodetypeqr-with.cs) | `QrParameters`, `DecodeType`, `BarCodeReader` | Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set Bar... |
| [restore-supplied-barcodegenerator-xml-configuration-and-export-its-settings-to-new-local-xml-file.cs](./restore-supplied-barcodegenerator-xml-configuration-and-export-its-settings-to-new-local-xml-file.cs) | `BarcodeGenerator` | Restore a supplied BarcodeGenerator XML configuration and export its settings to a new loc... |
| [restore-supplied-barcodereader-xml-settings-and-export-them-to-new-local-xml-file.cs](./restore-supplied-barcodereader-xml-settings-and-export-them-to-new-local-xml-file.cs) | `BarCodeReader` | Restore supplied BarCodeReader XML settings and export them to a new local XML file. |
| [restore-supplied-barcodereader-xml-settings-set-qualitysettingsxdimension-to-xdimensionmodesmall-and-reexport-to-new-xml.cs](./restore-supplied-barcodereader-xml-settings-set-qualitysettingsxdimension-to-xdimensionmodesmall-and-reexport-to-new-xml.cs) | `QualitySettings`, `XDimensionMode`, `BarCodeReader` | Restore supplied BarCodeReader XML settings, set QualitySettings.XDimension to XDimensionM... |
| [serialize-barcodereader-configuration-with-stripfnc-and-xdimension-into-xml-memorystream.cs](./serialize-barcodereader-configuration-with-stripfnc-and-xdimension-into-xml-memorystream.cs) | `BarCodeReader` | Serialize BarCodeReader configuration with StripFNC and XDimension into an XML MemoryStrea... |
| [serialize-macropdf417-barcodegenerator-state-into-xml-memorystream-for-subsequent-import.cs](./serialize-macropdf417-barcodegenerator-state-into-xml-memorystream-for-subsequent-import.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Serialize a MacroPdf417 BarcodeGenerator state into an XML MemoryStream for subsequent imp... |
| [serialize-macropdf417-generator-to-xml-import-and-generate-png-preserving-all-macro-properties.cs](./serialize-macropdf417-generator-to-xml-import-and-generate-png-preserving-all-macro-properties.cs) | `Pdf417Parameters`, `BarcodeGenerator` | Serialize MacroPdf417 generator to XML, import, and generate PNG preserving all macro prop... |
| [serialize-qr-barcodegenerator-state-into-xml-memorystream-for-later-import.cs](./serialize-qr-barcodegenerator-state-into-xml-memorystream-for-later-import.cs) | `QrParameters`, `BarcodeGenerator` | Serialize a QR BarcodeGenerator state into an XML MemoryStream for later import. |
| [serialize-qr-generator-to-xml-import-and-generate-png-using-restored-configuration.cs](./serialize-qr-generator-to-xml-import-and-generate-png-using-restored-configuration.cs) | `QrParameters`, `BarcodeGenerator` | Serialize QR generator to XML, import, and generate PNG using the restored configuration. |

## Category Statistics
- Total examples: 83
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `QrParameters`
- `BarcodeGenerator`
- `Pdf417Parameters`
- `AustralianPostShortBarSectionsType`
- `AztecParameters`
- `QualitySettings`
- `DecodeType`
- `BarCodeReader`
- `BarCodeResult`
- `XDimensionMode`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 83
<!-- AUTOGENERATED:END -->
