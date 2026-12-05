<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="SLCGService.aspx.cs" Inherits="CG_Dashboard.SLCGService" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .main-container {
            padding: 20px;
            max-width: 1400px;
            margin: 0 auto;
        }
        
        .search-container {
            background-color: #fff;
            padding: 20px;
            border-radius: 8px;
            border: 1px solid #007bff;
            box-shadow: 0 2px 8px rgba(0,123,255,0.2);
            margin-bottom: 30px;
        }
        
        .update-search-container {
            background-color: #fff;
            padding: 20px;
            border-radius: 8px;
            border: 1px solid #ffc107;
            box-shadow: 0 2px 8px rgba(255,193,7,0.2);
            margin-bottom: 30px;
        }
        
        .search-header {
            background-color: #007bff;
            color: white;
            padding: 15px;
            margin: -20px -20px 20px -20px;
            border-radius: 8px 8px 0 0;
            text-align: center;
            font-size: 1.2em;
            font-weight: bold;
        }
        
        .update-search-header {
            background-color: #ffc107;
            color: #212529;
            padding: 15px;
            margin: -20px -20px 20px -20px;
            border-radius: 8px 8px 0 0;
            text-align: center;
            font-size: 1.2em;
            font-weight: bold;
        }
        
        .form-section {
            background-color: #f8f9fa;
            padding: 20px;
            border-radius: 8px;
            border: 1px solid #dee2e6;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            margin-bottom: 30px;
        }
        
        .gridview-section {
            background-color: #fff;
            padding: 20px;
            border-radius: 8px;
            border: 1px solid #28a745;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            margin-top: 20px;
        }
        
        .gridview-header {
            background-color: #28a745;
            color: white;
            padding: 15px;
            margin: -20px -20px 20px -20px;
            border-radius: 8px 8px 0 0;
            text-align: center;
            font-size: 1.2em;
            font-weight: bold;
        }
        
        .search-controls {
            display: flex;
            flex-wrap: wrap;
            gap: 15px;
            align-items: center;
            justify-content: center;
            padding: 15px 0;
        }
        
        .update-search-controls {
            display: flex;
            flex-wrap: wrap;
            gap: 15px;
            align-items: center;
            justify-content: center;
            padding: 15px 0;
        }
        
        .search-input-group {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            align-items: center;
        }
        
        .update-search-input-group {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            align-items: center;
        }
        
        .form-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
            gap: 20px;
            margin-top: 20px;
        }
        
        .form-column {
            display: flex;
            flex-direction: column;
            gap: 15px;
        }
        
        .form-row {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .form-row-inline {
            display: flex;
            align-items: center;
            gap: 10px;
            grid-column: 1 / -1;
        }
        
        .form-label {
            width: 150px;
            font-weight: bold;
            color: #495057;
            text-align: right;
            flex-shrink: 0;
        }
        
        .form-label-inline {
            width: 75px;
            font-weight: bold;
            color: #495057;
            text-align: right;
            flex-shrink: 0;
        }
        
        .form-control {
            padding: 8px 12px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            width: 100%;
            max-width: 250px;
        }
        
        .form-control-inline {
            max-width: 200px;
        }
        
        .inline-controls-container {
            display: flex;
            align-items: center;
            gap: 15px;
            flex-wrap: wrap;
        }
        
        .wide-control {
            max-width: 400px;
        }
        
        .section-title {
            color: #007bff;
            border-bottom: 2px solid #007bff;
            padding-bottom: 10px;
            margin-bottom: 20px;
            font-size: 1.3em;
        }
        
        .btn {
            padding: 10px 20px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-weight: bold;
            min-width: 100px;
            transition: background-color 0.3s;
        }
        
        .btn-primary {
            background-color: #007bff;
            color: white;
        }
        
        .btn-primary:hover {
            background-color: #0056b3;
        }
        
        .btn-secondary {
            background-color: #6c757d;
            color: white;
        }
        
        .btn-secondary:hover {
            background-color: #545b62;
        }
        
        .btn-success {
            background-color: #28a745;
            color: white;
        }
        
        .btn-success:hover {
            background-color: #1e7e34;
        }
        
        .btn-warning {
            background-color: #ffc107;
            color: #212529;
        }
        
        .btn-warning:hover {
            background-color: #e0a800;
        }
        
        .btn-info {
            background-color: #17a2b8;
            color: white;
        }
        
        .btn-danger {
            background-color: #dc3545;
            color: white;
        }
        
        .btn-danger:hover {
            background-color: #c82333;
        }
        
        .search-btn {
            min-width: 150px;
            height: 40px;
        }
        
        .update-search-btn {
            min-width: 120px;
            height: 40px;
        }
        
        .form-actions {
            grid-column: 1 / -1;
            display: flex;
            justify-content: center;
            gap: 20px;
            margin-top: 20px;
            padding-top: 20px;
            border-top: 1px solid #dee2e6;
        }
        
        /* GridView Styles */
        .gridview-container {
            overflow-x: auto;
            margin-top: 20px;
        }
        
        .gridview {
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }
        
        .gridview th {
            background-color: #28a745;
            color: white;
            padding: 12px;
            text-align: left;
            border: 1px solid #dee2e6;
            font-weight: bold;
        }
        
        .gridview td {
            padding: 10px;
            border: 1px solid #dee2e6;
            vertical-align: top;
        }
        
        .gridview tr:nth-child(even) {
            background-color: #f8f9fa;
        }
        
        .gridview tr:hover {
            background-color: #e9ecef;
        }
        
        .no-data {
            text-align: center;
            padding: 30px;
            color: #6c757d;
            font-style: italic;
        }
        
        .gridview-pager {
            margin-top: 15px;
            text-align: center;
        }
        
        .gridview-pager a, .gridview-pager span {
            padding: 5px 10px;
            margin: 0 2px;
            border: 1px solid #dee2e6;
            border-radius: 4px;
            text-decoration: none;
        }
        
        .gridview-pager a {
            color: #007bff;
            background-color: white;
        }
        
        .gridview-pager span {
            color: #6c757d;
            background-color: #f8f9fa;
        }
        
        .gridview-pager a:hover {
            background-color: #e9ecef;
        }
        
        .record-count {
            color: #495057;
            font-weight: bold;
            margin-bottom: 10px;
            padding: 8px;
            background-color: #e9ecef;
            border-radius: 4px;
        }
        
        .message {
            padding: 10px;
            margin: 10px 0;
            border-radius: 4px;
            font-weight: bold;
        }
        
        .success-message {
            background-color: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }
        
        .error-message {
            background-color: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
        
        .warning-message {
            background-color: #fff3cd;
            color: #856404;
            border: 1px solid #ffeaa7;
        }
        
        .current-entry {
            background-color: #d1ecf1;
            color: #0c5460;
            padding: 8px 12px;
            border-radius: 4px;
            font-weight: bold;
            margin-bottom: 10px;
            display: inline-block;
        }
        
        @media (max-width: 768px) {
            .form-grid {
                grid-template-columns: 1fr;
            }
            
            .search-controls, .update-search-controls {
                flex-direction: column;
                align-items: stretch;
            }
            
            .search-input-group, .update-search-input-group {
                flex-direction: column;
                align-items: stretch;
            }
            
            .form-row {
                flex-direction: column;
                align-items: flex-start;
            }
            
            .form-row-inline {
                flex-direction: column;
                align-items: flex-start;
            }
            
            .form-label {
                text-align: left;
                width: 100%;
                margin-bottom: 5px;
            }
            
            .form-label-inline {
                text-align: left;
                width: 100%;
                margin-bottom: 5px;
            }
            
            .form-control {
                max-width: 100%;
            }
            
            .form-control-inline {
                max-width: 100%;
            }
            
            .inline-controls-container {
                flex-direction: column;
                align-items: flex-start;
                width: 100%;
            }
            
            .gridview-container {
                font-size: 12px;
            }
            
            .gridview th, .gridview td {
                padding: 8px 4px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="main-container">
        <!-- Main Search Section at the Top -->
        <div class="search-container">
            <div class="search-header">
                Search SLCG Records
            </div>
            
            <asp:Panel ID="Panel2" runat="server">
                <div class="search-controls">
                    <div class="search-input-group">
                        <asp:DropDownList ID="ddlSearchBy" runat="server" AutoPostBack="True" 
                            CssClass="form-control" Width="180px" 
                            OnSelectedIndexChanged="ddlSearchBy_SelectedIndexChanged">
                            <asp:ListItem>By NIC</asp:ListItem>
                            <asp:ListItem>By Navy ID</asp:ListItem>
                            <asp:ListItem>By SLCG ID</asp:ListItem>
                        </asp:DropDownList>
                        
                        <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="True" 
                            CssClass="form-control" Width="180px" Visible="False">
                            <asp:ListItem>OCGN</asp:ListItem>
                            <asp:ListItem>SCGN</asp:ListItem>
                            <asp:ListItem>OCGNV</asp:ListItem>
                            <asp:ListItem>SCGNV</asp:ListItem>
                            <asp:ListItem>OCGNR</asp:ListItem>
                            <asp:ListItem>SCGNR</asp:ListItem>
                            <asp:ListItem>OCGNVR</asp:ListItem>
                            <asp:ListItem>SCGNVR</asp:ListItem>
                        </asp:DropDownList>
                        
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" 
                            Placeholder="Enter search term..." Width="300px" />
                    </div>
                    
                    <asp:Button ID="btnSearch" runat="server" Text="Search" 
                        CssClass="btn btn-primary search-btn" OnClick="btnSearch_Click" />
                </div>
            </asp:Panel>
        </div>
        
        <!-- Update Search Section -->
        <div class="update-search-container">
            <div class="update-search-header">
                Update Service Record
            </div>
            
            <asp:Panel ID="Panel3" runat="server">
                <div class="update-search-controls">
                    <div class="update-search-input-group">
                        <asp:Label ID="Label16" runat="server" Text="Entry Number:" 
                            CssClass="form-label-inline" Style="width: 100px;"></asp:Label>
                        <asp:TextBox ID="txtEntryNumber" runat="server" CssClass="form-control" 
                            Placeholder="Enter Entry Number" Width="200px" TextMode="Number"></asp:TextBox>
                        
                        <asp:Button ID="btnLoadForUpdate" runat="server" Text="Load Record" 
                            CssClass="btn btn-warning update-search-btn" OnClick="btnLoadForUpdate_Click" />
                        <asp:Button ID="btnDeleteByEntryNo" runat="server" Text="Delete Record" 
                            CssClass="btn btn-danger update-search-btn" OnClick="btnDeleteByEntryNo_Click" 
                            OnClientClick="return confirm('Are you sure you want to delete this service record?');" />
                    </div>
                </div>
                
                <asp:Panel ID="pnlCurrentEntry" runat="server" Visible="false">
                    <div class="current-entry">
                        Currently Editing: Entry #<asp:Label ID="lblCurrentEntry" runat="server" Text=""></asp:Label>
                    </div>
                </asp:Panel>
            </asp:Panel>
        </div>
        
        <!-- Service Record Section Below -->
        <div class="form-section">
            <h2 class="section-title">SLCG Service Record</h2>
            
            <!-- Message Display -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="message">
                <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
            </asp:Panel>
            
            <asp:Panel ID="Panel1" runat="server">
                <div class="form-grid">
                    <!-- Left Column -->
                    <div class="form-column">
                        <div class="form-row">
                            <asp:Label ID="Label1" runat="server" Text="Initial" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label2" runat="server" Text="Name" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control wide-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label3" runat="server" Text="Rank/Rate" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label4" runat="server" Text="Navy ID" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label5" runat="server" Text="ID Type" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label6" runat="server" Text="SLCG ID" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label15" runat="server" Text="SR Number" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="txtSRNumber" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    
                    <!-- Right Column -->
                    <div class="form-column">
                        <!-- Base and Station on same line -->
                        <div class="form-row-inline">
                            <div class="inline-controls-container">
                                <div style="display: flex; align-items: center; gap: 10px;">
                                    <asp:Label ID="Label7" runat="server" Text="Base" CssClass="form-label-inline"></asp:Label>
                                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control form-control-inline" 
                                        AutoPostBack="true" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                
                                <div style="display: flex; align-items: center; gap: 10px;">
                                    <asp:Label ID="Label8" runat="server" Text="Station" CssClass="form-label-inline"></asp:Label>
                                    <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control form-control-inline">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label9" runat="server" Text="From/In(Date)" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox7" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label10" runat="server" Text="DTG" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label12" runat="server" Text="Ref Date" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox10" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label11" runat="server" Text="To Date(Out Date)" CssClass="form-label"></asp:Label>
                            <asp:CheckBox ID="CheckBox1" runat="server" Text="Completed" 
                                AutoPostBack="true" OnCheckedChanged="CheckBox1_CheckedChanged" />
                            <asp:TextBox ID="TextBox9" runat="server" TextMode="Date" CssClass="form-control" 
                                Enabled="false"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label13" runat="server" Text="Appointment/Draft" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox11" runat="server" TextMode="MultiLine" 
                                Rows="3" CssClass="form-control wide-control"></asp:TextBox>
                        </div>
                        
                        <div class="form-row">
                            <asp:Label ID="Label14" runat="server" Text="Remarks" CssClass="form-label"></asp:Label>
                            <asp:TextBox ID="TextBox12" runat="server" TextMode="MultiLine" 
                                Rows="3" CssClass="form-control wide-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
                
                <!-- Action Buttons -->
                <div class="form-actions">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" 
                        OnClick="btnSave_Click" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary" 
                        OnClick="btnUpdate_Click" Visible="false" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" 
                        OnClick="btnClear_Click" />
                    <asp:Button ID="btnCancelUpdate" runat="server" Text="Cancel Update" 
                        CssClass="btn btn-danger" OnClick="btnCancelUpdate_Click" Visible="false" />
                </div>
            </asp:Panel>
        </div>
        
        <!-- GridView Section at the Bottom -->
        <div class="gridview-section">
            <div class="gridview-header">
                Service Records List (Sorted by From Date - Oldest to Newest)
            </div>
            
            <div class="record-count">
                <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label>
            </div>
            
            <div class="gridview-container">
                <asp:GridView ID="GridView1" runat="server" 
                    AutoGenerateColumns="False"
                    CssClass="gridview"
                    GridLines="None"
                    AllowPaging="True"
                    PageSize="10"
                    OnPageIndexChanging="GridView1_PageIndexChanging"
                    OnRowCommand="GridView1_RowCommand"
                    EmptyDataText="No service records found."
                    DataKeyNames="SR_Entery_Numberint">
                    <Columns>
                        <asp:BoundField DataField="SR_Entery_Numberint" HeaderText="Entry No" 
                            ItemStyle-Width="80px" SortExpression="SR_Entery_Numberint" />
                        <asp:BoundField DataField="SR_Number" HeaderText="SR Number" 
                            ItemStyle-Width="100px" SortExpression="SR_Number" />
                        <asp:BoundField DataField="RANK_RATE" HeaderText="Rank/Rate" 
                            ItemStyle-Width="120px" SortExpression="RANK_RATE" />
                        <asp:BoundField DataField="From_IN_Date" HeaderText="From Date" 
                            ItemStyle-Width="100px" SortExpression="From_IN_Date" />
                        <asp:BoundField DataField="ToDate" HeaderText="To Date" 
                            ItemStyle-Width="100px" SortExpression="ToDate" />
                        <asp:BoundField DataField="DTG" HeaderText="DTG" 
                            ItemStyle-Width="120px" SortExpression="DTG" />
                        <asp:BoundField DataField="REF_Date" HeaderText="Ref Date" 
                            ItemStyle-Width="100px" SortExpression="REF_Date" />
                        <asp:BoundField DataField="BASE" HeaderText="Base" 
                            ItemStyle-Width="120px" SortExpression="BASE" />
                        <asp:BoundField DataField="Station" HeaderText="Station" 
                            ItemStyle-Width="120px" SortExpression="Station" />
                        <asp:BoundField DataField="Appoinment" HeaderText="Appointment" 
                            ItemStyle-Width="200px" SortExpression="Appoinment" />
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" 
                            ItemStyle-Width="250px" SortExpression="Remarks" />
                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnDeleteRecord" runat="server" Text="Delete" 
                                    CssClass="btn btn-sm btn-danger"
                                    CommandName="DeleteRecord" 
                                    CommandArgument='<%# Eval("SR_Entery_Numberint") %>'
                                    OnClientClick='<%# "return confirm(\"Are you sure you want to delete service record Entry #" + Eval("SR_Entery_Numberint") + "?\");" %>'>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    
                    <PagerStyle CssClass="gridview-pager" />
                    <EmptyDataRowStyle CssClass="no-data" />
                    <HeaderStyle CssClass="gridview-header" />
                    <RowStyle CssClass="gridview-row" />
                    <AlternatingRowStyle CssClass="gridview-altrow" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>