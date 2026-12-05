namespace CG_Dashboard
{
    public partial class Senior_Sailors_Bar_Stock_Authorization : BarStockAuthorizationPageBase
    {
        protected override string BarSystem { get { return BarDatabaseHelper.SystemSeniorSailors; } }
    }
}
