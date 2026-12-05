namespace CG_Dashboard
{
    public partial class Officer_Bar_Stock_Authorization : BarStockAuthorizationPageBase
    {
        protected override string BarSystem { get { return BarDatabaseHelper.SystemOfficers; } }
    }
}
