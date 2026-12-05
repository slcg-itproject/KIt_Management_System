<%@ Page Title="Print Identity Card" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IdentityCardPrint.aspx.cs" Inherits="CG_Dashboard.IdentityCardPrint" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Screen Styles - Controls */
        .no-print {
            display: block;
        }
        .page-header {
            color: #0a4b6e;
            font-weight: 700;
            padding: 15px 0;
        }
        .status-badge {
            padding: 5px 10px;
            border-radius: 20px;
            font-weight: bold;
            font-size: 12px;
            display: inline-block;
        }
        .status-approved { background: #28a745; color: white; }
        .print-controls {
            text-align: center;
            padding: 20px;
            background: white;
            border-radius: 5px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }
        .print-controls .btn {
            margin: 0 5px;
            padding: 10px 30px;
            min-width: 150px;
        }
        .duplex-instructions {
            background: #fff3cd;
            border: 1px solid #ffc107;
            border-radius: 5px;
            padding: 15px;
            margin-bottom: 20px;
            text-align: left;
        }
        .duplex-instructions ol {
            margin-bottom: 0;
            padding-left: 20px;
        }
        .print-section {
            display: flex;
            justify-content: center;
            gap: 30px;
            flex-wrap: wrap;
            margin: 20px 0;
        }
        .print-section .card-preview {
            text-align: center;
        }
        .print-section .card-preview .label {
            display: block;
            margin-top: 8px;
            font-weight: bold;
            color: #0a4b6e;
        }
        .btn-front {
            background: #0a4b6e;
            color: white;
        }
        .btn-front:hover {
            background: #0d5c85;
            color: white;
        }
        .btn-back {
            background: #6c757d;
            color: white;
        }
        .btn-back:hover {
            background: #5a6268;
            color: white;
        }
        .btn-both {
            background: #28a745;
            color: white;
        }
        .btn-both:hover {
            background: #218838;
            color: white;
        }

        /* ===== CARD CONTAINER - EXACT 8.5cm x 6cm ===== */
        .card-wrapper {
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 20px;
            background: #f0f2f5;
        }
        
        .card-container {
            width: 8.5cm;
            height: 6cm;
            position: relative;
            background: white;
            border-radius: 4px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.15);
            overflow: hidden;
            margin: 0 auto;
        }
        
        /* Card Front */
        .card-front {
            width: 100%;
            height: 100%;
            background: linear-gradient(135deg, #ffffff 0%, #f5f8fc 100%);
            position: relative;
            padding: 4px 6px;
            box-sizing: border-box;
            display: flex;
            flex-direction: column;
        }
        
        /* Card Back */
        .card-back {
            width: 100%;
            height: 100%;
            background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
            position: relative;
            padding: 4px 6px;
            box-sizing: border-box;
            display: flex;
            flex-direction: column;
        }
        
        /* Card Border */
        .card-front::before, .card-back::before {
            content: '';
            position: absolute;
            top: 2px;
            left: 2px;
            right: 2px;
            bottom: 2px;
            border: 1px solid #0a4b6e;
            border-radius: 3px;
            pointer-events: none;
        }
        
        /* Watermark */
        .watermark {
            position: absolute;
            opacity: 0.03;
            font-size: 40px;
            right: 5px;
            bottom: 5px;
            transform: rotate(-15deg);
            color: #0a4b6e;
            pointer-events: none;
            font-weight: bold;
        }
        
        /* Card Title */
        .card-title {
            text-align: center;
            color: #0a4b6e;
            font-size: 7px;
            font-weight: bold;
            border-bottom: 1px solid #0a4b6e;
            padding-bottom: 2px;
            margin-bottom: 3px;
            letter-spacing: 0.5px;
            line-height: 1.2;
        }
        .card-title .logo-text {
            font-size: 8px;
        }
        .card-title .sub-title {
            font-size: 5px;
            font-weight: normal;
            color: #555;
        }
        
        /* Photo Section */
        .photo-section {
            float: left;
            width: 20%;
            text-align: center;
            margin-right: 4px;
        }
        .photo-section img {
            width: 100%;
            max-width: 28px;
            height: auto;
            max-height: 34px;
            border: 1px solid #0a4b6e;
            border-radius: 2px;
            object-fit: cover;
        }
        .photo-placeholder {
            width: 28px;
            height: 34px;
            border: 1px solid #0a4b6e;
            border-radius: 2px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            background: #f0f0f0;
            color: #ccc;
            font-size: 12px;
        }
        .photo-label {
            font-size: 4px;
            color: #666;
            display: block;
        }
        
        /* Details Section */
        .details-section {
            float: left;
            width: 76%;
        }
        .detail-row {
            display: flex;
            padding: 0.5px 0;
            font-size: 4.5px;
            line-height: 1.3;
        }
        .detail-label {
            font-weight: bold;
            width: 30%;
            color: #0a4b6e;
            flex-shrink: 0;
            font-size: 4.5px;
        }
        .detail-value {
            flex: 1;
            font-size: 4.5px;
            color: #333;
            word-break: break-all;
        }
        
        /* Clearfix */
        .clearfix::after {
            content: "";
            clear: both;
            display: table;
        }
        
        /* Signature Section */
        .signature-section {
            margin-top: auto;
            padding-top: 2px;
            border-top: 1px solid #0a4b6e;
        }
        .signature-line {
            display: flex;
            justify-content: space-between;
            margin-top: 2px;
        }
        .signature-line div {
            text-align: center;
            font-size: 4px;
        }
        .signature-line .line {
            border-bottom: 0.5px solid #000;
            padding: 1px 5px;
            margin-bottom: 1px;
            min-width: 40px;
        }
        .signature-line .label {
            font-size: 3.5px;
            color: #666;
        }
        
        /* Footer */
        .footer-text {
            text-align: center;
            font-size: 3.5px;
            color: #888;
            border-top: 0.5px solid #ddd;
            padding-top: 2px;
            margin-top: auto;
            line-height: 1.2;
        }
        
        /* Back Side Styles */
        .back-title {
            text-align: center;
            color: #0a4b6e;
            font-size: 6px;
            font-weight: bold;
            border-bottom: 1px solid #0a4b6e;
            padding-bottom: 2px;
            margin-bottom: 3px;
        }
        .back-content {
            flex: 1;
            display: flex;
            flex-direction: column;
        }
        .back-detail-row {
            display: flex;
            padding: 1px 0;
            font-size: 4.5px;
            line-height: 1.3;
        }
        .back-detail-label {
            font-weight: bold;
            width: 35%;
            color: #0a4b6e;
            flex-shrink: 0;
            font-size: 4.5px;
        }
        .back-detail-value {
            flex: 1;
            font-size: 4.5px;
            color: #333;
        }
        .barcode-section {
            text-align: center;
            margin: 2px 0;
        }
        .barcode-box {
            border: 0.5px solid #333;
            padding: 2px 5px;
            display: inline-block;
            background: white;
        }
        .barcode-text {
            font-family: 'Courier New', monospace;
            font-size: 5px;
            letter-spacing: 1px;
        }
        .warning-text {
            color: #dc3545;
            font-size: 3.5px;
            text-align: center;
            margin-top: auto;
            line-height: 1.2;
        }
        .warning-text ul {
            list-style: none;
            padding: 0;
            margin: 1px 0;
            display: inline-block;
            text-align: left;
            font-size: 3.5px;
        }
        .warning-text ul li {
            display: inline;
            margin: 0 3px;
        }
        .ref-text {
            font-size: 3.5px;
            color: #666;
            text-align: center;
        }

        /* ===== SEPARATE FRONT PRINT STYLES ===== */
        @media print {
            /* Hide all non-print elements */
            .no-print {
                display: none !important;
            }
            
            /* Hide master page content */
            .navbar, .sidebar, .footer, .header, .top-nav, 
            #ctl00_ContentPlaceHolder1, #ctl00_ContentPlaceHolder2,
            .container-fluid, .row, .col-12, .col-md-12 {
                display: none !important;
            }
            
            /* Page settings */
            @page {
                size: 8.5cm 6cm;
                margin: 0;
                padding: 0;
            }
            
            body {
                margin: 0;
                padding: 0;
                background: white;
            }
        }

        /* ===== FRONT SIDE PRINT ===== */
        @media print and (body.print-front) {
            .card-wrapper {
                display: block !important;
                padding: 0 !important;
                margin: 0 !important;
                background: white !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
                width: 8.5cm !important;
                height: 6cm !important;
            }
            
            .card-container {
                width: 8.5cm !important;
                height: 6cm !important;
                box-shadow: none !important;
                border-radius: 0 !important;
                margin: 0 !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
            }
            
            .card-front {
                display: block !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
                width: 8.5cm !important;
                height: 6cm !important;
                padding: 4px 6px !important;
                box-sizing: border-box !important;
                border: 0.5px solid #0a4b6e !important;
                border-radius: 3px !important;
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
                page-break-after: always !important;
            }
            
            .card-back {
                display: none !important;
            }
        }

        /* ===== BACK SIDE PRINT ===== */
        @media print and (body.print-back) {
            .card-wrapper {
                display: block !important;
                padding: 0 !important;
                margin: 0 !important;
                background: white !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
                width: 8.5cm !important;
                height: 6cm !important;
            }
            
            .card-container {
                width: 8.5cm !important;
                height: 6cm !important;
                box-shadow: none !important;
                border-radius: 0 !important;
                margin: 0 !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
            }
            
            .card-back {
                display: block !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
                width: 8.5cm !important;
                height: 6cm !important;
                padding: 4px 6px !important;
                box-sizing: border-box !important;
                border: 0.5px solid #0a4b6e !important;
                border-radius: 3px !important;
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
                page-break-after: avoid !important;
            }
            
            .card-front {
                display: none !important;
            }
        }

        /* ===== BOTH SIDES PRINT ===== */
        @media print and (body.print-both) {
            .card-wrapper {
                display: block !important;
                padding: 0 !important;
                margin: 0 !important;
                background: white !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
                width: 8.5cm !important;
                height: 6cm !important;
            }
            
            .card-container {
                width: 8.5cm !important;
                height: 6cm !important;
                box-shadow: none !important;
                border-radius: 0 !important;
                margin: 0 !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
            }
            
            .card-front {
                display: block !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
                width: 8.5cm !important;
                height: 6cm !important;
                padding: 4px 6px !important;
                box-sizing: border-box !important;
                border: 0.5px solid #0a4b6e !important;
                border-radius: 3px !important;
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
                page-break-after: always !important;
            }
            
            .card-back {
                display: block !important;
                position: absolute !important;
                top: 0 !important;
                left: 0 !important;
                width: 8.5cm !important;
                height: 6cm !important;
                padding: 4px 6px !important;
                box-sizing: border-box !important;
                border: 0.5px solid #0a4b6e !important;
                border-radius: 3px !important;
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
                page-break-after: avoid !important;
            }
        }

        /* Keep all colors and borders for print */
        @media print {
            .card-front, .card-back, .detail-row, .signature-section, .barcode-box,
            .photo-section img, .photo-placeholder {
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
            }
            
            .card-title, .back-title {
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
            }
            
            .card-front::before, .card-back::before {
                border: 0.5px solid #0a4b6e !important;
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
            }
            
            .watermark {
                opacity: 0.03 !important;
                -webkit-print-color-adjust: exact !important;
                print-color-adjust: exact !important;
            }
            
            .card-container {
                overflow: hidden !important;
            }
        }

        /* Screen preview - scaled up for visibility */
        @media screen {
            .card-wrapper {
                padding: 30px;
                background: #f0f2f5;
                min-height: 400px;
                display: flex;
                justify-content: center;
                align-items: center;
            }
            .card-container {
                transform: scale(2.2);
                transform-origin: center center;
                box-shadow: 0 8px 30px rgba(0,0,0,0.2);
            }
            @media (max-width: 768px) {
                .card-container {
                    transform: scale(1.2);
                }
            }
            @media (max-width: 480px) {
                .card-container {
                    transform: scale(0.9);
                }
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <asp:HiddenField ID="hdnFormID" runat="server" />
    <asp:HiddenField ID="hdnMSG_RefID" runat="server" />
    <asp:HiddenField ID="hdnPrintMode" runat="server" Value="both" />

    <!-- Print Controls - Visible only on screen -->
    <div class="container-fluid no-print">
        <div class="row">
            <div class="col-12">
                <h3 class="page-header">
                    <i class="fas fa-print"></i> Print Identity Card
                    <asp:Label ID="lblStatus" runat="server" CssClass="status-badge status-approved float-end mt-1"></asp:Label>
                </h3>
                <hr />
            </div>
        </div>

        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-dismissible fade show" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </asp:Panel>

        <!-- Print Controls -->
        <div class="print-controls">
            <div class="row">
                <div class="col-md-12">
                    <h5><i class="fas fa-cog"></i> Print Options</h5>
                    <div class="duplex-instructions">
                        <i class="fas fa-info-circle"></i> 
                        <strong>Printing Instructions:</strong>
                        <ol>
                            <li><strong>Front Side:</strong> Click "Print Front Side" to print the front of the card</li>
                            <li><strong>Back Side:</strong> After printing the front, flip the paper and click "Print Back Side"</li>
                            <li><strong>Both Sides:</strong> Click "Print Both Sides" for duplex printing (if your printer supports it)</li>
                            <li>Card size: 8.5cm x 6cm - Make sure printer settings match this size</li>
                        </ol>
                    </div>
                    <div class="print-section">
                        <div class="card-preview">
                            <asp:Button ID="btnPrintFront" runat="server" Text="Print Front Side" CssClass="btn btn-front btn-lg" OnClientClick="printFront(); return false;" />
                            <span class="label"><i class="fas fa-id-card"></i> Front Side</span>
                        </div>
                        <div class="card-preview">
                            <asp:Button ID="btnPrintBack" runat="server" Text="Print Back Side" CssClass="btn btn-back btn-lg" OnClientClick="printBack(); return false;" />
                            <span class="label"><i class="fas fa-id-card"></i> Back Side</span>
                        </div>
                        <div class="card-preview">
                            <asp:Button ID="btnPrintBoth" runat="server" Text="Print Both Sides" CssClass="btn btn-both btn-lg" OnClientClick="printBoth(); return false;" />
                            <span class="label"><i class="fas fa-print"></i> Duplex</span>
                        </div>
                    </div>
                    <div style="margin-top: 15px;">
                        <asp:Button ID="btnBack" runat="server" Text="Back to List" CssClass="btn btn-secondary" OnClick="btnBack_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Card Front Preview -->
    <div class="card-wrapper" id="cardWrapper">
        <div class="card-container" id="cardContainer">
            <!-- ====== CARD FRONT ====== -->
            <div class="card-front" id="cardFront">
                <div class="watermark">CG</div>
                
                <!-- Card Title -->
                <div class="card-title">
                    <span class="logo-text">SRI LANKA COAST GUARD</span>
                    <br />
                    <span class="sub-title">IDENTITY CARD</span>
                </div>

                <!-- Content -->
                <div class="clearfix" style="flex: 1;">
                    <!-- Photo -->
                    <div class="photo-section">
                        <asp:Image ID="imgPersonPhoto" runat="server" CssClass="img-fluid" />
                        <div id="divPhotoPlaceholder" runat="server" class="photo-placeholder">
                            <i class="fas fa-user"></i>
                        </div>
                        <span class="photo-label">Photo</span>
                    </div>
                    
                    <!-- Details -->
                    <div class="details-section">
                        <div class="detail-row">
                            <span class="detail-label">Surname:</span>
                            <span class="detail-value"><asp:Label ID="lblSurname" runat="server" /></span>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Other Names:</span>
                            <span class="detail-value"><asp:Label ID="lblOtherNames" runat="server" /></span>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Rank/Rate:</span>
                            <span class="detail-value"><asp:Label ID="lblRankRate" runat="server" /></span>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Official No:</span>
                            <span class="detail-value"><asp:Label ID="lblOfficialNumber" runat="server" /></span>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">National ID:</span>
                            <span class="detail-value"><asp:Label ID="lblNationalID" runat="server" /></span>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Blood Group:</span>
                            <span class="detail-value"><asp:Label ID="lblBloodGroup" runat="server" /></span>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">DOB:</span>
                            <span class="detail-value"><asp:Label ID="lblDateOfBirth" runat="server" /></span>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Height:</span>
                            <span class="detail-value"><asp:Label ID="lblHeight" runat="server" /></span>
                        </div>
                        <div class="detail-row">
                            <span class="detail-label">Eyes/Hair:</span>
                            <span class="detail-value"><asp:Label ID="lblColorEyes" runat="server" /> / <asp:Label ID="lblColorHair" runat="server" /></span>
                        </div>
                    </div>
                </div>

                <!-- Signature Section -->
                <div class="signature-section">
                    <div class="detail-row" style="font-size:4px; padding:1px 0;">
                        <span class="detail-label" style="font-size:4px;">Card No:</span>
                        <span class="detail-value" style="font-size:4px; font-weight:bold;"><asp:Label ID="lblCardNumber" runat="server" /></span>
                    </div>
                    <div class="detail-row" style="font-size:4px; padding:1px 0;">
                        <span class="detail-label" style="font-size:4px;">Issue Date:</span>
                        <span class="detail-value" style="font-size:4px;"><asp:Label ID="lblIssueDate" runat="server" /></span>
                    </div>
                    <div class="detail-row" style="font-size:4px; padding:1px 0;">
                        <span class="detail-label" style="font-size:4px;">Valid Till:</span>
                        <span class="detail-value" style="font-size:4px;"><asp:Label ID="lblValidTill" runat="server" /></span>
                    </div>
                    
                    <div class="signature-line">
                        <div>
                            <div class="line">________________</div>
                            <span class="label">Signature of Bearer</span>
                        </div>
                        <div>
                            <div class="line">________________</div>
                            <span class="label">Signature of Director (P&A)</span>
                        </div>
                    </div>
                </div>

                <div class="footer-text">
                    <asp:Label ID="lblRefNumber" runat="server" /> | Property of SLCG
                </div>
            </div>

            <!-- ====== CARD BACK ====== -->
            <div class="card-back" id="cardBack">
                <div class="watermark">CG</div>
                
                <!-- Back Title -->
                <div class="back-title">
                    <i class="fas fa-info-circle" style="font-size:5px;"></i> IMPORTANT INFORMATION
                </div>

                <!-- Back Content -->
                <div class="back-content">
                    <div class="back-detail-row">
                        <span class="back-detail-label">Identification Mark:</span>
                        <span class="back-detail-value"><asp:Label ID="lblIdentificationMark" runat="server" /></span>
                    </div>
                    <div class="back-detail-row">
                        <span class="back-detail-label">Ship/Establishment:</span>
                        <span class="back-detail-value"><asp:Label ID="lblShipEstablishment" runat="server" /></span>
                    </div>
                    <div class="back-detail-row">
                        <span class="back-detail-label">CG 204/A No:</span>
                        <span class="back-detail-value"><asp:Label ID="lblCG204ANumber" runat="server" /></span>
                    </div>
                    <div class="back-detail-row">
                        <span class="back-detail-label">Other Info:</span>
                        <span class="back-detail-value"><asp:Label ID="lblOtherInfo" runat="server" /></span>
                    </div>

                    <div class="barcode-section">
                        <div class="barcode-box">
                            <div class="barcode-text">
                                <asp:Label ID="lblBarcode" runat="server" />
                            </div>
                        </div>
                        <div class="ref-text">Ref: <asp:Label ID="lblBarcodeRef" runat="server" /></div>
                    </div>

                    <div class="warning-text">
                        <i class="fas fa-exclamation-triangle"></i> Non-transferable. Return to nearest CG office.
                        <ul>
                            <li>• Hologram</li>
                            <li>• Micro-print</li>
                            <li>• UV feature</li>
                        </ul>
                    </div>

                    <div class="footer-text">
                        Issued by Director (P&A), SLCG
                        <br />
                        <asp:Label ID="lblPrintDate" runat="server" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function printFront() {
            document.getElementById('<%= hdnPrintMode.ClientID %>').value = 'front';
            document.body.className = 'print-front';
            window.print();
            setTimeout(function() {
                document.body.className = '';
            }, 1000);
        }

        function printBack() {
            document.getElementById('<%= hdnPrintMode.ClientID %>').value = 'back';
            document.body.className = 'print-back';
            window.print();
            setTimeout(function () {
                document.body.className = '';
            }, 1000);
        }

        function printBoth() {
            document.getElementById('<%= hdnPrintMode.ClientID %>').value = 'both';
            document.body.className = 'print-both';
            window.print();
            setTimeout(function () {
                document.body.className = '';
            }, 1000);
        }

        window.onbeforeprint = function () {
            var mode = document.getElementById('<%= hdnPrintMode.ClientID %>').value;
            if (mode === 'front') {
                document.getElementById('cardBack').style.display = 'none';
                document.getElementById('cardFront').style.display = 'block';
            } else if (mode === 'back') {
                document.getElementById('cardFront').style.display = 'none';
                document.getElementById('cardBack').style.display = 'block';
            } else {
                document.getElementById('cardFront').style.display = 'block';
                document.getElementById('cardBack').style.display = 'block';
            }
        };

        window.onafterprint = function () {
            document.getElementById('cardFront').style.display = 'block';
            document.getElementById('cardBack').style.display = 'block';
            document.body.className = '';
        };
    </script>
</asp:Content>