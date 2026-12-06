<%@ Page Title="User Activity Log" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="User_Activity_Log.aspx.cs" Inherits="CG_Dashboard.User_Activity_Log" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .activity-card {
            background: #ffffff;
            border: 1px solid #dce5ee;
            border-radius: 16px;
            box-shadow: 0 10px 30px rgba(15, 41, 61, 0.06);
            overflow: hidden;
        }
        .activity-header {
            background: linear-gradient(135deg, #0f5478 0%, #1b7fa8 100%);
            color: #ffffff;
            padding: 18px 24px;
        }
        .activity-badge {
            display: inline-block;
            padding: 4px 10px;
            border-radius: 999px;
            font-size: 12px;
            font-weight: 600;
        }
        .badge-act-login { background: #e6f4ea; color: #1e7e34; }
        .badge-act-logout { background: #eef2f6; color: #3b4a5a; }
        .badge-act-approve { background: #d4edda; color: #155724; }
        .badge-act-warn { background: #fff3cd; color: #856404; }
        .badge-act-danger { background: #f8d7da; color: #721c24; }
        .badge-act-info { background: #d1ecf1; color: #0c5460; }
    </style>
    <script type="text/javascript">
        function filterActivityLogLive(query) {
            var q = (query || '').trim().toLowerCase();
            var grid = document.getElementById('<%= gvActivityLog.ClientID %>');
            if (!grid) return;
            var rows = grid.querySelectorAll('tbody tr');
            rows.forEach(function (row) {
                if (row.querySelector('th')) return;
                var txt = (row.textContent || row.innerText || '').toLowerCase();
                row.style.display = (!q || txt.indexOf(q) !== -1) ? '' : 'none';
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="container-fluid py-4">
        <div class="activity-card">
            <div class="activity-header d-flex flex-wrap justify-content-between align-items-center" style="gap:12px;">
                <div class="d-flex align-items-center">
                    <div class="d-inline-flex align-items-center justify-content-center rounded-circle mr-3" style="width:42px;height:42px;background:rgba(255,255,255,0.18);">
                        <i class="fas fa-history"></i>
                    </div>
                    <div>
                        <h3 class="mb-0 font-weight-bold text-white">User Activity Log</h3>
                        <small style="color:rgba(255,255,255,0.88);">System-wide log of user logins, approvals, role assignments, status updates &amp; access events</small>
                    </div>
                </div>
                <div class="d-flex align-items-center" style="gap:10px;">
                    <asp:Label ID="lblTotalLogs" runat="server" CssClass="badge badge-light bg-light text-dark px-3 py-2 rounded-pill font-weight-bold">0 Records</asp:Label>
                    <a href="Home.aspx" class="btn btn-light btn-sm font-weight-bold btn-back-dashboard">
                        <i class="fas fa-arrow-left mr-1"></i> Back to Dashboard
                    </a>
                </div>
            </div>

            <div class="p-4">
                <div class="p-3 rounded border bg-light mb-4">
                    <div class="row align-items-end">
                        <div class="col-md-4 mb-2 mb-md-0">
                            <label class="small font-weight-bold text-muted text-uppercase d-block">Quick Search</label>
                            <asp:TextBox ID="txtLogSearch" runat="server" CssClass="form-control w-100" placeholder="Search user, NIC, action, or details..." oninput="filterActivityLogLive(this.value);" />
                        </div>
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold text-muted text-uppercase d-block">Action Type</label>
                            <asp:DropDownList ID="ddlActionType" runat="server" CssClass="form-control w-100" />
                        </div>
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold text-muted text-uppercase d-block">From Date</label>
                            <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control w-100" />
                        </div>
                        <div class="col-md-2 mb-2 mb-md-0">
                            <label class="small font-weight-bold text-muted text-uppercase d-block">To Date</label>
                            <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control w-100" />
                        </div>
                        <div class="col-md-2 d-flex" style="gap:8px;">
                            <asp:Button ID="btnFilterLog" runat="server" Text="Filter" CssClass="btn btn-primary w-100 font-weight-bold" OnClick="btnFilterLog_Click" CausesValidation="false" />
                            <asp:Button ID="btnResetLog" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="btnResetLog_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>

                <asp:Panel ID="pnlNoLogs" runat="server" Visible="false" CssClass="alert alert-light border text-center py-4 mb-0">
                    No activity log records found for the selected filter.
                </asp:Panel>

                <div class="table-responsive">
                    <asp:GridView ID="gvActivityLog" runat="server"
                        CssClass="table table-hover table-bordered table-sm mb-0"
                        AutoGenerateColumns="False" GridLines="None" Width="100%"
                        UseAccessibleHeader="true" OnRowDataBound="gvActivityLog_RowDataBound">
                        <HeaderStyle BackColor="#0f5478" ForeColor="#ffffff" Font-Bold="true" />
                        <AlternatingRowStyle BackColor="#F8FAFC" />
                        <Columns>
                            <asp:BoundField DataField="PerformedDate" HeaderText="Date &amp; Time" DataFormatString="{0:yyyy-MM-dd HH:mm:ss}" ItemStyle-Width="165px" />
                            <asp:BoundField DataField="PerformedBy" HeaderText="Performed By" ItemStyle-Width="140px" />
                            <asp:BoundField DataField="ActionType" HeaderText="Action Type" ItemStyle-Width="185px" />
                            <asp:BoundField DataField="TargetLoginID" HeaderText="Target User / NIC" ItemStyle-Width="150px" />
                            <asp:BoundField DataField="PermissionDetails" HeaderText="Activity Details" />
                            <asp:BoundField DataField="PageUrl" HeaderText="Page / Module" ItemStyle-Width="200px" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
