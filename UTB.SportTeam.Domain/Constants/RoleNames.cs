namespace UTB.SportTeam.Domain.Constants
{
    /// <summary>
    /// Nazvy roli v aplikaci - pouzivaji se v [Authorize(Roles = ...)] i pri seedovani.
    /// </summary>
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string Trener = "Trener";
        public const string Hrac = "Hrac";

        // Admin a trener smi do administrace (trener ale ne do spravy uzivatelu)
        public const string AdminOrTrener = Admin + "," + Trener;
    }
}
