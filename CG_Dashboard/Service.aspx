<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Service.aspx.cs" Inherits="CG_Dashboard.Service" MaintainScrollPositionOnPostBack="true" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Modern CSS Variables */
        :root {
            --primary-color: #1a5f7a;
            --secondary-color: #57c5b6;
            --accent-color: #159895;
            --light-color: #f8f9fa;
            --dark-color: #343a40;
            --success-color: #28a745;
            --warning-color: #ffc107;
            --danger-color: #dc3545;
            --border-radius: 8px;
            --box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            --transition: all 0.3s ease;
        }
        
        /* Main Container */
        .search-container {
            background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
            min-height: calc(100vh - 150px);
            padding: 30px 20px;
        }
        
        /* Header Section */
        .dashboard-header {
            background: white;
            border-radius: var(--border-radius);
            padding: 25px;
            margin-bottom: 30px;
            box-shadow: var(--box-shadow);
            border-left: 5px solid var(--primary-color);
        }
        
        .dashboard-header h1 {
            color: var(--primary-color);
            font-size: 28px;
            font-weight: 700;
            margin-bottom: 10px;
            display: flex;
            align-items: center;
            gap: 15px;
        }
        
        .dashboard-header p {
            color: #666;
            font-size: 16px;
            margin-bottom: 0;
        }
        
        /* Main Content */
        .main-content {
            max-width: 1200px;
            margin: 0 auto;
        }
        
        /* Search Panel */
        .search-panel {
            background: white;
            border-radius: var(--border-radius);
            padding: 30px;
            box-shadow: var(--box-shadow);
            margin-bottom: 30px;
        }
        
        .panel-title {
            color: var(--primary-color);
            font-size: 20px;
            font-weight: 600;
            margin-bottom: 25px;
            padding-bottom: 15px;
            border-bottom: 2px solid var(--light-color);
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        /* Section Styling */
        .section-group {
            margin-bottom: 30px;
            padding: 20px;
            background: #f8f9fa;
            border-radius: var(--border-radius);
            border: 1px solid #e9ecef;
        }
        
        .section-title {
            color: var(--dark-color);
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 15px;
            display: block;
        }
        
        /* Radio Button Groups */
        .radio-group {
            display: flex;
            gap: 20px;
            margin-bottom: 15px;
            flex-wrap: wrap;
        }
        
        .radio-item {
            display: flex;
            align-items: center;
            gap: 8px;
            cursor: pointer;
            padding: 8px 15px;
            background: white;
            border: 2px solid #dee2e6;
            border-radius: var(--border-radius);
            transition: var(--transition);
        }
        
        .radio-item:hover {
            border-color: var(--secondary-color);
            background: #f0f9ff;
        }
        
        .radio-item input[type="radio"] {
            width: 18px;
            height: 18px;
            accent-color: var(--primary-color);
            cursor: pointer;
        }
        
        .radio-item label {
            margin: 0;
            cursor: pointer;
            color: var(--dark-color);
            font-weight: 500;
        }
        
        /* Status Radio Group */
        .status-group .radio-item {
            min-width: 160px;
        }
        
        .radio-item.active {
            border-color: var(--primary-color);
            background: linear-gradient(135deg, #1a5f7a15 0%, #15989515 100%);
        }
        
        /* Dropdown Styling */
        .dropdown-container {
            margin-top: 15px;
            animation: fadeIn 0.3s ease;
        }
        
        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(-10px); }
            to { opacity: 1; transform: translateY(0); }
        }
        
        .styled-dropdown {
            width: 100%;
            padding: 12px 15px;
            border: 2px solid #dee2e6;
            border-radius: var(--border-radius);
            background: white;
            color: var(--dark-color);
            font-size: 14px;
            transition: var(--transition);
            cursor: pointer;
            margin-bottom: 10px;
        }
        
        .styled-dropdown:focus {
            outline: none;
            border-color: var(--primary-color);
            box-shadow: 0 0 0 3px rgba(26, 95, 122, 0.1);
        }
        
        /* Textbox Styling */
        .search-textbox {
            width: 100%;
            padding: 12px 15px;
            border: 2px solid #dee2e6;
            border-radius: var(--border-radius);
            font-size: 14px;
            transition: var(--transition);
            background: white;
        }
        
        .search-textbox:focus {
            outline: none;
            border-color: var(--primary-color);
            box-shadow: 0 0 0 3px rgba(26, 95, 122, 0.1);
        }
        
        .search-textbox::placeholder {
            color: #6c757d;
        }
        
        /* Modern Gradient Button */
        .modern-gradient-btn {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
            padding: 12px 30px;
            border-radius: 50px;
            font-size: 16px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.2);
            display: inline-block;
            margin: 10px 0;
        }
        
        .modern-gradient-btn:hover {
            transform: translateY(-3px);
            box-shadow: 0 6px 20px rgba(0, 0, 0, 0.25);
            background: linear-gradient(135deg, #764ba2 0%, #667eea 100%);
        }
        
        /* Button Wrapper */
        .button-wrapper {
            text-align: center;
            margin: 20px 0;
            padding: 10px;
            clear: both;
        }
        
        /* Info Box */
        .info-box {
            background: #e7f3ff;
            border-left: 4px solid var(--primary-color);
            padding: 15px;
            border-radius: var(--border-radius);
            margin-top: 20px;
        }
        
        .info-box p {
            margin: 0;
            color: var(--primary-color);
            font-size: 14px;
        }
        
        /* Hidden controls */
        .hidden-control {
            display: none !important;
        }
        
        /* Dropdown Label */
        .dropdown-label {
            font-weight: 500;
            color: var(--dark-color);
            margin-bottom: 8px;
            display: block;
            font-size: 14px;
        }
        
        /* Prevent overflow issues */
        .specific-controls {
            overflow: hidden;
        }
        
        /* GridView Styling */
        .results-container {
            background: white;
            border-radius: var(--border-radius);
            padding: 30px;
            box-shadow: var(--box-shadow);
            margin-top: 30px;
            animation: fadeIn 0.5s ease;
        }
        
        .results-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
            padding-bottom: 15px;
            border-bottom: 2px solid var(--light-color);
        }
        
        .results-title {
            color: var(--primary-color);
            font-size: 20px;
            font-weight: 600;
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .results-count {
            background: var(--light-color);
            padding: 5px 15px;
            border-radius: 20px;
            font-size: 14px;
            color: var(--primary-color);
            font-weight: 600;
        }
        
        /* GridView Styling - IMPORTANT FIX */
        .results-gridview {
            width: 100%;
            border: none;
            border-radius: var(--border-radius);
            overflow: hidden;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            margin-top: 20px;
            border-collapse: collapse !important;
        }
        
        .results-gridview th {
            background: var(--primary-color) !important;
            color: white !important;
            padding: 15px !important;
            text-align: left !important;
            font-weight: 600 !important;
            border: none !important;
            border-bottom: 2px solid #dee2e6 !important;
        }
        
        .results-gridview td {
            padding: 12px 15px !important;
            border-bottom: 1px solid #dee2e6 !important;
            vertical-align: middle !important;
        }
        
        .results-gridview tr:hover {
            background: #f8f9fa !important;
        }
        
        .results-gridview tr:nth-child(even) {
            background: #f8f9fa !important;
        }
        
        /* Badge for Active Status */
        .status-badge {
            display: inline-block;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            text-transform: uppercase;
        }
        
        .status-on {
            background: #d4edda;
            color: #155724;
        }
        
        .status-off {
            background: #f8d7da;
            color: #721c24;
        }
        
        /* Loading Animation */
        .loading {
            display: inline-block;
            width: 20px;
            height: 20px;
            border: 3px solid #f3f3f3;
            border-top: 3px solid var(--primary-color);
            border-radius: 50%;
            animation: spin 1s linear infinite;
            margin-right: 10px;
        }
        
        @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }
        
        /* No Data Message */
        .no-data {
            text-align: center;
            padding: 40px;
            color: #6c757d;
            font-size: 16px;
        }
    </style>
    
    <script type="text/javascript">
        function updateActiveStatus(radioButton) {
            // Remove active class from all status radio items
            document.querySelectorAll('.status-group .radio-item').forEach(item => {
                item.classList.remove('active');
            });

            // Add active class to clicked radio item's parent
            radioButton.parentElement.classList.add('active');
        }

        function toggleSearchCriteria(criteria) {
            // Remove active class from all criteria radio items
            document.querySelectorAll('.criteria-group .radio-item').forEach(item => {
                item.classList.remove('active');
            });

            // Add active class to clicked radio item
            criteria.parentElement.classList.add('active');

            // Hide all specific controls first
            document.querySelectorAll('.specific-controls').forEach(control => {
                control.style.display = 'none';
            });

            // Show corresponding controls
            switch (criteria.id) {
                case '<%= RadioButton3.ClientID %>':
                    document.getElementById('officialNumberControls').style.display = 'block';
                    break;
                case '<%= RadioButton4.ClientID %>':
                    document.getElementById('branchControls').style.display = 'block';
                    break;
                case '<%= RadioButton5.ClientID %>':
                    document.getElementById('rankControls').style.display = 'block';
                    break;
                case '<%= RadioButton6.ClientID %>':
                    document.getElementById('baseControls').style.display = 'block';
                    break;
                case '<%= RadioButton7.ClientID %>':
                    document.getElementById('provinceControls').style.display = 'block';
                    break;
                case '<%= RadioButton8.ClientID %>':
                    document.getElementById('districtControls').style.display = 'block';
                    break;
            }
        }

        function showLoading(button) {
            button.innerHTML = '<span class="loading"></span>Searching...';
            button.disabled = true;
        }

        function validateSearch() {
            var hasCriteria = false;

            // Check if any search criteria is selected
            if (document.getElementById('<%= RadioButton3.ClientID %>').checked ||
                document.getElementById('<%= RadioButton4.ClientID %>').checked ||
                document.getElementById('<%= RadioButton5.ClientID %>').checked ||
                document.getElementById('<%= RadioButton6.ClientID %>').checked ||
                document.getElementById('<%= RadioButton7.ClientID %>').checked ||
                document.getElementById('<%= RadioButton8.ClientID %>').checked ||
                document.getElementById('<%= RadioButton9.ClientID %>').checked) {
                hasCriteria = true;
            }
            
            if (!hasCriteria) {
                alert('Please select a search criteria.');
                return false;
            }
            
            // Validate specific criteria
            if (document.getElementById('<%= RadioButton3.ClientID %>').checked) {
                var searchText = document.getElementById('<%= txtSearch.ClientID %>').value;
                if (!searchText || searchText.trim() === '') {
                    alert('Please enter search text for official number.');
                    return false;
                }
            }

            return true;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="search-container">
        <div class="dashboard-header">
            <h1>🔍 Personnel Service Record - Sri Lanka Coast Guard</h1>
            <p>Search and filter personnel records using various selection criteria</p>
        </div>
        
        <div class="main-content">
            <!-- Search Criteria Panel -->
            <div class="search-panel">
                <div class="panel-title">
                    📋 Search Criteria
                </div>
                
                <!-- Active Status Section -->
                <div class="section-group">
                    <span class="section-title">Active Status</span>
                    <div class="radio-group status-group">
                        <div class="radio-item <%= RadioButton1.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton1" runat="server" Text="ON STATION" 
                                AutoPostBack="True" OnCheckedChanged="RadioButton1_CheckedChanged"
                                onclick="updateActiveStatus(this)" GroupName="ActiveStatus" />
                        </div>
                        <div class="radio-item <%= RadioButton2.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton2" runat="server" Text="OUT OF STATION" 
                                AutoPostBack="True" OnCheckedChanged="RadioButton2_CheckedChanged"
                                onclick="updateActiveStatus(this)" GroupName="ActiveStatus" />
                        </div>
                    </div>
                    
                    <div class="dropdown-container">
                        <span class="dropdown-label">Personnel Type:</span>
                        <asp:Label ID="Label14" runat="server" Text="Label" Visible="False"></asp:Label>
                        <asp:Label ID="Label2" runat="server" Text="Label" Visible="False"></asp:Label>

                        <asp:DropDownList ID="DropDownList9" runat="server" AutoPostBack="True" 
                            CssClass="styled-dropdown" OnSelectedIndexChanged="DropDownList9_SelectedIndexChanged">
                            <asp:ListItem Value="">Select Personnel Type</asp:ListItem>
                            <asp:ListItem>OFFICER</asp:ListItem>
                            <asp:ListItem>SAILOR</asp:ListItem>
                        </asp:DropDownList>
                        
                        <div class="button-wrapper">
                            <asp:Button ID="Button1" runat="server" Text="Search" 
                                CssClass="modern-gradient-btn" OnClick="Button1_Click" />
                        </div>
                    </div>
                </div>
                
                <!-- Selection Criteria Section -->
                <div class="section-group">
                    <span class="section-title">Selection Criteria</span>
                    
                    <!-- Personnel Availability Filter -->
                    <div class="dropdown-container" style="margin-bottom: 12px; padding: 10px; background: rgba(10, 75, 110, 0.05); border-radius: 6px;">
                        <span class="dropdown-label" style="font-weight: 600; color: #0a4b6e;">Personnel Availability:</span>
                        <asp:DropDownList ID="ddlAvailabilityFilter" runat="server" CssClass="styled-dropdown" Width="200px">
                            <asp:ListItem Value="ALL" Selected="True">All</asp:ListItem>
                            <asp:ListItem Value="ON STATION">ON STATION</asp:ListItem>
                            <asp:ListItem Value="OUT OF STATION">OUT OF STATION</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <!-- By Official Number -->
                    <div class="radio-group criteria-group">
                        <div class="radio-item <%= RadioButton3.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton3" runat="server" Text="By Official Number" 
                                onclick="toggleSearchCriteria(this)" GroupName="SearchCriteria" />
                        </div>
                    </div>
                    
                    <div id="officialNumberControls" class="dropdown-container specific-controls" style="<%= RadioButton3.Checked ? "display:block;" : "display:none;" %>">
                        <span class="dropdown-label">ID Type:</span>
                        <asp:DropDownList ID="DropDownList2" runat="server" AutoPostBack="True" 
                            CssClass="styled-dropdown" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged">
                            <asp:ListItem Value="">Select ID Type</asp:ListItem>
                            <asp:ListItem>By NIC</asp:ListItem>
                            <asp:ListItem>By Navy ID</asp:ListItem>
                            <asp:ListItem>By SLCG ID</asp:ListItem>
                        </asp:DropDownList>
                        
                        <asp:DropDownList ID="DropDownList3" runat="server" AutoPostBack="True" 
                            CssClass="styled-dropdown" Style="display: none;">
                            <asp:ListItem Value="">Select Type</asp:ListItem>
                            <asp:ListItem Value="OCGN">OCGN</asp:ListItem>
                            <asp:ListItem Value="SCGN">SCGN</asp:ListItem>
                            <asp:ListItem Value="OCGNV">OCGNV</asp:ListItem>
                            <asp:ListItem Value="SCGNV">SCGNV</asp:ListItem>
                            <asp:ListItem Value="OCGNR">OCGNR</asp:ListItem>
                            <asp:ListItem Value="SCGNR">SCGNR</asp:ListItem>
                            <asp:ListItem Value="OCGNVR">OCGNVR</asp:ListItem>
                            <asp:ListItem Value="SCGNVR">SCGNVR</asp:ListItem>
                        </asp:DropDownList>
                        
                        <span class="dropdown-label">Search Number:</span>
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="search-textbox" 
                            Placeholder="Enter NIC / Navy ID / SLCG Number" />
                        
                        <div class="button-wrapper">
                            <asp:Button ID="Button2" runat="server" Text="Search" 
                                CssClass="modern-gradient-btn" OnClick="Button2_Click" />
                        </div>
                    </div>
                    
                    <!-- By Branch -->
                    <div class="radio-group criteria-group">
                        <div class="radio-item <%= RadioButton4.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton4" runat="server" Text="By Branch" 
                                onclick="toggleSearchCriteria(this)" GroupName="SearchCriteria" />
                        </div>
                    </div>
                    
                    <div id="branchControls" class="dropdown-container specific-controls" style="<%= RadioButton4.Checked ? "display:block;" : "display:none;" %>">
                        <span class="dropdown-label">Select Branch:</span>
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="styled-dropdown">
                            <asp:ListItem Value="">Select Branch</asp:ListItem>
                        </asp:DropDownList>
                        
                        <div class="button-wrapper">
                            <asp:Button ID="Button3" runat="server" Text="Search" 
                                CssClass="modern-gradient-btn" OnClick="Button3_Click" />
                        </div>
                    </div>
                    
                    <!-- By Rank -->
                    <div class="radio-group criteria-group">
                        <div class="radio-item <%= RadioButton5.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton5" runat="server" Text="By Rank" 
                                onclick="toggleSearchCriteria(this)" GroupName="SearchCriteria" />
                        </div>
                    </div>
                    
                    <div id="rankControls" class="dropdown-container specific-controls" style="<%= RadioButton5.Checked ? "display:block;" : "display:none;" %>">
                        <span class="dropdown-label">Select Rank/Rate:</span>
                        <asp:DropDownList ID="DropDownList4" runat="server" CssClass="styled-dropdown">
                            <asp:ListItem Value="">Select Rank/Rate</asp:ListItem>
                        </asp:DropDownList>
                        
                        <div class="button-wrapper">
                            <asp:Button ID="Button4" runat="server" Text="Search" 
                                CssClass="modern-gradient-btn" OnClick="Button4_Click" />
                        </div>
                    </div>
                    
                    <!-- By Base -->
                    <div class="radio-group criteria-group">
                        <div class="radio-item <%= RadioButton6.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton6" runat="server" Text="By Base" 
                                onclick="toggleSearchCriteria(this)" GroupName="SearchCriteria" />
                        </div>
                    </div>
                    
                    <div id="baseControls" class="dropdown-container specific-controls" style="<%= RadioButton6.Checked ? "display:block;" : "display:none;" %>">
                        <span class="dropdown-label">Select Base:</span>
                        <asp:DropDownList ID="DropDownList5" runat="server" AutoPostBack="True" 
                            CssClass="styled-dropdown" OnSelectedIndexChanged="DropDownList5_SelectedIndexChanged">
                            <asp:ListItem Value="">Select Base</asp:ListItem>
                        </asp:DropDownList>
                        
                        <span class="dropdown-label">Select Station:</span>
                        <asp:DropDownList ID="DropDownList6" runat="server" CssClass="styled-dropdown">
                            <asp:ListItem Value="">Select Station</asp:ListItem>
                        </asp:DropDownList>
                        
                        <div class="button-wrapper">
                            <asp:Button ID="Button5" runat="server" Text="Search" 
                                CssClass="modern-gradient-btn" OnClick="Button5_Click" />
                        </div>
                    </div>
                    
                    <!-- By Province -->
                    <div class="radio-group criteria-group">
                        <div class="radio-item <%= RadioButton7.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton7" runat="server" Text="By Province" 
                                onclick="toggleSearchCriteria(this)" GroupName="SearchCriteria" />
                        </div>
                    </div>
                    
                    <div id="provinceControls" class="dropdown-container specific-controls" style="<%= RadioButton7.Checked ? "display:block;" : "display:none;" %>">
                        <span class="dropdown-label">Select Province:</span>
                        <asp:DropDownList ID="DropDownList7" runat="server" AutoPostBack="True" 
                            CssClass="styled-dropdown" OnSelectedIndexChanged="DropDownList7_SelectedIndexChanged">
                            <asp:ListItem Value="">Select Province</asp:ListItem>
                        </asp:DropDownList>
                        
                        <asp:Label ID="Label13" runat="server" Text="Label" Visible="False"></asp:Label>
                        
                        <div class="button-wrapper">
                            <asp:Button ID="Button6" runat="server" Text="Search" 
                                CssClass="modern-gradient-btn" OnClick="Button6_Click" />
                        </div>
                    </div>
                    
                    <!-- By District -->
                    <div class="radio-group criteria-group">
                        <div class="radio-item <%= RadioButton8.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton8" runat="server" Text="By District" 
                                onclick="toggleSearchCriteria(this)" GroupName="SearchCriteria" />
                        </div>
                    </div>
                    
                    <div id="districtControls" class="dropdown-container specific-controls" style="<%= RadioButton8.Checked ? "display:block;" : "display:none;" %>">
                        <span class="dropdown-label">Select Province:</span>
                        <asp:DropDownList ID="DropDownList8" runat="server" AutoPostBack="True" 
                            CssClass="styled-dropdown" OnSelectedIndexChanged="DropDownList8_SelectedIndexChanged">
                            <asp:ListItem Value="">Select Province</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Label ID="Label1" runat="server" Text="Label" Visible="False"></asp:Label>
                        
                        <span class="dropdown-label">Select District:</span>
                        <asp:DropDownList ID="DropDownList10" runat="server" CssClass="styled-dropdown">
                            <asp:ListItem Value="">Select District</asp:ListItem>
                        </asp:DropDownList>
                        
                        <div class="button-wrapper">
                            <asp:Button ID="Button7" runat="server" Text="Search" 
                                CssClass="modern-gradient-btn" OnClick="Button7_Click" />
                        </div>
                    </div>
                    
                    <!-- All Records -->
                    <div class="radio-group criteria-group">
                        <div class="radio-item <%= RadioButton9.Checked ? "active" : "" %>">
                            <asp:RadioButton ID="RadioButton9" runat="server" Text="Show All Records" 
                                onclick="toggleSearchCriteria(this)" GroupName="SearchCriteria" />
                        </div>
                        
                        <div class="button-wrapper">
                            <asp:Button ID="Button8" runat="server" Text="Search All Records" 
                                CssClass="modern-gradient-btn" OnClick="Button8_Click" />
                        </div>
                    </div>
                    
                    <div class="info-box">
                        <p>📌 Select a search criteria above to filter personnel records. Only one criteria can be active at a time.</p>
                    </div>
                </div>
            </div>
            
            <!-- Results Container (shown after search) -->
            <div id="resultsContainer" runat="server" class="results-container" style="display: none;">
                <div class="results-header">
                    <div class="results-title">
                        📊 Search Results
                        <span class="status-badge <%= RadioButton1.Checked ? "status-on" : "status-off" %>">
                            <%= RadioButton1.Checked ? "ON STATION" : "OUT OF STATION" %>
                        </span>
                    </div>
                    <div class="results-count">
                        <asp:Label ID="lblResultCount" runat="server" Text="0 records"></asp:Label>
                    </div>
                </div>
                
                <!-- GridView with proper styling -->
                <asp:GridView ID="GridView1" runat="server" 
                    CssClass="results-gridview"
                    AutoGenerateColumns="True"
                    Width="100%"
                    EmptyDataText="No records found" Font-Size="Small">
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
