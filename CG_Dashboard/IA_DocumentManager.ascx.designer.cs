namespace CG_Dashboard
{
    public partial class IA_DocumentManager
    {
        protected global::System.Web.UI.WebControls.Literal litHeading;
        protected global::System.Web.UI.WebControls.Literal litSubheading;
        protected global::System.Web.UI.WebControls.HyperLink lnkDashboard;
        protected global::System.Web.UI.WebControls.HyperLink lnkMasterList;
        protected global::System.Web.UI.WebControls.HyperLink lnkUploadNav;
        protected global::System.Web.UI.WebControls.Label lblMessage;

        protected global::System.Web.UI.WebControls.Panel pnlEntry;
        protected global::System.Web.UI.WebControls.Literal litEntryHeading;
        protected global::System.Web.UI.WebControls.HiddenField hfEditId;
        protected global::System.Web.UI.WebControls.Panel pnlCategoryPicker;
        protected global::System.Web.UI.WebControls.DropDownList ddlEntryCategory;
        protected global::System.Web.UI.WebControls.Panel pnlSubCategoryPicker;
        protected global::System.Web.UI.WebControls.DropDownList ddlEntrySubCategory;
        protected global::System.Web.UI.WebControls.TextBox txtEntryTitle;
        protected global::System.Web.UI.WebControls.TextBox txtEntryReference;
        protected global::System.Web.UI.WebControls.TextBox txtEntryYear;
        protected global::System.Web.UI.WebControls.TextBox txtEntryDate;
        protected global::System.Web.UI.WebControls.Literal litFileRequirement;
        protected global::System.Web.UI.WebControls.FileUpload fuDocument;
        protected global::System.Web.UI.WebControls.TextBox txtEntryDescription;
        protected global::System.Web.UI.WebControls.Button btnSave;
        protected global::System.Web.UI.WebControls.Button btnCancel;

        protected global::System.Web.UI.WebControls.TextBox txtKeyword;
        protected global::System.Web.UI.WebControls.Panel pnlFilterCategory;
        protected global::System.Web.UI.WebControls.DropDownList ddlFilterCategory;
        protected global::System.Web.UI.WebControls.TextBox txtFilterReference;
        protected global::System.Web.UI.WebControls.TextBox txtFilterYear;
        protected global::System.Web.UI.WebControls.DropDownList ddlFilterFileType;
        protected global::System.Web.UI.WebControls.TextBox txtDocDateFrom;
        protected global::System.Web.UI.WebControls.TextBox txtDocDateTo;
        protected global::System.Web.UI.WebControls.TextBox txtUploadDateFrom;
        protected global::System.Web.UI.WebControls.TextBox txtUploadDateTo;
        protected global::System.Web.UI.WebControls.Button btnSearch;
        protected global::System.Web.UI.WebControls.Button btnClearFilters;
        protected global::System.Web.UI.WebControls.Button btnExportCsv;
        protected global::System.Web.UI.WebControls.Button btnRefresh;

        protected global::System.Web.UI.WebControls.Label lblCount;
        protected global::System.Web.UI.WebControls.GridView gvDocuments;
        protected global::System.Web.UI.WebControls.Button btnPrevious;
        protected global::System.Web.UI.WebControls.Label lblPage;
        protected global::System.Web.UI.WebControls.Button btnNext;
    }
}

