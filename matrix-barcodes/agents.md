---
name: matrix-barcodes
description: C# examples for Matrix Barcodes using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Matrix Barcodes

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Matrix Barcodes** category.
This folder contains standalone C# examples for Matrix Barcodes operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [generate-aztec-barcode-with-payload-1234567890-and-save-as-aztecnumericpng.cs](./generate-aztec-barcode-with-payload-1234567890-and-save-as-aztecnumericpng.cs) | `AztecParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate an Aztec barcode with payload "1234567890" and save as AztecNumeric.png. |
| [generate-aztec-barcode-with-payload-aztecdata-and-xdimension-set-to-10-pixels-saving-as-aztecxdim10png.cs](./generate-aztec-barcode-with-payload-aztecdata-and-xdimension-set-to-10-pixels-saving-as-aztecxdim10png.cs) | `AztecParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate an Aztec barcode with payload "AztecData" and XDimension set to 10 pixels, saving... |
| [generate-aztec-barcode-with-payload-aztecexample-and-save-as-aztecdefaultpng.cs](./generate-aztec-barcode-with-payload-aztecexample-and-save-as-aztecdefaultpng.cs) | `AztecParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate an Aztec barcode with payload "AztecExample" and save as AztecDefault.png. |
| [generate-aztec-barcode-with-xdimension-set-to-9-pixels-and-save-as-aztecxdim9png.cs](./generate-aztec-barcode-with-xdimension-set-to-9-pixels-and-save-as-aztecxdim9png.cs) | `AztecParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate an Aztec barcode with XDimension set to 9 pixels and save as AztecXDim9.png. |
| [generate-compact-pdf417-barcode-with-payload-abcdef-and-save-as-compactpdf417alphapng.cs](./generate-compact-pdf417-barcode-with-payload-abcdef-and-save-as-compactpdf417alphapng.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Compact PDF417 barcode with payload "ABCDEF" and save as CompactPdf417Alpha.png... |
| [generate-compact-pdf417-barcode-with-payload-compact123-and-xdimension-set-to-5-pixels-saving-as-compactpdf417xdim5png.cs](./generate-compact-pdf417-barcode-with-payload-compact123-and-xdimension-set-to-5-pixels-saving-as-compactpdf417xdim5png.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Compact PDF417 barcode with payload "Compact123" and XDimension set to 5 pixels... |
| [generate-compact-pdf417-barcode-with-payload-compactdata-and-save-as-compactpdf417defaultpng.cs](./generate-compact-pdf417-barcode-with-payload-compactdata-and-save-as-compactpdf417defaultpng.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Compact PDF417 barcode with payload "CompactData" and save as CompactPdf417Defa... |
| [generate-compact-pdf417-barcode-with-xdimension-set-to-7-pixels-saving-as-compactpdf417xdim7png.cs](./generate-compact-pdf417-barcode-with-xdimension-set-to-7-pixels-saving-as-compactpdf417xdim7png.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Compact PDF417 barcode with XDimension set to 7 pixels, saving as CompactPdf417... |
| [generate-data-matrix-barcode-containing-datamatrixtest-and-save-as-datamatrixdefaultpng.cs](./generate-data-matrix-barcode-containing-datamatrixtest-and-save-as-datamatrixdefaultpng.cs) | `DataMatrixParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Data Matrix barcode containing "DataMatrixTest" and save as DataMatrixDefault.p... |
| [generate-data-matrix-barcode-with-payload-123abc-and-xdimension-set-to-6-pixels-saving-as-datamatrixxdim6png.cs](./generate-data-matrix-barcode-with-payload-123abc-and-xdimension-set-to-6-pixels-saving-as-datamatrixxdim6png.cs) | `DataMatrixParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Data Matrix barcode with payload "123ABC" and XDimension set to 6 pixels, savin... |
| [generate-data-matrix-barcode-with-payload-matrixinfo-and-save-as-datamatrixinfopng.cs](./generate-data-matrix-barcode-with-payload-matrixinfo-and-save-as-datamatrixinfopng.cs) | `DataMatrixParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Data Matrix barcode with payload "MatrixInfo" and save as DataMatrixInfo.png. |
| [generate-data-matrix-barcode-with-xdimension-set-to-5-pixels-and-save-as-datamatrixxdim5png.cs](./generate-data-matrix-barcode-with-xdimension-set-to-5-pixels-and-save-as-datamatrixxdim5png.cs) | `DataMatrixParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Data Matrix barcode with XDimension set to 5 pixels and save as DataMatrixXDim5... |
| [generate-micro-qr-code-barcode-with-payload-1-and-xdimension-set-to-3-pixels-saving-as-microqrminx3png.cs](./generate-micro-qr-code-barcode-with-payload-1-and-xdimension-set-to-3-pixels-saving-as-microqrminx3png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Micro QR Code barcode with payload "1" and XDimension set to 3 pixels, saving a... |
| [generate-micro-qr-code-barcode-with-payload-xyz-and-save-as-microqrxyzpng.cs](./generate-micro-qr-code-barcode-with-payload-xyz-and-save-as-microqrxyzpng.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Micro QR Code barcode with payload "XYZ" and save as MicroQrXYZ.png. |
| [generate-micro-qr-code-barcode-with-short-payload-ab-and-save-as-microqrshortpng.cs](./generate-micro-qr-code-barcode-with-short-payload-ab-and-save-as-microqrshortpng.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Micro QR Code barcode with short payload "AB" and save as MicroQrShort.png. |
| [generate-micro-qr-code-barcode-with-xdimension-set-to-4-pixels-and-save-as-microqrxdim4png.cs](./generate-micro-qr-code-barcode-with-xdimension-set-to-4-pixels-and-save-as-microqrxdim4png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a Micro QR Code barcode with XDimension set to 4 pixels and save as MicroQrXDim4.... |
| [generate-pdf417-barcode-with-payload-1234567890-and-save-as-pdf417defaultpng.cs](./generate-pdf417-barcode-with-payload-1234567890-and-save-as-pdf417defaultpng.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a PDF417 barcode with payload "1234567890" and save as Pdf417Default.png. |
| [generate-pdf417-barcode-with-payload-dataset-and-xdimension-set-to-9-pixels-saving-as-pdf417xdim9png.cs](./generate-pdf417-barcode-with-payload-dataset-and-xdimension-set-to-9-pixels-saving-as-pdf417xdim9png.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a PDF417 barcode with payload "DataSet" and XDimension set to 9 pixels, saving as... |
| [generate-pdf417-barcode-with-payload-errorcorrection-and-save-as-pdf417errorcorrectionpng.cs](./generate-pdf417-barcode-with-payload-errorcorrection-and-save-as-pdf417errorcorrectionpng.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a PDF417 barcode with payload "ErrorCorrection" and save as Pdf417ErrorCorrection... |
| [generate-pdf417-barcode-with-payload-longerdatastring-and-xdimension-set-to-8-pixels-saving-as-pdf417xdim8png.cs](./generate-pdf417-barcode-with-payload-longerdatastring-and-xdimension-set-to-8-pixels-saving-as-pdf417xdim8png.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a PDF417 barcode with payload "LongerDataString" and XDimension set to 8 pixels, ... |
| [generate-pdf417-barcode-with-xdimension-set-to-6-pixels-then-save-as-pdf417xdim6png.cs](./generate-pdf417-barcode-with-xdimension-set-to-6-pixels-then-save-as-pdf417xdim6png.cs) | `Pdf417Parameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a PDF417 barcode with XDimension set to 6 pixels, then save as Pdf417XDim6.png. |
| [generate-qr-code-barcode-using-eci-encoding-utf8-and-save-as-qreciutf8png.cs](./generate-qr-code-barcode-using-eci-encoding-utf8-and-save-as-qreciutf8png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode using ECI encoding UTF8 and save as QrEciUtf8.png. |
| [generate-qr-code-barcode-with-eci-utf8-encoding-and-xdimension-8-pixels-saving-as-qrecix8png.cs](./generate-qr-code-barcode-with-eci-utf8-encoding-and-xdimension-8-pixels-saving-as-qrecix8png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode with ECI UTF8 encoding and XDimension 8 pixels, saving as QrEci... |
| [generate-qr-code-barcode-with-payload-custompayload-and-xdimension-set-to-7-pixels-saving-as-qrcustomx7png.cs](./generate-qr-code-barcode-with-payload-custompayload-and-xdimension-set-to-7-pixels-saving-as-qrcustomx7png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode with payload "CustomPayload" and XDimension set to 7 pixels, sa... |
| [generate-qr-code-barcode-with-payload-largemodules-and-xdimension-set-to-10-pixels-saving-as-qrxdim10png.cs](./generate-qr-code-barcode-with-payload-largemodules-and-xdimension-set-to-10-pixels-saving-as-qrxdim10png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode with payload "LargeModules" and XDimension set to 10 pixels, sa... |
| [generate-qr-code-barcode-with-payload-mixed123-eci-utf8-encoding-and-xdimension-6-pixels-saving-as-qrmixedecix6png.cs](./generate-qr-code-barcode-with-payload-mixed123-eci-utf8-encoding-and-xdimension-6-pixels-saving-as-qrmixedecix6png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode with payload "Mixed123" ECI UTF8 encoding and XDimension 6 pixe... |
| [generate-qr-code-barcode-with-payload-reedsolomon-and-save-as-qrreedsolomonpng.cs](./generate-qr-code-barcode-with-payload-reedsolomon-and-save-as-qrreedsolomonpng.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode with payload "ReedSolomon" and save as QrReedSolomon.png. |
| [generate-qr-code-barcode-with-payload-reedsolomontest-and-xdimension-set-to-12-pixels-saving-as-qrrsx12png.cs](./generate-qr-code-barcode-with-payload-reedsolomontest-and-xdimension-set-to-12-pixels-saving-as-qrrsx12png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode with payload "ReedSolomonTest" and XDimension set to 12 pixels,... |
| [generate-qr-code-barcode-with-payload-sample-text-and-save-as-qrdefaultpng.cs](./generate-qr-code-barcode-with-payload-sample-text-and-save-as-qrdefaultpng.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode with payload "Sample Text" and save as QrDefault.png. |
| [generate-qr-code-barcode-with-xdimension-set-to-8-pixels-then-save-as-qrxdim8png.cs](./generate-qr-code-barcode-with-xdimension-set-to-8-pixels-then-save-as-qrxdim8png.cs) | `QrParameters`, `BarCodeImageFormat`, `BarcodeGenerator` | Generate a QR Code barcode with XDimension set to 8 pixels, then save as QrXDim8.png. |

## Category Statistics
- Total examples: 30
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `AztecParameters`
- `BarCodeImageFormat`
- `BarcodeGenerator`
- `Pdf417Parameters`
- `DataMatrixParameters`
- `QrParameters`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 30
<!-- AUTOGENERATED:END -->
