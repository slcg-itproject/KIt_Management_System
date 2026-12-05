<%@ Page Title="Course Management" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CourseManagement.aspx.cs" Inherits="CG_Dashboard.CourseManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Modern Gradient Background */
        .page-wrapper {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }
        
        /* Glassmorphism Card Effect */
        .form-card {
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(10px);
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.2), 0 0 0 1px rgba(255,255,255,0.1);
            padding: 30px;
            margin-bottom: 30px;
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }
        
        .form-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 25px 70px rgba(0,0,0,0.25);
        }
        
        /* Table Card */
        .table-wrapper {
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(10px);
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.2);
            padding: 25px;
            overflow-x: auto;
            transition: all 0.3s ease;
        }
        
        /* Modern Form Controls */
        .form-control, .form-select {
            border: 2px solid #e0e0e0;
            border-radius: 12px;
            padding: 10px 15px;
            transition: all 0.3s ease;
            font-size: 14px;
        }
        
        .form-control:focus, .form-select:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 0.2rem rgba(102, 126, 234, 0.25);
            outline: none;
        }
        
        .form-label {
            font-weight: 600;
            color: #4a5568;
            margin-bottom: 8px;
            font-size: 14px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        /* Page Title Styling */
        .page-title {
            text-align: center;
            margin-bottom: 30px;
            padding: 20px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 20px;
            color: white;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
        }
        
        .page-title h2 {
            font-size: 2rem;
            font-weight: 700;
            margin: 0;
            text-shadow: 2px 2px 4px rgba(0,0,0,0.2);
        }
        
        .page-title p {
            margin: 10px 0 0 0;
            opacity: 0.95;
        }
        
        /* Modern Buttons */
        .btn-custom {
            border-radius: 12px;
            padding: 10px 25px;
            font-weight: 600;
            transition: all 0.3s ease;
            border: none;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            font-size: 14px;
        }
        
        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        }
        
        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }
        
        .btn-warning {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
        }
        
        .btn-warning:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(245, 87, 108, 0.4);
            color: white;
        }
        
        .btn-secondary {
            background: linear-gradient(135deg, #868f96 0%, #596164 100%);
            color: white;
        }
        
        .btn-secondary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(89, 97, 100, 0.4);
            color: white;
        }
        
        /* Table Styling */
        .table {
            border-radius: 12px;
            overflow: hidden;
        }
        
        .table thead th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            font-weight: 600;
            text-transform: uppercase;
            font-size: 13px;
            letter-spacing: 0.5px;
            border: none;
            padding: 15px;
        }
        
        .table tbody tr {
            transition: all 0.3s ease;
        }
        
        .table tbody tr:hover {
            background-color: #f8f9ff;
            transform: scale(1.01);
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }
        
        .table tbody td {
            padding: 12px;
            vertical-align: middle;
            font-size: 14px;
        }
        
        /* Action Buttons in Table */
        .btn-sm {
            border-radius: 8px;
            padding: 5px 12px;
            margin: 0 3px;
            transition: all 0.3s ease;
        }
        
        .btn-outline-primary {
            border: 2px solid #667eea;
            color: #667eea;
        }
        
        .btn-outline-primary:hover {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-color: transparent;
            transform: translateY(-2px);
        }
        
        .btn-outline-danger {
            border: 2px solid #f5576c;
            color: #f5576c;
        }
        
        .btn-outline-danger:hover {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            border-color: transparent;
            transform: translateY(-2px);
        }
        
        /* Alert Messages */
        .status-message {
            padding: 12px 20px;
            border-radius: 12px;
            font-weight: 500;
            margin-bottom: 20px;
            animation: slideDown 0.5s ease;
        }
        
        @keyframes slideDown {
            from {
                opacity: 0;
                transform: translateY(-20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }
        
        /* Validation Errors */
        .validation-error {
            color: #f5576c;
            font-size: 11px;
            margin-top: 5px;
            font-weight: 500;
        }
        
        /* Required Field Indicator */
        .required:after {
            content: "*";
            color: #f5576c;
            margin-left: 4px;
            font-weight: bold;
        }
        
        /* Icon Spacing */
        .fas, .far {
            margin-right: 8px;
        }
        
        /* Empty Data Message */
        .empty-data {
            text-align: center;
            padding: 40px;
            color: #999;
            font-size: 16px;
        }
        
        /* Responsive Design */
        @media (max-width: 768px) {
            .form-card, .table-wrapper {
                padding: 15px;
            }
            
            .page-title h2 {
                font-size: 1.5rem;
            }
            
            .btn-custom {
                padding: 8px 15px;
                font-size: 12px;
                width: 100%;
                margin-bottom: 10px;
            }
            
            .col-md-12.mt-3 {
                display: flex;
                flex-direction: column;
            }
        }
        
        /* Loading Animation */
        .loading {
            display: inline-block;
            width: 20px;
            height: 20px;
            border: 3px solid rgba(255,255,255,.3);
            border-radius: 50%;
            border-top-color: white;
            animation: spin 1s ease-in-out infinite;
        }
        
        @keyframes spin {
            to { transform: rotate(360deg); }
        }
        
        /* Badge for Course Type */
        .badge-local {
            background: linear-gradient(135deg, #a8edea 0%, #fed6e3 100%);
            color: #2d3748;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
        }
        
        .badge-foreign {
            background: linear-gradient(135deg, #ff9a9e 0%, #fecfef 100%);
            color: #2d3748;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
        }
    </style>
    <script src="bootstrap/js/sweetalert2@11.js"></script>
    <script type="text/javascript">
        function validateForm() {
            var isValid = true;

            // Clear previous errors
            document.querySelectorAll('.validation-error').forEach(function (el) {
                el.innerHTML = '';
            });

            // Validate Course Name
            var courseName = document.getElementById('<%= txtCourseName.ClientID %>').value.trim();
            if (courseName === '') {
                document.getElementById('errCourseName').innerHTML = '<i class="fas fa-exclamation-circle"></i> Course name is required';
                isValid = false;
            }

            // Validate Course Type
            var courseType = document.getElementById('<%= ddlCourseType.ClientID %>').value;
            if (courseType === '') {
                document.getElementById('errCourseType').innerHTML = '<i class="fas fa-exclamation-circle"></i> Course type is required';
                isValid = false;
            }
            
            // Validate Location
            var location = document.getElementById('<%= txtLocation.ClientID %>').value.trim();
            if (location === '') {
                document.getElementById('errLocation').innerHTML = '<i class="fas fa-exclamation-circle"></i> Location is required';
                isValid = false;
            }
            
            // Validate Start Date
            var startDate = document.getElementById('<%= txtStartDate.ClientID %>').value;
            if (startDate === '') {
                document.getElementById('errStartDate').innerHTML = '<i class="fas fa-exclamation-circle"></i> Start date is required';
                isValid = false;
            }

            // Validate End Date
            var endDate = document.getElementById('<%= txtEndDate.ClientID %>').value;
            if (endDate === '') {
                document.getElementById('errEndDate').innerHTML = '<i class="fas fa-exclamation-circle"></i> End date is required';
                isValid = false;
            }

            // Validate date range
            if (startDate !== '' && endDate !== '' && startDate > endDate) {
                document.getElementById('errEndDate').innerHTML = '<i class="fas fa-exclamation-circle"></i> End date must be on or after start date';
                isValid = false;
            }

            // Add button animation
            if (isValid) {
                var btn = event.target;
                btn.innerHTML = '<span class="loading me-2"></span> Processing...';
                btn.disabled = true;
                return true;
            }

            return isValid;
        }

        // Add hover effects to table rows
        document.addEventListener('DOMContentLoaded', function () {
            var rows = document.querySelectorAll('.table tbody tr');
            rows.forEach(function (row) {
                row.addEventListener('mouseenter', function () {
                    this.style.transform = 'scale(1.01)';
                    this.style.transition = 'all 0.3s ease';
                });
                row.addEventListener('mouseleave', function () {
                    this.style.transform = 'scale(1)';
                });
            });
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="page-wrapper">
        <div class="container-fluid px-4 py-3">
            <!-- Page Title -->
            <div class="page-title">
                <h2>
                    <i class="fas fa-graduation-cap"></i> 
                    Course Registration 
                </h2>
                <p>
                    <i class="fas fa-calendar-alt"></i> Manage your courses efficiently | 
                    <i class="fas fa-globe"></i> Local & Foreign Courses
                </p>
            </div>

            <!-- Form Card -->
            <div class="form-card">
                <div class="d-flex align-items-center mb-4">
                    <div class="rounded-circle bg-primary bg-opacity-10 p-3 me-3">
                        <i class="fa-solid fa-book"></i>
                    </div>
                    <div>
                        <h4 class="mb-0 fw-bold">    Course Information  </h4>
                        <p class="text-muted mb-0"> Fill in the details to register or update a course</p>
                    </div>
                </div>
                
                <asp:Label ID="lblMessage" runat="server" CssClass="status-message" EnableViewState="false"></asp:Label>
                
                <div class="row g-4">
                    <div class="col-md-6">
                        <label class="form-label required">
                            <i class="fas fa-book"></i> Course Name
                        </label>
                        <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" placeholder="Enter full course name"></asp:TextBox>
                        <div id="errCourseName" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label required">
                            <i class="fas fa-tag"></i> Course Type
                        </label>
                        <asp:DropDownList ID="ddlCourseType" runat="server" CssClass="form-select">
                            <asp:ListItem Text="-- Select Type --" Value=""></asp:ListItem>
                            <asp:ListItem Text="🏠 Local" Value="Local"></asp:ListItem>
                            <asp:ListItem Text="🌍 Foreign" Value="Foreign"></asp:ListItem>
                        </asp:DropDownList>
                        <div id="errCourseType" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label required">
                            <i class="fas fa-map-marker-alt"></i> Course Location
                        </label>
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" placeholder="e.g., Japan, ATC Kirinda"></asp:TextBox>
                        <div id="errLocation" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label required">
                            <i class="fas fa-calendar-day"></i> Start Date
                        </label>
                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        <div id="errStartDate" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label required">
                            <i class="fas fa-calendar-week"></i> End Date
                        </label>
                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        <div id="errEndDate" class="validation-error"></div>
                    </div>
                    
                    <div class="col-md-12 mt-4">
                        <asp:HiddenField ID="hfCourseId" runat="server" Value="0" />
                        <asp:Button ID="btnRegister" runat="server" Text="📝 Register Course" CssClass="btn btn-primary btn-custom me-2" OnClick="btnRegister_Click" />
                        <asp:Button ID="btnUpdate" runat="server" Text="🔄 Update Course" CssClass="btn btn-warning btn-custom me-2" OnClick="btnUpdate_Click"  />
                        <asp:Button ID="btnClear" runat="server" Text="🗑️ Clear Form" CssClass="btn btn-secondary btn-custom" OnClick="btnClear_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- Data Table -->
            <div class="table-wrapper">
                <div class="d-flex align-items-center justify-content-between mb-4">
                    <div>
                        <i class="fas fa-table-list fa-2x" style="color: #667eea;"></i>
                        <h4 class="d-inline-block ms-2 fw-bold">Course Directory</h4>
                    </div>
                    <div>
                        <span class="badge bg-primary rounded-pill px-3 py-2">
                            <i class="fas fa-database"></i> Total Courses: 
                            <asp:Literal ID="litTotalCourses" runat="server">0</asp:Literal>
                        </span>
                    </div>
                </div>
                
                <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="False" DataKeyNames="Course_ID"
                    CssClass="table table-hover" OnRowCommand="gvCourses_RowCommand"
                    OnRowDataBound="gvCourses_RowDataBound" EmptyDataText="📭 No courses found. Click 'Register Course' to add one!">
                    <Columns>
                        <asp:BoundField DataField="Course_ID" HeaderText="#" ItemStyle-Width="60px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="Course_NAME" HeaderText="📖 Course Name" />
                        <asp:TemplateField HeaderText="🏷️ Type" ItemStyle-Width="120px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblTypeBadge" runat="server" Text='<%# Eval("Course_Type") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Duration_From" HeaderText="📅 Start Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="120px" />
                        <asp:BoundField DataField="Duration_To" HeaderText="📅 End Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="120px" />
                        <asp:BoundField DataField="Course_Location" HeaderText="📍 Location" />
                        <asp:TemplateField HeaderText="⚙️ Actions" ItemStyle-Width="150px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditCourse" CommandArgument='<%# Eval("Course_ID") %>'
                                    CssClass="btn btn-sm btn-outline-primary" ToolTip="Edit Course">
                                    <i class="fas fa-pen"></i> Edit
                                </asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteCourse" CommandArgument='<%# Eval("Course_ID") %>'
                                    CssClass="btn btn-sm btn-outline-danger" ToolTip="Delete Course" OnClientClick="return confirm('⚠️ Are you sure you want to delete this course?\nThis action cannot be undone!');">
                                    <i class="fas fa-trash"></i> Delete
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>