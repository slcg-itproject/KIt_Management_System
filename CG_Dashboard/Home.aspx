<%@ Page Title="SLCG Internal Technology Platform" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="CG_Dashboard.Home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="stylesheet" href="css/home-dashboard.css" />
    <script src="js/home-dashboard.js" defer></script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
<div class="content-placeholder">
    <div class="home-breadcrumb">PLATFORM <span>/</span> OVERVIEW</div>
    <section class="dashboard-hero">
        <div class="hero-copy">
            <div class="hero-eyebrow">SRI LANKA COAST GUARD</div>
            <h1>Internal Technology Platform</h1>
            <p>A unified digital platform supporting Sri Lanka Coast Guard operations, administration and information management.</p>
            <div class="hero-user"><span class="hero-user-dot"></span><%= WelcomeName %></div>
        </div>
        <div class="hero-visual"><img src="imgs/banner.png" alt="Sri Lanka Coast Guard operations" /></div>
    </section>

    <div class="dashboard-section-heading"><div><span class="section-kicker">OPERATIONS OVERVIEW</span><h2>Daily operational reports</h2><p>Review the existing reports for a selected date.</p></div></div>
    <section class="calendar-panel" aria-label="Report date selection">
        <div class="calendar-intro"><span class="calendar-icon" aria-hidden="true"></span><div><strong>Select report date</strong><span>Choose a day to view its operational records.</span></div></div>
        <div class="calendar-container">
            <asp:Label ID="Label1" runat="server" Text="Date" Visible="False"></asp:Label>
            <asp:Calendar ID="Calendar1" runat="server" OnSelectionChanged="Calendar1_SelectionChanged" CssClass="calendar-custom"></asp:Calendar>
        </div>
    </section>

<div class="container-fluid">
    <div class="row">
        <!-- LEFT CONTENT -->
        <div class="col-md-6">
            <div class="left-bg">
            
                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Deployment</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView7" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="Groove" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView7_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Whale Watching Monitoring Duty</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView5" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView5_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Whale Watching - Kalpitiya</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView6" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView6_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Drone Operation Details</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView8" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView8_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>OP / NOP State of SLCG Craft</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView2" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView2_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Long Distance Vehicle Movements</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView12" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView12_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Weather Forecast for Sea Areas Around the Island</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView14" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView14_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

            </div>
        </div>

        <!-- RIGHT CONTENT -->
        <div class="col-md-6">
            <div class="right-bg">
            
                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Leisure Boats Yacht Movement</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView1" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView1_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Whale Watching - Mirissa</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView4" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView4_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Vessels on Distress / SAR</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView9" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView9_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Suspicious / Arrested Boat Incidents</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView10" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView10_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Fishing Vessels in Custody of Sri Lanka Coast Guard</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView11" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView11_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Ongoing Local Training Programme</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView13" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView13_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

                <div class="section-card">
                    <div class="section-header">
                        <img width="70px" src="imgs/logo-no-background.png"/>
                        <h4>Court Details</h4>
                    </div>
                    <asp:GridView class="table table-striped table-bordered gridview-custom" ID="GridView15" runat="server" EmptyDataText="No records for the selected date." BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" OnRowDataBound="GridView15_RowDataBound">
                        <FooterStyle BackColor="White" ForeColor="#000066" />
                        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                        <RowStyle ForeColor="#000066" />
                        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                        <SortedAscendingHeaderStyle BackColor="#007DBB" />
                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                        <SortedDescendingHeaderStyle BackColor="#00547E" />
                    </asp:GridView>
                </div>

            </div>
        </div>
    </div>
</div>

<footer class="home-footer"><span>SRI LANKA COAST GUARD <small>INTERNAL TECHNOLOGY PLATFORM</small></span><span>v<%= typeof(CG_Dashboard.Home).Assembly.GetName().Version.ToString() %></span></footer>
</div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>
