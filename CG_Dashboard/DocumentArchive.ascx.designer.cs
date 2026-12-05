namespace CG_Dashboard
{
    public partial class DocumentArchive
    {
        protected global::System.Web.UI.WebControls.Literal litHeading, litEntryHeading, litFileRequirement;
        protected global::System.Web.UI.WebControls.Label lblMessage, lblCount, lblPage;
        protected global::System.Web.UI.WebControls.Panel pnlEntry, pnlParticipants;
        protected global::System.Web.UI.WebControls.HiddenField hfEditId;
        protected global::System.Web.UI.WebControls.TextBox txtEntryDate, txtEntryTitle, txtEntryName, txtEntryReference, txtEntryParticipants, txtEntryDescription;
        protected global::System.Web.UI.WebControls.TextBox txtKeyword, txtFilterTitle, txtFilterName, txtFilterReference, txtFilterDate, txtFrom, txtTo, txtYear;
        protected global::System.Web.UI.WebControls.FileUpload fuPdf;
        protected global::System.Web.UI.WebControls.DropDownList ddlMonth;
        protected global::System.Web.UI.WebControls.Button btnSave, btnCancel, btnSearch, btnClearFilters, btnRefresh, btnPrevious, btnNext;
        protected global::System.Web.UI.WebControls.GridView gvDocuments;
    }
}
