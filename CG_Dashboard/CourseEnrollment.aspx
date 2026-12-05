<%@ Page Title="Course Enrollment" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="CourseEnrollment.aspx.cs" Inherits="CG_Dashboard.CourseEnrollment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .page-wrapper {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
        }
        
        .form-card, .table-wrapper {
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(10px);
            border-radius: 20px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.2);
            padding: 30px;
            margin-bottom: 30px;
            transition: all 0.3s ease;
        }
        
        .form-card:hover, .table-wrapper:hover {
            transform: translateY(-5px);
        }
        
        .form-control, .form-select {
            border: 2px solid #e0e0e0;
            border-radius: 12px;
            padding: 10px 15px;
            transition: all 0.3s ease;
        }
        
        .form-control:focus, .form-select:focus {
            border-color: #667eea;
            box-shadow: 0 0 0 0.2rem rgba(102, 126, 234, 0.25);
        }
        
        .form-label {
            font-weight: 600;
            color: #4a5568;
            margin-bottom: 8px;
            font-size: 13px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        .page-title {
            text-align: center;
            margin-bottom: 30px;
            padding: 30px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 20px;
            color: white;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
        }
        
        .page-title h2 {
            font-size: 2rem;
            font-weight: 700;
            margin: 0;
        }
        
        .page-title p {
            margin: 10px 0 0 0;
            opacity: 0.95;
        }
        
        .btn-custom {
            border-radius: 12px;
            padding: 10px 25px;
            font-weight: 600;
            transition: all 0.3s ease;
            text-transform: uppercase;
            font-size: 13px;
        }
        
        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
        }
        
        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
        }
        
        .btn-success {
            background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
            color: white;
            border: none;
        }
        
        .btn-success:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(56, 239, 125, 0.4);
        }
        
        .btn-info {
            background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
            color: white;
            border: none;
        }
        
        .btn-warning {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
            border: none;
        }
        
        .btn-secondary {
            background: linear-gradient(135deg, #868f96 0%, #596164 100%);
            color: white;
            border: none;
        }
        
        .search-box {
            background: #f8f9ff;
            border-radius: 15px;
            padding: 20px;
            margin-bottom: 20px;
        }
        
        .person-details {
            background: #f0f0ff;
            border-radius: 15px;
            padding: 20px;
            margin-top: 20px;
        }
        
        .person-photo {
            width: 150px;
            height: 150px;
            border-radius: 50%;
            object-fit: cover;
            border: 3px solid #667eea;
            background: #fff;
        }
        
        .table thead th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            font-weight: 600;
            font-size: 12px;
            border: none;
            padding: 15px;
        }
        
        .table tbody tr:hover {
            background-color: #f8f9ff;
            transform: scale(1.01);
        }
        
        .status-message {
            animation: slideDown 0.5s ease;
            padding: 12px 20px;
            border-radius: 12px;
            font-weight: 500;
            margin-bottom: 20px;
        }
        
        .badge-enrolled {
            background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
            color: white;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        
        .badge-cancelled {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            color: white;
            padding: 5px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 600;
            display: inline-block;
        }
        
        .duration-badge {
            background: linear-gradient(135deg, #a8edea 0%, #fed6e3 100%);
            color: #2d3748;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            display: inline-block;
        }
        
        .detail-section {
            background: #f8f9ff;
            border-radius: 12px;
            padding: 15px;
            margin-top: 10px;
            border-left: 4px solid #667eea;
        }
        
        .detail-label {
            font-weight: 600;
            color: #667eea;
            font-size: 12px;
            text-transform: uppercase;
            margin-bottom: 5px;
        }
        
        .detail-value {
            color: #2d3748;
            font-size: 14px;
            line-height: 1.6;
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
        
        .required:after {
            content: "*";
            color: #f5576c;
            margin-left: 4px;
        }
        
        @media (max-width: 768px) {
            .form-card, .table-wrapper {
                padding: 15px;
            }
            .btn-custom {
                width: 100%;
                margin-bottom: 10px;
            }
        }
    </style>
    
    <%--<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>--%>
     <script src="bootstrap/js/sweetalert2@11.js"></script>
    <script type="text/javascript">
        function validateEnrollment() {
            if (document.getElementById('<%= ddlCourseName.ClientID %>').value === '') {
                Swal.fire('Error', 'Please select a course', 'error');
                return false;
            }

            if (document.getElementById('<%= hfOfficialNo.ClientID %>').value === '') {
                Swal.fire('Error', 'Please search and select a person first', 'error');
                return false;
            }

            return true;
        }

        function showEnrollmentDetails(enrollmentId, courseName, officialNo, personName, rank, durationFrom, durationTo, status, enrolledDate, createdBy, createdByName) {
            document.getElementById('detailEnrollmentId').innerHTML = enrollmentId;
            document.getElementById('detailCourseName').innerHTML = courseName;
            document.getElementById('detailOfficialNo').innerHTML = officialNo;
            document.getElementById('detailPersonName').innerHTML = personName;
            document.getElementById('detailRank').innerHTML = rank;
            document.getElementById('detailDurationFrom').innerHTML = durationFrom;
            document.getElementById('detailDurationTo').innerHTML = durationTo;
            document.getElementById('detailStatus').innerHTML = status;
            document.getElementById('detailEnrolledDate').innerHTML = enrolledDate;
            document.getElementById('detailCreatedBy').innerHTML = createdBy;
            document.getElementById('detailCreatedByName').innerHTML = createdByName;

            var modal = new bootstrap.Modal(document.getElementById('detailsModal'));
            modal.show();
        }

        function showCancelDialog(enrollmentId, courseName, personName) {
            Swal.fire({
                title: 'Cancel Enrollment',
                html: `Are you sure you want to cancel enrollment for<br><strong>${personName}</strong> in course<br><strong>${courseName}</strong>?`,
                input: 'textarea',
                inputLabel: 'Reason for cancellation (Optional)',
                inputPlaceholder: 'Enter cancellation reason...',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#3085d6',
                confirmButtonText: 'Yes, Cancel Enrollment',
                cancelButtonText: 'No, Keep It'
            }).then((result) => {
                if (result.isConfirmed) {
                    document.getElementById('<%= hfCancelEnrollmentId.ClientID %>').value = enrollmentId;
                    document.getElementById('<%= hfCancelReason.ClientID %>').value = result.value || '';
                    document.getElementById('<%= btnConfirmCancel.ClientID %>').click();
                }
            });
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder3" runat="server">
    <div class="page-wrapper">
        <div class="container-fluid px-4 py-3">
            <!-- Page Title -->
            <div class="page-title">
                <h2><i class="fas fa-user-graduate"></i> Course Enrollment</h2>
                <p>Enroll personnel to training courses | Course duration is captured at enrollment time</p>
            </div>
            
            <!-- Form Card -->
            <div class="form-card">
                <div class="d-flex align-items-center mb-4">
                    <div class="rounded-circle bg-primary bg-opacity-10 p-3 me-3">
                        <i class="fas fa-edit fa-2x" style="color: #667eea;"></i>
                    </div>
                    <div>
                        <h4 class="mb-0 fw-bold">Enrollment Form</h4>
                        <p class="text-muted mb-0">Select course and search person to enroll</p>
                    </div>
                </div>
                
                <asp:Label ID="lblMessage" runat="server" CssClass="status-message" EnableViewState="false"></asp:Label>
                
                <!-- Course Selection -->
                <div class="row g-4">
                    <div class="col-md-6">
                        <label class="form-label required">
                            <i class="fas fa-book"></i> Select Course
                        </label>
                        <asp:DropDownList ID="ddlCourseName" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCourseName_SelectedIndexChanged">
                            <asp:ListItem Text="-- Select Course --" Value=""></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label">Course Type</label>
                        <asp:TextBox ID="txtCourseType" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label">Location</label>
                        <asp:TextBox ID="txtCourseLocation" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label">Duration From</label>
                        <asp:TextBox ID="txtDurationFrom" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                    </div>
                    
                    <div class="col-md-3">
                        <label class="form-label">Duration To</label>
                        <asp:TextBox ID="txtDurationTo" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                    </div>
                    
                    <div class="col-md-2">
                        <label class="form-label">Duration Days</label>
                        <asp:TextBox ID="txtDurationDays" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                    </div>
                </div>
                
                <!-- Person Search -->
                <div class="search-box mt-4">
                    <h5><i class="fas fa-search"></i> Search Person</h5>
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label">Official No (Navy)</label>
                            <asp:TextBox ID="txtSearchOfficialNo" runat="server" CssClass="form-control" placeholder="Enter Official No"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">National ID</label>
                            <asp:TextBox ID="txtSearchNIC" runat="server" CssClass="form-control" placeholder="Enter NIC"></asp:TextBox>
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">SLCG ID Type / Number</label>
                            <div class="row g-2">
                                <div class="col-5">
                                    <asp:TextBox ID="txtSearchIDType" runat="server" CssClass="form-control" placeholder="ID Type"></asp:TextBox>
                                </div>
                                <div class="col-7">
                                    <asp:TextBox ID="txtSearchIDNumber" runat="server" CssClass="form-control" placeholder="ID Number"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12 mt-2">
                            <asp:Button ID="btnSearch" runat="server" Text="🔍 Search Person" CssClass="btn btn-info btn-custom" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClearSearch" runat="server" Text="Clear" CssClass="btn btn-secondary btn-custom" OnClick="btnClearSearch_Click" />
                        </div>
                    </div>
                </div>
                
                <!-- Person Details Display -->
                <div class="person-details" id="personDetailsDiv" runat="server" visible="false">
                    <h5><i class="fas fa-user"></i> Person Details</h5>
                    <asp:HiddenField ID="hfOfficialNo" runat="server" />
                    <asp:HiddenField ID="hfPersonID" runat="server" />
                    
                    <div class="row">
                        <div class="col-md-2 text-center">
                            <asp:Image ID="imgPersonPhoto" runat="server" CssClass="person-photo" ImageUrl="~/images/no-image.png" />
                        </div>
                        <div class="col-md-10">
                            <div class="row">
                                <div class="col-md-4">
                                    <label class="form-label">Official No</label>
                                    <asp:TextBox ID="txtOfficialNo" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">National ID</label>
                                    <asp:TextBox ID="txtNationalID" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">SLCG ID Type</label>
                                    <asp:TextBox ID="txtSLCGIDType" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">OCGN SLCG Number</label>
                                    <asp:TextBox ID="txtOCGNNumber" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Initials</label>
                                    <asp:TextBox ID="txtNameInitial" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Surname</label>
                                    <asp:TextBox ID="txtNameSurname" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Full Name</label>
                                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Rank/Rate</label>
                                    <asp:TextBox ID="txtRankRate" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Base</label>
                                    <asp:TextBox ID="txtBase" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Station</label>
                                    <asp:TextBox ID="txtStation" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Date of Enlistment</label>
                                    <asp:TextBox ID="txtDateOfEnlistment" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Date of Join SLCG</label>
                                    <asp:TextBox ID="txtDateOfJoin" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label">Seniority Date</label>
                                    <asp:TextBox ID="txtSeniorityDate" runat="server" CssClass="form-control" ReadOnly="true" BackColor="#f8f9ff"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                
                <!-- Remarks -->
                <div class="row mt-4">
                    <div class="col-md-12">
                        <label class="form-label">Remarks</label>
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Any additional remarks..." Width="423px"></asp:TextBox>
                    </div>
                </div>
                
                <!-- Action Buttons -->
                <div class="row mt-4">
                    <div class="col-md-12">
                        <asp:HiddenField ID="hfCourseID" runat="server" Value="0" />
                        <asp:HiddenField ID="hfCancelEnrollmentId" runat="server" Value="0" />
                        <asp:HiddenField ID="hfCancelReason" runat="server" Value="" />
                        <asp:Button ID="btnEnroll" runat="server" Text="✅ Enroll Person" CssClass="btn btn-success btn-custom me-2" OnClick="btnEnroll_Click" OnClientClick="return validateEnrollment();" />
                        <asp:Button ID="btnReset" runat="server" Text="🔄 Reset Form" CssClass="btn btn-secondary btn-custom" OnClick="btnReset_Click" />
                        <asp:Button ID="btnConfirmCancel" runat="server" Text="" Style="display:none" OnClick="btnConfirmCancel_Click" />
                    </div>
                </div>
            </div>
            
            <!-- Enrollment List -->
            <div class="table-wrapper">
                <div class="d-flex align-items-center justify-content-between mb-4">
                    <div>
                        <i class="fas fa-list fa-2x" style="color: #667eea;"></i>
                        <h4 class="d-inline-block ms-2 fw-bold">Enrollment Records</h4>
                    </div>
                    <span class="badge bg-primary rounded-pill px-3 py-2">
                        <i class="fas fa-users"></i> Total: 
                        <asp:Literal ID="litTotalEnrollments" runat="server">0</asp:Literal>
                    </span>
                </div>
                
                <asp:GridView ID="gvEnrollments" runat="server" AutoGenerateColumns="False" DataKeyNames="Enrollment_ID"
                    CssClass="table table-hover" OnRowCommand="gvEnrollments_RowCommand"
                    OnRowDataBound="gvEnrollments_RowDataBound" EmptyDataText="📭 No enrollments found.">
                    <Columns>
                        <asp:BoundField DataField="Enrollment_ID" HeaderText="#" ItemStyle-Width="50px" />
                        <asp:BoundField DataField="Course_NAME" HeaderText="Course Name" />
                        <asp:BoundField DataField="OFFICIAL_NO_Navy" HeaderText="Official No" />
                        <asp:BoundField DataField="FULL_NAME" HeaderText="Person Name" />
                        <asp:BoundField DataField="RANK_RATE" HeaderText="Rank" />
                        <asp:BoundField DataField="Duration_From" HeaderText="Course Start" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                        <asp:BoundField DataField="Duration_To" HeaderText="Course End" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                        <asp:BoundField DataField="Enrollment_Date" HeaderText="Enrolled Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                        <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Details" ItemStyle-Width="70px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDetails" runat="server" CommandName="ViewDetails" CommandArgument='<%# Eval("Enrollment_ID") %>'
                                    CssClass="btn btn-sm btn-outline-info" ToolTip="View Details">
                                    <i class="fas fa-info-circle"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cancel" ItemStyle-Width="80px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkCancel" runat="server" CommandName="CancelEnrollment" CommandArgument='<%# Eval("Enrollment_ID") %>'
                                    CssClass="btn btn-sm btn-outline-danger" ToolTip="Cancel Enrollment"
                                    OnClientClick='<%# "showCancelDialog(" + Eval("Enrollment_ID") + ", \"" + Eval("Course_NAME").ToString().Replace("\"", "\\\"") + "\", \"" + Eval("FULL_NAME").ToString().Replace("\"", "\\\"") + "\"); return false;" %>'>
                                    <i class="fas fa-times"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Details Modal -->
    <div class="modal fade" id="detailsModal" tabindex="-1" aria-labelledby="detailsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content" style="border-radius: 20px;">
                <div class="modal-header" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; border-radius: 20px 20px 0 0;">
                    <h5 class="modal-title">
                        <i class="fas fa-info-circle"></i> Enrollment Details
                    </h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Enrollment ID</div>
                                <div class="detail-value" id="detailEnrollmentId"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Course Name</div>
                                <div class="detail-value" id="detailCourseName"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Official No</div>
                                <div class="detail-value" id="detailOfficialNo"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Person Name</div>
                                <div class="detail-value" id="detailPersonName"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Rank</div>
                                <div class="detail-value" id="detailRank"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Status</div>
                                <div class="detail-value" id="detailStatus"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Course Duration From</div>
                                <div class="detail-value" id="detailDurationFrom"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Course Duration To</div>
                                <div class="detail-value" id="detailDurationTo"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Enrollment Date</div>
                                <div class="detail-value" id="detailEnrolledDate"></div>
                            </div>
                        </div>
                        <div class="col-md-6 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Created By (NIC)</div>
                                <div class="detail-value" id="detailCreatedBy"></div>
                            </div>
                        </div>
                        <div class="col-md-12 mb-3">
                            <div class="detail-section">
                                <div class="detail-label">Created By Name</div>
                                <div class="detail-value" id="detailCreatedByName"></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>