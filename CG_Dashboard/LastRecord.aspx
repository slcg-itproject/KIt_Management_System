<%@ Page Title="Gate Monitor" Language="C#" MasterPageFile="~/Site1.master" AutoEventWireup="true" CodeBehind="LastRecord.aspx.cs" Inherits="CG_Dashboard.LastRecord" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta http-equiv="refresh" content="30">
    <style>
        /* Animated Background */
        .dashboard-container {
            padding: 20px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            position: relative;
        }
        
        /* Decorative Circles */
        .dashboard-container::before {
            content: '';
            position: absolute;
            top: 10%;
            right: 5%;
            width: 300px;
            height: 300px;
            background: rgba(255,255,255,0.05);
            border-radius: 50%;
            pointer-events: none;
        }
        
        .dashboard-container::after {
            content: '';
            position: absolute;
            bottom: 10%;
            left: 5%;
            width: 200px;
            height: 200px;
            background: rgba(255,255,255,0.05);
            border-radius: 50%;
            pointer-events: none;
        }
        
        /* Top Bar */
        .top-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            background: rgba(255,255,255,0.15);
            backdrop-filter: blur(10px);
            padding: 12px 25px;
            border-radius: 50px;
            margin-bottom: 25px;
            box-shadow: 0 5px 20px rgba(0,0,0,0.1);
        }
        
        .live-status {
            display: flex;
            align-items: center;
            gap: 15px;
        }
        
        .live-indicator {
            display: inline-block;
            width: 10px;
            height: 10px;
            border-radius: 50%;
            background: #43e97b;
            margin-right: 8px;
            animation: blink 1s infinite;
        }
        
        @keyframes blink {
            0%, 100% { opacity: 1; }
            50% { opacity: 0.3; }
        }
        
        .live-text {
            color: white;
            font-size: 13px;
            font-weight: 500;
        }
        
        .auto-refresh-text {
            color: rgba(255,255,255,0.8);
            font-size: 12px;
        }
        
        .refresh-btn-top {
            background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
            color: #155724;
            border: none;
            border-radius: 50px;
            padding: 8px 20px;
            cursor: pointer;
            font-weight: 600;
            font-size: 13px;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            transition: all 0.3s ease;
            box-shadow: 0 3px 10px rgba(0,0,0,0.1);
        }
        
        .refresh-btn-top:hover {
            transform: scale(1.05);
            color: #155724;
            text-decoration: none;
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
        }
        
        /* Main Card */
        .card-main {
            background: rgba(255,255,255,0.98);
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
            overflow: hidden;
            margin-bottom: 25px;
            transition: transform 0.3s ease;
        }
        
        .card-main:hover {
            transform: translateY(-5px);
        }
        
        /* Gradient Header */
        .card-header-gradient {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 20px 25px;
            position: relative;
            overflow: hidden;
        }
        
        .card-header-gradient::before {
            content: '';
            position: absolute;
            top: -50%;
            left: -50%;
            width: 200%;
            height: 200%;
            background: radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%);
            animation: rotate 15s linear infinite;
        }
        
        @keyframes rotate {
            from { transform: rotate(0deg); }
            to { transform: rotate(360deg); }
        }
        
        .card-header-gradient h2 {
            margin: 0;
            color: white;
            font-size: 24px;
            font-weight: 700;
            position: relative;
            z-index: 1;
        }
        
        .card-header-gradient p {
            margin: 8px 0 0;
            color: rgba(255,255,255,0.9);
            font-size: 13px;
            position: relative;
            z-index: 1;
        }
        
        /* Status Badge */
        .status-badge {
            display: inline-block;
            padding: 12px 35px;
            border-radius: 50px;
            font-size: 20px;
            font-weight: bold;
            margin: 20px 0;
            animation: pulse 2s ease-in-out infinite;
            box-shadow: 0 5px 20px rgba(0,0,0,0.2);
        }
        
        @keyframes pulse {
            0%, 100% { transform: scale(1); }
            50% { transform: scale(1.05); }
        }
        
        .status-in {
            background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
            color: #155724;
        }
        
        .status-out {
            background: linear-gradient(135deg, #fa709a 0%, #fee140 100%);
            color: #721c24;
        }
        
        /* Content Area */
        .content-area {
            display: flex;
            flex-wrap: wrap;
            padding: 25px;
            gap: 30px;
        }
        
        /* Photo Section */
        .photo-area {
            flex: 0 0 220px;
            text-align: center;
        }
        
        .photo-box {
            width: 200px;
            height: 200px;
            margin: 0 auto;
            border-radius: 50%;
            overflow: hidden;
            border: 4px solid #667eea;
            box-shadow: 0 10px 30px rgba(0,0,0,0.15);
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            transition: transform 0.3s ease;
        }
        
        .photo-box:hover {
            transform: scale(1.05);
        }
        
        .user-photo {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }
        
        .default-photo {
            width: 100%;
            height: 100%;
            display: flex;
            align-items: center;
            justify-content: center;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            font-size: 70px;
        }
        
        /* Info Grid */
        .info-area {
            flex: 1;
        }
        
        .info-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 15px;
        }
        
        /* Info Cards */
        .info-card {
            background: linear-gradient(135deg, #ffffff 0%, #f8f9fa 100%);
            border-radius: 12px;
            padding: 15px;
            transition: all 0.3s ease;
            border-left: 4px solid #667eea;
            box-shadow: 0 3px 10px rgba(0,0,0,0.08);
        }
        
        .info-card:hover {
            transform: translateX(5px);
            box-shadow: 0 5px 20px rgba(0,0,0,0.15);
            background: white;
        }
        
        .info-icon {
            font-size: 20px;
            color: #667eea;
            margin-bottom: 8px;
        }
        
        .info-label {
            font-size: 10px;
            text-transform: uppercase;
            color: #6c757d;
            letter-spacing: 1px;
            font-weight: 600;
            margin-bottom: 5px;
        }
        
        .info-value {
            font-size: 16px;
            font-weight: 600;
            color: #2c3e50;
            word-break: break-word;
        }
        
        .info-value-large {
            font-size: 24px;
            font-weight: 700;
            color: #667eea;
        }
        
        /* Timestamp */
        .timestamp-area {
            background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
            padding: 15px;
            text-align: center;
            border-top: 1px solid #dee2e6;
        }
        
        .timestamp-label {
            font-size: 11px;
            color: #6c757d;
            margin-bottom: 5px;
        }
        
        .timestamp-value {
            font-size: 16px;
            font-weight: 600;
            color: #667eea;
        }
        
        /* Recent Activity Card */
        .card-recent {
            background: rgba(255,255,255,0.98);
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
            overflow: hidden;
        }
        
        .card-header-recent {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            padding: 15px 25px;
        }
        
        .card-header-recent h5 {
            margin: 0;
            color: white;
            font-weight: 600;
        }
        
        .card-header-recent p {
            margin: 5px 0 0;
            color: rgba(255,255,255,0.9);
            font-size: 12px;
        }
        
        /* Table */
        .table-wrapper {
            padding: 20px;
            overflow-x: auto;
        }
        
        .table-custom {
            width: 100%;
            font-size: 13px;
            background: #fff;
        }
        
        .table-custom thead th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
            padding: 12px;
            font-weight: 600;
        }
        
        .table-custom tbody td {
            padding: 10px 12px;
            border-bottom: 1px solid #e9ecef;
            vertical-align: middle;
        }
        
        .table-custom tbody tr:hover {
            background: #f8f9fa;
            transform: scale(1.01);
            transition: transform 0.2s;
        }
        
        /* Badges */
        .badge-in {
            background: linear-gradient(135deg, #43e97b 0%, #38f9d7 100%);
            color: #155724;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        
        .badge-out {
            background: linear-gradient(135deg, #fa709a 0%, #fee140 100%);
            color: #721c24;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        
        /* Empty Data */
        .empty-data {
            text-align: center;
            padding: 40px;
            color: #6c757d;
        }
        
        .empty-data i {
            font-size: 48px;
            margin-bottom: 15px;
            opacity: 0.5;
        }
        
        /* Responsive */
        @media (max-width: 992px) {
            .info-grid {
                grid-template-columns: 1fr;
            }
        }
        
        @media (max-width: 768px) {
            .dashboard-container {
                padding: 10px;
            }
            
            .top-bar {
                flex-direction: column;
                gap: 10px;
                border-radius: 20px;
                text-align: center;
            }
            
            .content-area {
                flex-direction: column;
                align-items: center;
                padding: 20px;
            }
            
            .photo-area {
                flex: 0 0 160px;
            }
            
            .photo-box {
                width: 150px;
                height: 150px;
            }
            
            .status-badge {
                font-size: 16px;
                padding: 8px 25px;
            }
            
            .info-value-large {
                font-size: 20px;
            }
            
            .card-header-gradient h2 {
                font-size: 20px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="dashboard-container">
        <!-- Top Bar with Refresh Button -->
        <div class="top-bar">
            <div class="live-status">
                <span class="live-indicator"></span>
                <span class="live-text">LIVE MONITORING ACTIVE</span>
                <span class="auto-refresh-text">| Auto-refresh every 30 seconds</span>
            </div>
            <a href="LastRecord.aspx" class="refresh-btn-top">
                <i class="fas fa-sync-alt"></i> Refresh Now
            </a>
        </div>
        
        <!-- Main Card -->
        <div class="card-main">
            <div class="card-header-gradient">
                <h2>
                    <i class="fas fa-gate"></i> Gate Monitor Dashboard
                </h2>
                <p>Real-time Tracking | Last Person Entry/Exit Record</p>
            </div>
            
            <!-- Status -->
            <div class="text-center">
                <div class="status-badge <%= GetStatusClass() %>">
                    <i class="<%= GetStatusIcon() %>"></i> <%= GetStatusText() %>
                </div>
            </div>
            
            <!-- Content -->
            <div class="content-area">
                <!-- Photo -->
                <div class="photo-area">
                    <div class="photo-box">
                        <asp:Image ID="imgUserPhoto" runat="server" CssClass="user-photo" />
                        <asp:Literal ID="litDefaultPhoto" runat="server" Visible="false">
                            <div class="default-photo">
                                <i class="fas fa-user-circle"></i>
                            </div>
                        </asp:Literal>
                    </div>
                </div>
                
                <!-- Info Grid -->
                <div class="info-area">
                    <div class="info-grid">
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-id-card"></i></div>
                            <div class="info-label">NIC NUMBER</div>
                            <div class="info-value"><asp:Label ID="lblNICNumber" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-user"></i></div>
                            <div class="info-label">FULL NAME</div>
                            <div class="info-value"><asp:Label ID="lblFullName" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-anchor"></i></div>
                            <div class="info-label">NAVY OFFICIAL NO</div>
                            <div class="info-value"><asp:Label ID="lblOFFNumber" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-star-of-life"></i></div>
                            <div class="info-label">RANK / RATE</div>
                            <div class="info-value"><asp:Label ID="lblRankRate" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-id-badge"></i></div>
                            <div class="info-label">SLCG ID TYPE</div>
                            <div class="info-value"><asp:Label ID="lblOFFNumberType" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-qrcode"></i></div>
                            <div class="info-label">SLCG NUMBER</div>
                            <div class="info-value"><asp:Label ID="lblSLCGNumber" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-map-marker-alt"></i></div>
                            <div class="info-label">STATION</div>
                            <div class="info-value"><asp:Label ID="lblStation" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-building"></i></div>
                            <div class="info-label">BASE</div>
                            <div class="info-value"><asp:Label ID="lblBase" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-question-circle"></i></div>
                            <div class="info-label">REASON</div>
                            <div class="info-value"><asp:Label ID="lblReason" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-calendar-alt"></i></div>
                            <div class="info-label">DATE</div>
                            <div class="info-value"><asp:Label ID="lblDate" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-clock"></i></div>
                            <div class="info-label">TIME</div>
                            <div class="info-value info-value-large"><asp:Label ID="lblTime" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-comment"></i></div>
                            <div class="info-label">REMARKS</div>
                            <div class="info-value"><asp:Label ID="lblRemarks" runat="server" Text="---"></asp:Label></div>
                        </div>
                        
                        <div class="info-card">
                            <div class="info-icon"><i class="fas fa-user-check"></i></div>
                            <div class="info-label">RECORDED BY</div>
                            <div class="info-value"><asp:Label ID="lblCreatedBy" runat="server" Text="---"></asp:Label></div>
                        </div>
                    </div>
                </div>
            </div>
            
            <!-- Timestamp -->
            <div class="timestamp-area">
                <div class="timestamp-label">
                    <i class="fas fa-sync-alt"></i> Last Update
                </div>
                <div class="timestamp-value">
                    <asp:Label ID="lblLastUpdate" runat="server" Text="---"></asp:Label>
                </div>
            </div>
        </div>
        
        <!-- Recent Activity Card -->
        <div class="card-recent">
            <div class="card-header-recent">
                <h5>
                    <i class="fas fa-history"></i> Recent Activity
                </h5>
                <p>Last 10 Records</p>
            </div>
            <div class="table-wrapper">
                <asp:GridView ID="gvRecentHistory" runat="server" CssClass="table-custom" 
                    AutoGenerateColumns="False" Width="100%" AllowPaging="False">
                    <EmptyDataTemplate>
                        <div class="empty-data">
                            <i class="fas fa-database"></i>
                            <p>No recent activity records found</p>
                        </div>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:BoundField DataField="IN_Out_Date" HeaderText="Date" />
                        <asp:BoundField DataField="IN_OUT_TIME" HeaderText="Time" />
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <span class='<%# Eval("IN_OUT").ToString() == "IN" ? "badge-in" : "badge-out" %>'>
                                    <i class='<%# Eval("IN_OUT").ToString() == "IN" ? "fas fa-sign-in-alt" : "fas fa-sign-out-alt" %>'></i>
                                    <%# Eval("IN_OUT") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Navy_Official_Number" HeaderText="Navy Official No" />
                        <asp:BoundField DataField="SLCG_Number" HeaderText="SLCG No" />
                        <asp:BoundField DataField="NAME_initial" HeaderText="Initial" />
                        <asp:BoundField DataField="SurName" HeaderText="Surname" />
                        <asp:BoundField DataField="Rank_Rate" HeaderText="Rank" />
                        <asp:BoundField DataField="STATION" HeaderText="Station" />
                        <asp:BoundField DataField="REASON" HeaderText="Reason" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
    
    <script>
        $(document).ready(function () {
            $('.info-card').addClass('animated');
            setTimeout(function () {
                $('.info-card').removeClass('animated');
            }, 1000);
        });
    </script>
</asp:Content>